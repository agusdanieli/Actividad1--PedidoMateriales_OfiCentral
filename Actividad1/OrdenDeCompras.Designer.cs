namespace Actividad1
{
    partial class OrdenDeCompras
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvSolicitudesAprobadas = new System.Windows.Forms.DataGridView();
            this.colNumeroSolicitud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TxtDatosOrden = new System.Windows.Forms.GroupBox();
            this.TxtSolAprob = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOrden = new System.Windows.Forms.Label();
            this.txtord = new System.Windows.Forms.TextBox();
            this.txtProv = new System.Windows.Forms.Label();
            this.TxtProve = new System.Windows.Forms.TextBox();
            this.txtFecha = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dgvMaterialesOrden = new System.Windows.Forms.DataGridView();
            this.txtmat = new System.Windows.Forms.Label();
            this.btnGenerarOrden = new System.Windows.Forms.Button();
            this.colMaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudesAprobadas)).BeginInit();
            this.TxtDatosOrden.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterialesOrden)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSolicitudesAprobadas
            // 
            this.dgvSolicitudesAprobadas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSolicitudesAprobadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSolicitudesAprobadas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumeroSolicitud,
            this.colEmpleado,
            this.colArea,
            this.colFecha});
            this.dgvSolicitudesAprobadas.Location = new System.Drawing.Point(12, 27);
            this.dgvSolicitudesAprobadas.Name = "dgvSolicitudesAprobadas";
            this.dgvSolicitudesAprobadas.Size = new System.Drawing.Size(319, 57);
            this.dgvSolicitudesAprobadas.TabIndex = 0;
            // 
            // colNumeroSolicitud
            // 
            this.colNumeroSolicitud.HeaderText = "N° Solicitud";
            this.colNumeroSolicitud.Name = "colNumeroSolicitud";
            // 
            // colEmpleado
            // 
            this.colEmpleado.HeaderText = "Empleado";
            this.colEmpleado.Name = "colEmpleado";
            // 
            // colArea
            // 
            this.colArea.HeaderText = "Área";
            this.colArea.Name = "colArea";
            // 
            // colFecha
            // 
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            // 
            // TxtDatosOrden
            // 
            this.TxtDatosOrden.Controls.Add(this.dateTimePicker1);
            this.TxtDatosOrden.Controls.Add(this.txtFecha);
            this.TxtDatosOrden.Controls.Add(this.TxtProve);
            this.TxtDatosOrden.Controls.Add(this.txtProv);
            this.TxtDatosOrden.Controls.Add(this.txtord);
            this.TxtDatosOrden.Controls.Add(this.txtOrden);
            this.TxtDatosOrden.Controls.Add(this.label1);
            this.TxtDatosOrden.Location = new System.Drawing.Point(12, 101);
            this.TxtDatosOrden.Name = "TxtDatosOrden";
            this.TxtDatosOrden.Size = new System.Drawing.Size(475, 52);
            this.TxtDatosOrden.TabIndex = 1;
            this.TxtDatosOrden.TabStop = false;
            this.TxtDatosOrden.Text = "Datos de la Orden";
            this.TxtDatosOrden.Enter += new System.EventHandler(this.TxtDatosOrden_Enter);
            // 
            // TxtSolAprob
            // 
            this.TxtSolAprob.AutoSize = true;
            this.TxtSolAprob.Location = new System.Drawing.Point(9, 9);
            this.TxtSolAprob.Name = "TxtSolAprob";
            this.TxtSolAprob.Size = new System.Drawing.Size(114, 13);
            this.TxtSolAprob.TabIndex = 2;
            this.TxtSolAprob.Text = "Solicitudes aprobadas:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 0;
            // 
            // txtOrden
            // 
            this.txtOrden.AutoSize = true;
            this.txtOrden.Location = new System.Drawing.Point(7, 23);
            this.txtOrden.Name = "txtOrden";
            this.txtOrden.Size = new System.Drawing.Size(54, 13);
            this.txtOrden.TabIndex = 1;
            this.txtOrden.Text = "Orden N°:";
            // 
            // txtord
            // 
            this.txtord.Location = new System.Drawing.Point(67, 20);
            this.txtord.Name = "txtord";
            this.txtord.Size = new System.Drawing.Size(91, 20);
            this.txtord.TabIndex = 2;
            // 
            // txtProv
            // 
            this.txtProv.AutoSize = true;
            this.txtProv.Location = new System.Drawing.Point(164, 23);
            this.txtProv.Name = "txtProv";
            this.txtProv.Size = new System.Drawing.Size(59, 13);
            this.txtProv.TabIndex = 3;
            this.txtProv.Text = "Proveedor:";
            // 
            // TxtProve
            // 
            this.TxtProve.Location = new System.Drawing.Point(225, 20);
            this.TxtProve.Name = "TxtProve";
            this.TxtProve.Size = new System.Drawing.Size(100, 20);
            this.TxtProve.TabIndex = 4;
            // 
            // txtFecha
            // 
            this.txtFecha.AutoSize = true;
            this.txtFecha.Location = new System.Drawing.Point(331, 23);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Size = new System.Drawing.Size(40, 13);
            this.txtFecha.TabIndex = 5;
            this.txtFecha.Text = "Fecha:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(377, 20);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(81, 20);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // dgvMaterialesOrden
            // 
            this.dgvMaterialesOrden.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaterialesOrden.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterialesOrden.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaterial,
            this.colCantidad,
            this.colMon});
            this.dgvMaterialesOrden.Location = new System.Drawing.Point(12, 183);
            this.dgvMaterialesOrden.Name = "dgvMaterialesOrden";
            this.dgvMaterialesOrden.Size = new System.Drawing.Size(349, 58);
            this.dgvMaterialesOrden.TabIndex = 3;
            // 
            // txtmat
            // 
            this.txtmat.AutoSize = true;
            this.txtmat.Location = new System.Drawing.Point(9, 167);
            this.txtmat.Name = "txtmat";
            this.txtmat.Size = new System.Drawing.Size(88, 13);
            this.txtmat.TabIndex = 4;
            this.txtmat.Text = "Materiales orden:";
            // 
            // btnGenerarOrden
            // 
            this.btnGenerarOrden.Location = new System.Drawing.Point(662, 226);
            this.btnGenerarOrden.Name = "btnGenerarOrden";
            this.btnGenerarOrden.Size = new System.Drawing.Size(88, 23);
            this.btnGenerarOrden.TabIndex = 5;
            this.btnGenerarOrden.Text = "Generar Orden";
            this.btnGenerarOrden.UseVisualStyleBackColor = true;
            // 
            // colMaterial
            // 
            this.colMaterial.HeaderText = "Material";
            this.colMaterial.Name = "colMaterial";
            // 
            // colCantidad
            // 
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            // 
            // colMon
            // 
            this.colMon.HeaderText = "Monto (Estimacion)";
            this.colMon.Name = "colMon";
            // 
            // OrdenDeCompras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(800, 261);
            this.Controls.Add(this.btnGenerarOrden);
            this.Controls.Add(this.txtmat);
            this.Controls.Add(this.dgvMaterialesOrden);
            this.Controls.Add(this.TxtSolAprob);
            this.Controls.Add(this.TxtDatosOrden);
            this.Controls.Add(this.dgvSolicitudesAprobadas);
            this.Name = "OrdenDeCompras";
            this.Text = "OrdenDeCompras";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudesAprobadas)).EndInit();
            this.TxtDatosOrden.ResumeLayout(false);
            this.TxtDatosOrden.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterialesOrden)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSolicitudesAprobadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumeroSolicitud;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpleado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.GroupBox TxtDatosOrden;
        private System.Windows.Forms.Label TxtSolAprob;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtord;
        private System.Windows.Forms.Label txtOrden;
        private System.Windows.Forms.Label txtFecha;
        private System.Windows.Forms.TextBox TxtProve;
        private System.Windows.Forms.Label txtProv;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DataGridView dgvMaterialesOrden;
        private System.Windows.Forms.Label txtmat;
        private System.Windows.Forms.Button btnGenerarOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMon;
    }
}