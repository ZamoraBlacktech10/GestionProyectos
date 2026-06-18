using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionProyectos.UI
{
    // Heredamos directamente de la clase TextBox nativa
    public class ValidTextBox : TextBox
    {
        // Guardamos el color de fondo original para restaurarlo cuando se corrija el campo
        private Color _colorOriginal;

        public ValidTextBox()
        {
            _colorOriginal = this.BackColor;
        }

        // Sobrescribimos el método que se dispara cuando el control pierde el foco (OnLeave)
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);

            // Validamos visualmente si está vacío
            if (string.IsNullOrWhiteSpace(this.Text))
            {
                // Cambia a un color rojo claro de advertencia
                this.BackColor = Color.MistyRose;
            }
            else
            {
                // Restaura el color original si ya tiene texto
                this.BackColor = _colorOriginal;
            }
        }
    }
}