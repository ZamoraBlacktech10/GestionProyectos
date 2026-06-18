namespace GestionProyectos.UI
{
    partial class ProjectCard
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombreProyecto = new Label();
            pbAvance = new ProgressBar();
            SuspendLayout();
            // 
            // lblNombreProyecto
            // 
            lblNombreProyecto.AutoSize = true;
            lblNombreProyecto.Location = new Point(27, 15);
            lblNombreProyecto.Name = "lblNombreProyecto";
            lblNombreProyecto.Size = new Size(90, 25);
            lblNombreProyecto.TabIndex = 0;
            lblNombreProyecto.Text = "Proyectos";
            // 
            // pbAvance
            // 
            pbAvance.Location = new Point(341, 15);
            pbAvance.Name = "pbAvance";
            pbAvance.Size = new Size(150, 34);
            pbAvance.TabIndex = 1;
            // 
            // ProjectCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pbAvance);
            Controls.Add(lblNombreProyecto);
            Name = "ProjectCard";
            Size = new Size(518, 306);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreProyecto;
        private ProgressBar pbAvance;
    }
}
