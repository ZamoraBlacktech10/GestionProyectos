using System;
using System.Collections.Generic;
using System.Linq;
using GestionProyectos.Common;
using GestionProyectos.DataAccess;

namespace GestionProyectos.Business
{
    public class ProyectoService
    {
        // Instanciamos la capa de datos para guardar/leer los JSON
        private readonly DataContext _dataContext;

        public ProyectoService()
        {
            _dataContext = new DataContext();
        }

        #region MÉTODOS DE PROYECTOS (CRUD)

        // LEER: Obtener todos los proyectos existentes
        public List<Proyecto> ListarProyectos()
        {
            try
            {
                return _dataContext.ObtenerProyectos();
            }
            catch (Exception ex)
            {
                // Diferenciamos un error técnico de almacenamiento
                throw new Exception("Error técnico en la base de datos al listar proyectos.", ex);
            }
        }

        // CREAR: Agregar un nuevo proyecto aplicando validaciones
        public void CrearProyecto(Proyecto nuevoProyecto)
        {
            // REGLA DE VALIDACIÓN 1: Campos requeridos
            if (string.IsNullOrWhiteSpace(nuevoProyecto.Nombre))
                throw new ProyectoException("El nombre del proyecto es un campo requerido obligatorio.");

            try
            {
                var proyectos = _dataContext.ObtenerProyectos();

                // REGLA DE VALIDACIÓN 2: No Duplicados
                if (proyectos.Any(p => p.Nombre.Equals(nuevoProyecto.Nombre, StringComparison.OrdinalIgnoreCase)))
                    throw new ProyectoException("Validación de Negocio: Ya existe un proyecto registrado con ese nombre.");

                proyectos.Add(nuevoProyecto);
                _dataContext.GuardarProyectos(proyectos);
            }
            catch (ProyectoException) { throw; } // Dejamos pasar los errores de negocio limpios
            catch (Exception ex) { throw new Exception("Error técnico al intentar registrar el proyecto.", ex); }
        }

        // ELIMINAR: Borrar un proyecto y limpiar sus tareas en cascada
        public void EliminarProyecto(string idProyecto)
        {
            try
            {
                var proyectos = _dataContext.ObtenerProyectos();
                var proyecto = proyectos.FirstOrDefault(p => p.Id == idProyecto);

                if (proyecto != null)
                {
                    proyectos.Remove(proyecto);
                    _dataContext.GuardarProyectos(proyectos);

                    // Integridad de datos: Borramos también las tareas asignadas a este proyecto
                    var tareas = _dataContext.ObtenerTareas();
                    tareas.RemoveAll(t => t.IdProyecto == idProyecto);
                    _dataContext.GuardarTareas(tareas);
                }
            }
            catch (Exception ex) { throw new Exception("Error técnico al eliminar el proyecto.", ex); }
        }

        #endregion

        #region MÉTODOS DE TAREAS (CRUD + OPERACIÓN DE NEGOCIO)

        // LEER: Filtrar y listar tareas que pertenezcan a un proyecto específico
        public List<Tarea> ListarTareasPorProyecto(string idProyecto)
        {
            return _dataContext.ObtenerTareas().Where(t => t.IdProyecto == idProyecto).ToList();
        }

        // CREAR: Registrar tarea con validaciones de rangos de fechas
        public void CrearTarea(Tarea nuevaTarea)
        {
            // REGLA DE VALIDACIÓN 1: Campos requeridos
            if (string.IsNullOrWhiteSpace(nuevaTarea.Nombre))
                throw new ProyectoException("El nombre de la tarea no puede quedar vacío.");

            if (string.IsNullOrWhiteSpace(nuevaTarea.Responsable))
                throw new ProyectoException("Debe ingresar un responsable para la tarea.");

            var proyecto = _dataContext.ObtenerProyectos().FirstOrDefault(p => p.Id == nuevaTarea.IdProyecto);
            if (proyecto == null)
                throw new ProyectoException("El proyecto asociado no existe.");

            // REGLA DE VALIDACIÓN 3: Rango de Fechas
            if (nuevaTarea.FechaLimite < proyecto.FechaInicio || nuevaTarea.FechaLimite > proyecto.FechaEntrega)
            {
                throw new ProyectoException($"La fecha límite de la tarea debe estar en el rango válido del proyecto " +
                    $"({proyecto.FechaInicio.ToShortDateString()} al {proyecto.FechaEntrega.ToShortDateString()}).");
            }

            var tareas = _dataContext.ObtenerTareas();
            tareas.Add(nuevaTarea);
            _dataContext.GuardarTareas(tareas);

            // Cada vez que alteramos tareas, ejecutamos la operación de negocio matemática
            RecalcularAvanceProyecto(nuevaTarea.IdProyecto);
        }

        // ACTUALIZAR: Modificar el estado o datos de una tarea (clave para el DataGridView)
        public void ActualizarTarea(Tarea tareaModificada)
        {
            var tareas = _dataContext.ObtenerTareas();
            var index = tareas.FindIndex(t => t.Id == tareaModificada.Id);

            if (index != -1)
            {
                tareas[index] = tareaModificada;
                _dataContext.GuardarTareas(tareas);

                // Recalculamos debido al posible cambio de estado (ej: de Pendiente a Completada)
                RecalcularAvanceProyecto(tareaModificada.IdProyecto);
            }
        }

        // ELIMINAR: Quitar tarea y reajustar el avance matemático
        public void EliminarTarea(string idTarea, string idProyecto)
        {
            var tareas = _dataContext.ObtenerTareas();
            var tarea = tareas.FirstOrDefault(t => t.Id == idTarea);

            if (tarea != null)
            {
                tareas.Remove(tarea);
                _dataContext.GuardarTareas(tareas);

                RecalcularAvanceProyecto(idProyecto);
            }
        }

        // OPERACIÓN DE NEGOCIO OBLIGATORIA: Cálculo matemático de avance porcentual
        private void RecalcularAvanceProyecto(string idProyecto)
        {
            var proyectos = _dataContext.ObtenerProyectos();
            var proyecto = proyectos.FirstOrDefault(p => p.Id == idProyecto);

            if (proyecto != null)
            {
                var tareasDelProyecto = _dataContext.ObtenerTareas().Where(t => t.IdProyecto == idProyecto).ToList();

                if (tareasDelProyecto.Count == 0)
                {
                    proyecto.PorcentajeAvance = 0;
                }
                else
                {
                    // Contamos cuántas tareas están en estado "Completada"
                    double completadas = tareasDelProyecto.Count(t => t.Estado.Equals("Completada", StringComparison.OrdinalIgnoreCase));

                    // Aplicamos fórmula matemática de porcentaje: (Completadas / Total) * 100
                    proyecto.PorcentajeAvance = (completadas / tareasDelProyecto.Count) * 100;
                }

                // Guardamos los proyectos actualizados con su nuevo porcentaje
                _dataContext.GuardarProyectos(proyectos);
            }
        }

        #endregion
    }
}