namespace Actividad1
{
    partial class AprobacionDeSolicitudes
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
            this.dgvSolicitudes = new System.Windows.Forms.DataGridView();
            this.TxtSol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEmp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TxtSolicitud = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvDetalledeSolicitud = new System.Windows.Forms.DataGridView();
            this.Colmaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtaprobar = new System.Windows.Forms.Button();
            this.txtRechazar = new System.Windows.Forms.Button();
            this.txtCerrar = new System.Windows.Forms.Button();
            this.TxtCome = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalledeSolicitud)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSolicitudes
            // 
            this.dgvSolicitudes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSolicitudes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSolicitudes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TxtSol,
            this.txtEmp,
            this.txtArea,
            this.txtFecha});
            this.dgvSolicitudes.Location = new System.Drawing.Point(12, 30);
            this.dgvSolicitudes.Name = "dgvSolicitudes";
            this.dgvSolicitudes.Size = new System.Drawing.Size(440, 44);
            this.dgvSolicitudes.TabIndex = 0;
            // 
            // TxtSol
            // 
            this.TxtSol.HeaderText = "N° Solicitud";
            this.TxtSol.Name = "TxtSol";
            // 
            // txtEmp
            // 
            this.txtEmp.HeaderText = "Empleado";
            this.txtEmp.Name = "txtEmp";
            // 
            // txtArea
            // 
            this.txtArea.HeaderText = "Area";
            this.txtArea.Name = "txtArea";
            // 
            // txtFecha
            // 
            this.txtFecha.HeaderText = "Fecha";
            this.txtFecha.Name = "txtFecha";
            // 
            // TxtSolicitud
            // 
            this.TxtSolicitud.AutoSize = true;
            this.TxtSolicitud.Location = new System.Drawing.Point(12, 9);
            this.TxtSolicitud.Name = "TxtSolicitud";
            this.TxtSolicitud.Size = new System.Drawing.Size(61, 13);
            this.TxtSolicitud.TabIndex = 1;
            this.TxtSolicitud.Text = "Solicitudes:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvDetalledeSolicitud);
            this.groupBox1.Location = new System.Drawing.Point(12, 97);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(240, 63);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Detalle de solicitud:";
            // 
            // dgvDetalledeSolicitud
            // 
            this.dgvDetalledeSolicitud.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalledeSolicitud.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalledeSolicitud.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Colmaterial,
            this.ColCant});
            this.dgvDetalledeSolicitud.Location = new System.Drawing.Point(2, 19);
            this.dgvDetalledeSolicitud.Name = "dgvDetalledeSolicitud";
            this.dgvDetalledeSolicitud.Size = new System.Drawing.Size(238, 44);
            this.dgvDetalledeSolicitud.TabIndex = 0;
            // 
            // Colmaterial
            // 
            this.Colmaterial.HeaderText = "Material";
            this.Colmaterial.Name = "Colmaterial";
            // 
            // ColCant
            // 
            this.ColCant.HeaderText = "Cantidad";
            this.ColCant.Name = "ColCant";
            // 
            // txtaprobar
            // 
            this.txtaprobar.Location = new System.Drawing.Point(539, 322);
            this.txtaprobar.Name = "txtaprobar";
            this.txtaprobar.Size = new System.Drawing.Size(75, 23);
            this.txtaprobar.TabIndex = 3;
            this.txtaprobar.Text = "Aprobar";
            this.txtaprobar.UseVisualStyleBackColor = true;
            // 
            // txtRechazar
            // 
            this.txtRechazar.Location = new System.Drawing.Point(620, 322);
            this.txtRechazar.Name = "txtRechazar";
            this.txtRechazar.Size = new System.Drawing.Size(75, 23);
            this.txtRechazar.TabIndex = 4;
            this.txtRechazar.Text = "Rechazar";
            this.txtRechazar.UseVisualStyleBackColor = true;
            // 
            // txtCerrar
            // 
            this.txtCerrar.Location = new System.Drawing.Point(701, 322);
            this.txtCerrar.Name = "txtCerrar";
            this.txtCerrar.Size = new System.Drawing.Size(75, 23);
            this.txtCerrar.TabIndex = 5;
            this.txtCerrar.Text = "Cerrar";
            this.txtCerrar.UseVisualStyleBackColor = true;
            // 
            // TxtCome
            // 
            this.TxtCome.AutoSize = true;
            this.TxtCome.Location = new System.Drawing.Point(15, 177);
            this.TxtCome.Name = "TxtCome";
            this.TxtCome.Size = new System.Drawing.Size(68, 13);
            this.TxtCome.TabIndex = 6;
            this.TxtCome.Text = "Comentarios:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(18, 194);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(234, 77);
            this.textBox1.TabIndex = 7;
            // 
            // AprobacionDeSolicitudes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(800, 358);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.TxtCome);
            this.Controls.Add(this.txtCerrar);
            this.Controls.Add(this.txtRechazar);
            this.Controls.Add(this.txtaprobar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.TxtSolicitud);
            this.Controls.Add(this.dgvSolicitudes);
            this.Name = "AprobacionDeSolicitudes";
            this.Text = "AprobacionDeSolicitudes";
            this.Load += new System.EventHandler(this.AprobacionDeSolicitudes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalledeSolicitud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSolicitudes;
        private System.Windows.Forms.DataGridViewTextBoxColumn TxtSol;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtEmp;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtFecha;
        private System.Windows.Forms.Label TxtSolicitud;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvDetalledeSolicitud;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colmaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCant;
        private System.Windows.Forms.Button txtaprobar;
        private System.Windows.Forms.Button txtRechazar;
        private System.Windows.Forms.Button txtCerrar;
        private System.Windows.Forms.Label TxtCome;
        private System.Windows.Forms.TextBox textBox1;
    }
}