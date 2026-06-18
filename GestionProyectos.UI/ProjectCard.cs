using System;
using System.Windows.Forms;

namespace GestionProyectos.UI
{
    public partial class ProjectCard : UserControl
    {
        public ProjectCard()
        {
            InitializeComponent();
        }

        // Método personalizado para asignarle datos a los componentes de la tarjeta desde afuera
        public void ConfigurarTarjeta(string nombre, double porcentaje)
        {
            lblNombreProyecto.Text = nombre;

            // Aseguramos que el porcentaje matemático no cause desbordamiento en la barra de progreso (0 a 100)
            int valorProgreso = (int)Math.Max(0, Math.Min(100, porcentaje));
            pbAvance.Value = valorProgreso;
        }
    }
}