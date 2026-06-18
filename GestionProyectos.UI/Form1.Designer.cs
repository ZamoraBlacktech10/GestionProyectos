namespace GestionProyectos.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flpTarjetasProyectos = new FlowLayoutPanel();
            txtNombreProyecto = new ValidTextBox();
            txtDescripcionProyecto = new TextBox();
            dtpInicioProyecto = new DateTimePicker();
            dtpEntregaProyecto = new DateTimePicker();
            btnGuardarProyecto = new Button();
            lblProyectoActivo = new Label();
            cmbProyectosFiltro = new ComboBox();
            dgvTareas = new DataGridView();
            txtNombreTarea = new TextBox();
            txtResponsableTarea = new TextBox();
            cmbPrioridad = new ComboBox();
            cmbEstado = new ComboBox();
            dtpLimiteTarea = new DateTimePicker();
            btnGuardarTarea = new Button();
            btnEliminarTarea = new Button();
            btnEliminarProyecto = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTareas).BeginInit();
            SuspendLayout();
            // 
            // flpTarjetasProyectos
            // 
            flpTarjetasProyectos.Location = new Point(618, 1);
            flpTarjetasProyectos.Name = "flpTarjetasProyectos";
            flpTarjetasProyectos.Size = new Size(491, 382);
            flpTarjetasProyectos.TabIndex = 0;
            flpTarjetasProyectos.Paint += flpTarjetasProyectos_Paint;
            // 
            // txtNombreProyecto
            // 
            txtNombreProyecto.BackColor = SystemColors.InactiveCaptionText;
            txtNombreProyecto.ForeColor = SystemColors.InactiveBorder;
            txtNombreProyecto.Location = new Point(0, 264);
            txtNombreProyecto.Name = "txtNombreProyecto";
            txtNombreProyecto.PlaceholderText = "Proyecto";
            txtNombreProyecto.Size = new Size(165, 34);
            txtNombreProyecto.TabIndex = 1;
            // 
            // txtDescripcionProyecto
            // 
            txtDescripcionProyecto.BackColor = SystemColors.InactiveCaptionText;
            txtDescripcionProyecto.ForeColor = SystemColors.InactiveBorder;
            txtDescripcionProyecto.Location = new Point(0, 431);
            txtDescripcionProyecto.Multiline = true;
            txtDescripcionProyecto.Name = "txtDescripcionProyecto";
            txtDescripcionProyecto.PlaceholderText = "Descripcion";
            txtDescripcionProyecto.Size = new Size(165, 51);
            txtDescripcionProyecto.TabIndex = 2;
            // 
            // dtpInicioProyecto
            // 
            dtpInicioProyecto.CalendarForeColor = SystemColors.ButtonFace;
            dtpInicioProyecto.CalendarMonthBackground = SystemColors.InactiveBorder;
            dtpInicioProyecto.CalendarTrailingForeColor = SystemColors.ActiveCaptionText;
            dtpInicioProyecto.Location = new Point(0, 320);
            dtpInicioProyecto.Name = "dtpInicioProyecto";
            dtpInicioProyecto.Size = new Size(330, 34);
            dtpInicioProyecto.TabIndex = 3;
            // 
            // dtpEntregaProyecto
            // 
            dtpEntregaProyecto.Location = new Point(0, 375);
            dtpEntregaProyecto.Name = "dtpEntregaProyecto";
            dtpEntregaProyecto.Size = new Size(330, 34);
            dtpEntregaProyecto.TabIndex = 4;
            // 
            // btnGuardarProyecto
            // 
            btnGuardarProyecto.FlatStyle = FlatStyle.Flat;
            btnGuardarProyecto.ForeColor = Color.Transparent;
            btnGuardarProyecto.Location = new Point(256, 513);
            btnGuardarProyecto.Name = "btnGuardarProyecto";
            btnGuardarProyecto.Size = new Size(123, 38);
            btnGuardarProyecto.TabIndex = 5;
            btnGuardarProyecto.Text = "Guardar Proyecto";
            btnGuardarProyecto.UseVisualStyleBackColor = true;
            btnGuardarProyecto.Click += btnGuardarProyecto_Click;
            // 
            // lblProyectoActivo
            // 
            lblProyectoActivo.AutoSize = true;
            lblProyectoActivo.Location = new Point(398, 9);
            lblProyectoActivo.Name = "lblProyectoActivo";
            lblProyectoActivo.Size = new Size(227, 28);
            lblProyectoActivo.TabIndex = 6;
            lblProyectoActivo.Text = "Seleccione un proyecto...";
            // 
            // cmbProyectosFiltro
            // 
            cmbProyectosFiltro.BackColor = SystemColors.InactiveCaptionText;
            cmbProyectosFiltro.ForeColor = SystemColors.Window;
            cmbProyectosFiltro.FormattingEnabled = true;
            cmbProyectosFiltro.Location = new Point(398, 377);
            cmbProyectosFiltro.Name = "cmbProyectosFiltro";
            cmbProyectosFiltro.Size = new Size(200, 36);
            cmbProyectosFiltro.TabIndex = 7;
            // 
            // dgvTareas
            // 
            dgvTareas.BackgroundColor = Color.FromArgb(32, 33, 41);
            dgvTareas.BorderStyle = BorderStyle.None;
            dgvTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareas.GridColor = Color.Black;
            dgvTareas.Location = new Point(1115, 1);
            dgvTareas.Name = "dgvTareas";
            dgvTareas.RowHeadersVisible = false;
            dgvTareas.RowHeadersWidth = 62;
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.Size = new Size(633, 382);
            dgvTareas.TabIndex = 8;
            dgvTareas.CellDoubleClick += dgvTareas_CellDoubleClick;
            // 
            // txtNombreTarea
            // 
            txtNombreTarea.BackColor = SystemColors.InactiveCaptionText;
            txtNombreTarea.ForeColor = SystemColors.Window;
            txtNombreTarea.Location = new Point(398, 264);
            txtNombreTarea.Name = "txtNombreTarea";
            txtNombreTarea.PlaceholderText = "Tarea";
            txtNombreTarea.Size = new Size(165, 34);
            txtNombreTarea.TabIndex = 9;
            // 
            // txtResponsableTarea
            // 
            txtResponsableTarea.BackColor = SystemColors.InactiveCaptionText;
            txtResponsableTarea.ForeColor = SystemColors.Window;
            txtResponsableTarea.Location = new Point(398, 320);
            txtResponsableTarea.Name = "txtResponsableTarea";
            txtResponsableTarea.PlaceholderText = "Responsable";
            txtResponsableTarea.Size = new Size(165, 34);
            txtResponsableTarea.TabIndex = 10;
            // 
            // cmbPrioridad
            // 
            cmbPrioridad.BackColor = SystemColors.InactiveCaptionText;
            cmbPrioridad.ForeColor = SystemColors.Window;
            cmbPrioridad.FormattingEnabled = true;
            cmbPrioridad.Location = new Point(398, 428);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(200, 36);
            cmbPrioridad.TabIndex = 11;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = SystemColors.InactiveCaptionText;
            cmbEstado.ForeColor = SystemColors.Window;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(398, 484);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(200, 36);
            cmbEstado.TabIndex = 12;
            // 
            // dtpLimiteTarea
            // 
            dtpLimiteTarea.CalendarMonthBackground = SystemColors.InactiveCaptionText;
            dtpLimiteTarea.Location = new Point(398, 528);
            dtpLimiteTarea.Name = "dtpLimiteTarea";
            dtpLimiteTarea.Size = new Size(330, 34);
            dtpLimiteTarea.TabIndex = 13;
            // 
            // btnGuardarTarea
            // 
            btnGuardarTarea.FlatStyle = FlatStyle.Flat;
            btnGuardarTarea.ForeColor = Color.Transparent;
            btnGuardarTarea.Location = new Point(0, 513);
            btnGuardarTarea.Name = "btnGuardarTarea";
            btnGuardarTarea.Size = new Size(123, 38);
            btnGuardarTarea.TabIndex = 14;
            btnGuardarTarea.Text = "Agregar Tarea";
            btnGuardarTarea.UseVisualStyleBackColor = true;
            btnGuardarTarea.Click += btnGuardarTarea_Click;
            // 
            // btnEliminarTarea
            // 
            btnEliminarTarea.FlatStyle = FlatStyle.Flat;
            btnEliminarTarea.ForeColor = Color.Transparent;
            btnEliminarTarea.Location = new Point(130, 513);
            btnEliminarTarea.Name = "btnEliminarTarea";
            btnEliminarTarea.Size = new Size(120, 38);
            btnEliminarTarea.TabIndex = 15;
            btnEliminarTarea.Text = "Eliminar Tarea Seleccionada";
            btnEliminarTarea.UseVisualStyleBackColor = true;
            btnEliminarTarea.Click += btnEliminarTarea_Click;
            // 
            // btnEliminarProyecto
            // 
            btnEliminarProyecto.FlatStyle = FlatStyle.Flat;
            btnEliminarProyecto.Location = new Point(195, 448);
            btnEliminarProyecto.Name = "btnEliminarProyecto";
            btnEliminarProyecto.Size = new Size(112, 34);
            btnEliminarProyecto.TabIndex = 16;
            btnEliminarProyecto.Text = "Eliminar Proyecto Seleccionado";
            btnEliminarProyecto.UseVisualStyleBackColor = true;
            btnEliminarProyecto.Click += btnEliminarProyecto_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 24, 29);
            ClientSize = new Size(1760, 780);
            Controls.Add(btnEliminarProyecto);
            Controls.Add(btnEliminarTarea);
            Controls.Add(btnGuardarTarea);
            Controls.Add(dtpLimiteTarea);
            Controls.Add(cmbEstado);
            Controls.Add(cmbPrioridad);
            Controls.Add(txtResponsableTarea);
            Controls.Add(txtNombreTarea);
            Controls.Add(dgvTareas);
            Controls.Add(cmbProyectosFiltro);
            Controls.Add(lblProyectoActivo);
            Controls.Add(btnGuardarProyecto);
            Controls.Add(dtpEntregaProyecto);
            Controls.Add(dtpInicioProyecto);
            Controls.Add(txtDescripcionProyecto);
            Controls.Add(txtNombreProyecto);
            Controls.Add(flpTarjetasProyectos);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SGP";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTareas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpTarjetasProyectos;
        private ValidTextBox txtNombreProyecto;
        private TextBox txtDescripcionProyecto;
        private DateTimePicker dtpInicioProyecto;
        private DateTimePicker dtpEntregaProyecto;
        private Button btnGuardarProyecto;
        private Label lblProyectoActivo;
        private ComboBox cmbProyectosFiltro;
        private DataGridView dgvTareas;
        private TextBox txtNombreTarea;
        private TextBox txtResponsableTarea;
        private ComboBox cmbPrioridad;
        private ComboBox cmbEstado;
        private DateTimePicker dtpLimiteTarea;
        private Button btnGuardarTarea;
        private Button btnEliminarTarea;
        private Button btnEliminarProyecto;
    }
}
