using System;
using System.Collections.Generic;
using System.Text;


namespace GestionProyectos.Common
{
    // Primera entidad principal: Proyecto
    public class Proyecto
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEntrega { get; set; }
        public double PorcentajeAvance { get; set; } // Atributo solicitado en el alcance

        public Proyecto()
        {
            // Genera un identificador único corto automáticamente al crearse
            Id = Guid.NewGuid().ToString().Substring(0, 8);
            PorcentajeAvance = 0;
        }
    }

    // Segunda entidad principal: Tarea
    public class Tarea
    {
        public string Id { get; set; }
        public string IdProyecto { get; set; } // Llave foránea para relacionar con un Proyecto
        public string Nombre { get; set; }
        public string Responsable { get; set; } // Atributo solicitado en el alcance
        public string Prioridad { get; set; }   // Alta, Media, Baja
        public string Estado { get; set; }      // Pendiente, En Progreso, Completada
        public DateTime FechaLimite { get; set; }

        public Tarea()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 8);
            Estado = "Pendiente"; // Estado inicial por defecto
        }
    }
}