using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GestionProyectos.Common;
using GestionProyectos.Business;

namespace GestionProyectos.UI
{
    public partial class Form1 : Form
    {
        // Instanciamos el servicio de la capa de negocio
        private readonly ProyectoService _proyectoService;

        // Agregamos '?' para indicarle al compilador que estas variables inician legítimamente en nulo
        private Proyecto? _proyectoSeleccionado;
        private Tarea? _tareaEnEdicion;

        public Form1()
        {
            InitializeComponent();
            _proyectoService = new ProyectoService();
        }

        // Evento de carga del formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarComponentesIniciales();
            CargarProyectosLogica();
        }

        #region LÓGICA DE PROYECTOS

        private void CargarProyectosLogica()
        {
            try
            {
                // Limpiamos el contenedor visual de tarjetas y el combobox
                flpTarjetasProyectos.Controls.Clear();
                cmbProyectosFiltro.Items.Clear();

                List<Proyecto> listaProyectos = _proyectoService.ListarProyectos();

                foreach (var proy in listaProyectos)
                {
                    // Añadimos al ComboBox de tareas
                    cmbProyectosFiltro.Items.Add(proy);


                    ProjectCard tarjeta = new ProjectCard();
                    tarjeta.ConfigurarTarjeta(proy.Nombre, proy.PorcentajeAvance);

                    // Al darle clic a la tarjeta, cargamos sus tareas correspondientes
                    tarjeta.Click += (s, ev) => SeleccionarProyecto(proy);

                    flpTarjetasProyectos.Controls.Add(tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Técnico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarProyecto_Click(object sender, EventArgs e)
        {
            try
            {
                // Instanciamos usando los datos de la interfaz
                Proyecto nuevo = new Proyecto
                {
                    Nombre = txtNombreProyecto.Text,
                    Descripcion = txtDescripcionProyecto.Text,
                    FechaInicio = dtpInicioProyecto.Value,
                    FechaEntrega = dtpEntregaProyecto.Value
                };

                _proyectoService.CrearProyecto(nuevo);
                MessageBox.Show("Proyecto creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiamos campos y refrescamos
                txtNombreProyecto.Text = "";
                txtDescripcionProyecto.Text = "";
                CargarProyectosLogica();
            }
            catch (ProyectoException ex)
            {
                // Atrapamos la excepción personalizada de negocio requerida 
                MessageBox.Show(ex.Message, "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Mecánico/Técnico del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarProyecto(Proyecto proy)
        {
            _proyectoSeleccionado = proy;
            lblProyectoActivo.Text = $"Proyecto: {proy.Nombre} ({proy.PorcentajeAvance:F1}%)";
            CargarTareasLogica(proy.Id);
        }

        #endregion

        //reion LÓGICA DE TAREAS (CRUD + DataGridView) 

        private void CargarTareasLogica(string idProyecto)
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = _proyectoService.ListarTareasPorProyecto(idProyecto);

            // Ocultamos columnas de IDs para que la interfaz se vea limpia
            if (dgvTareas.Columns["Id"] != null) dgvTareas.Columns["Id"]!.Visible = false;
            if (dgvTareas.Columns["IdProyecto"] != null) dgvTareas.Columns["IdProyecto"]!.Visible = false;
        }

        private void btnGuardarTarea_Click(object sender, EventArgs e)
        {
            if (_proyectoSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un proyecto haciendo clic en su tarjeta primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_tareaEnEdicion == null)
                {
                    // MODO CREAR
                    Tarea nueva = new Tarea
                    {
                        IdProyecto = _proyectoSeleccionado.Id,
                        Nombre = txtNombreTarea.Text,
                        Responsable = txtResponsableTarea.Text,
                        Prioridad = cmbPrioridad.SelectedItem?.ToString() ?? "Media",
                        Estado = cmbEstado.SelectedItem?.ToString() ?? "Pendiente",
                        FechaLimite = dtpLimiteTarea.Value
                    };
                    _proyectoService.CrearTarea(nueva);
                }
                else
                {
                    // MODO EDITAR (Actualización del CRUD) 
                    _tareaEnEdicion.Nombre = txtNombreTarea.Text;
                    _tareaEnEdicion.Responsable = txtResponsableTarea.Text;
                    _tareaEnEdicion.Prioridad = cmbPrioridad.SelectedItem?.ToString() ?? "Media";
                    _tareaEnEdicion.Estado = cmbEstado.SelectedItem?.ToString() ?? "Pendiente";
                    _tareaEnEdicion.FechaLimite = dtpLimiteTarea.Value;

                    _proyectoService.ActualizarTarea(_tareaEnEdicion);
                    _tareaEnEdicion = null;
                    btnGuardarTarea.Text = "Agregar Tarea";
                }

                MessageBox.Show("Operación ejecutada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCamposTareas();

                // Recargamos datos y refrescamos el porcentaje en las tarjetas
                CargarTareasLogica(_proyectoSeleccionado.Id);
                CargarProyectosLogica();
            }
            catch (ProyectoException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Tarea", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // EVENTO EXIGIDO: Doble clic en el DataGridView para editar 
        private void dgvTareas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Usamos el operador '!' indicando que el ítem de la fila no estará vacío al disparar el doble clic
                _tareaEnEdicion = (Tarea)dgvTareas.Rows[e.RowIndex].DataBoundItem!;

                txtNombreTarea.Text = _tareaEnEdicion.Nombre;
                txtResponsableTarea.Text = _tareaEnEdicion.Responsable;
                cmbPrioridad.SelectedItem = _tareaEnEdicion.Prioridad;
                cmbEstado.SelectedItem = _tareaEnEdicion.Estado;
                dtpLimiteTarea.Value = _tareaEnEdicion.FechaLimite;

                btnGuardarTarea.Text = "Actualizar Cambios";
            }
        }

        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            if (dgvTareas.CurrentRow != null && _proyectoSeleccionado != null)
            {
                // Usamos el operador '!' para garantizar la existencia del elemento seleccionado
                Tarea seleccionada = (Tarea)dgvTareas.CurrentRow.DataBoundItem!;

                var resultado = MessageBox.Show($"¿Seguro que desea eliminar la tarea: {seleccionada.Nombre}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    _proyectoService.EliminarTarea(seleccionada.Id, _proyectoSeleccionado.Id);
                    CargarTareasLogica(_proyectoSeleccionado.Id);
                    CargarProyectosLogica(); // El porcentaje cambia al restar tareas
                }
            }
        }



        private void ConfigurarComponentesIniciales()
        {
            cmbPrioridad.Items.AddRange(new string[] { "Alta", "Media", "Baja" });
            cmbEstado.Items.AddRange(new string[] { "Pendiente", "En Progreso", "Completada" });
            cmbPrioridad.SelectedIndex = 1;
            cmbEstado.SelectedIndex = 0;
        }

        private void LimpiarCamposTareas()
        {
            txtNombreTarea.Text = "";
            txtResponsableTarea.Text = "";
            cmbPrioridad.SelectedIndex = 1;
            cmbEstado.SelectedIndex = 0;
            dtpLimiteTarea.Value = DateTime.Now;
        }

        private void projectCard1_Load(object sender, EventArgs e)
        {

        }

        private void flpTarjetasProyectos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEliminarProyecto_Click(object sender, EventArgs e)
        {
           
        
            // Validamos si el usuario realmente seleccionó un proyecto primero
            if (_proyectoSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un proyecto haciendo clic en su tarjeta primero.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Solicitamos confirmación de seguridad antes de borrar todo en cascada
            var resultado = MessageBox.Show($"¿Seguro que desea eliminar el proyecto '{_proyectoSeleccionado.Nombre}'?\n" +
                                            "Esto borrará permanentemente el proyecto y TODAS sus tareas asociadas.",
                                            "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // Ejecutamos la eliminación en la capa de negocio
                    _proyectoService.EliminarProyecto(_proyectoSeleccionado.Id);

                    MessageBox.Show("Proyecto y tareas eliminados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiamos el estado actual de la pantalla para evitar errores
                    _proyectoSeleccionado = null;
                    lblProyectoActivo.Text = "Seleccione un proyecto...";
                    dgvTareas.DataSource = null; // Limpiamos la tabla de tareas

                    // Refrescamos el panel izquierdo para que desaparezca la tarjeta
                    CargarProyectosLogica();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error Técnico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    
    }
}