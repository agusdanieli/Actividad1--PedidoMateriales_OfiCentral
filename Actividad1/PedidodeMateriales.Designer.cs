namespace Actividad1
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.Empleado = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Area = new System.Windows.Forms.TextBox();
            this.TxtMateriales = new System.Windows.Forms.Label();
            this.DgvSolicitudDemateriales = new System.Windows.Forms.DataGridView();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMateriales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAgregar = new System.Windows.Forms.Button();
            this.txtQuitar = new System.Windows.Forms.Button();
            this.TxtEnviar = new System.Windows.Forms.Button();
            this.TxtCancelar = new System.Windows.Forms.Button();
            this.txtObs = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DgvSolicitudDemateriales)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Fecha:";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(78, 89);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(96, 20);
            this.dateTimePicker2.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Empleado:";
            // 
            // Empleado
            // 
            this.Empleado.Location = new System.Drawing.Point(78, 6);
            this.Empleado.Name = "Empleado";
            this.Empleado.Size = new System.Drawing.Size(100, 20);
            this.Empleado.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 50);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Area:";
            // 
            // Area
            // 
            this.Area.Location = new System.Drawing.Point(78, 47);
            this.Area.Name = "Area";
            this.Area.Size = new System.Drawing.Size(100, 20);
            this.Area.TabIndex = 5;
            // 
            // TxtMateriales
            // 
            this.TxtMateriales.AutoSize = true;
            this.TxtMateriales.Location = new System.Drawing.Point(15, 137);
            this.TxtMateriales.Name = "TxtMateriales";
            this.TxtMateriales.Size = new System.Drawing.Size(97, 13);
            this.TxtMateriales.TabIndex = 6;
            this.TxtMateriales.Text = "Lista de materiales:";
            // 
            // DgvSolicitudDemateriales
            // 
            this.DgvSolicitudDemateriales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvSolicitudDemateriales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvSolicitudDemateriales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCantidad,
            this.colMateriales});
            this.DgvSolicitudDemateriales.Location = new System.Drawing.Point(18, 153);
            this.DgvSolicitudDemateriales.Name = "DgvSolicitudDemateriales";
            this.DgvSolicitudDemateriales.Size = new System.Drawing.Size(240, 44);
            this.DgvSolicitudDemateriales.TabIndex = 7;
            // 
            // colCantidad
            // 
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            // 
            // colMateriales
            // 
            this.colMateriales.HeaderText = "Materiales";
            this.colMateriales.Name = "colMateriales";
            // 
            // txtAgregar
            // 
            this.txtAgregar.Location = new System.Drawing.Point(18, 241);
            this.txtAgregar.Name = "txtAgregar";
            this.txtAgregar.Size = new System.Drawing.Size(75, 23);
            this.txtAgregar.TabIndex = 8;
            this.txtAgregar.Text = "Agregar ";
            this.txtAgregar.UseVisualStyleBackColor = true;
            // 
            // txtQuitar
            // 
            this.txtQuitar.Location = new System.Drawing.Point(99, 241);
            this.txtQuitar.Name = "txtQuitar";
            this.txtQuitar.Size = new System.Drawing.Size(75, 23);
            this.txtQuitar.TabIndex = 9;
            this.txtQuitar.Text = "Quitar";
            this.txtQuitar.UseVisualStyleBackColor = true;
            // 
            // TxtEnviar
            // 
            this.TxtEnviar.Location = new System.Drawing.Point(550, 255);
            this.TxtEnviar.Name = "TxtEnviar";
            this.TxtEnviar.Size = new System.Drawing.Size(97, 23);
            this.TxtEnviar.TabIndex = 10;
            this.TxtEnviar.Text = "Enviar Solicitud";
            this.TxtEnviar.UseVisualStyleBackColor = true;
            // 
            // TxtCancelar
            // 
            this.TxtCancelar.Location = new System.Drawing.Point(469, 255);
            this.TxtCancelar.Name = "TxtCancelar";
            this.TxtCancelar.Size = new System.Drawing.Size(75, 23);
            this.TxtCancelar.TabIndex = 11;
            this.TxtCancelar.Text = "Cancelar";
            this.TxtCancelar.UseVisualStyleBackColor = true;
            // 
            // txtObs
            // 
            this.txtObs.AutoSize = true;
            this.txtObs.Location = new System.Drawing.Point(433, 13);
            this.txtObs.Name = "txtObs";
            this.txtObs.Size = new System.Drawing.Size(81, 13);
            this.txtObs.TabIndex = 12;
            this.txtObs.Text = "Observaciones:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(436, 30);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(162, 78);
            this.textBox1.TabIndex = 13;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(659, 290);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txtObs);
            this.Controls.Add(this.TxtCancelar);
            this.Controls.Add(this.TxtEnviar);
            this.Controls.Add(this.txtQuitar);
            this.Controls.Add(this.txtAgregar);
            this.Controls.Add(this.DgvSolicitudDemateriales);
            this.Controls.Add(this.TxtMateriales);
            this.Controls.Add(this.Area);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Empleado);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.label6);
            this.Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.DgvSolicitudDemateriales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Materiales;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Empleado;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox Area;
        private System.Windows.Forms.Label TxtMateriales;
        private System.Windows.Forms.DataGridView DgvSolicitudDemateriales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMateriales;
        private System.Windows.Forms.Button txtAgregar;
        private System.Windows.Forms.Button txtQuitar;
        private System.Windows.Forms.Button TxtEnviar;
        private System.Windows.Forms.Button TxtCancelar;
        private System.Windows.Forms.Label txtObs;
        private System.Windows.Forms.TextBox textBox1;
    }
}

