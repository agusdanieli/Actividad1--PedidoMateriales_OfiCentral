namespace Actividad1
{
    partial class EntregaDeposito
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
            this.dgvOrdenesPendientes = new System.Windows.Forms.DataGridView();
            this.colNumeroOrden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFechaSolicitud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOrdenesPen = new System.Windows.Forms.Label();
            this.gbDatos = new System.Windows.Forms.GroupBox();
            this.TxtFec = new System.Windows.Forms.Label();
            this.dtpFechaEntrega = new System.Windows.Forms.DateTimePicker();
            this.txtResp = new System.Windows.Forms.Label();
            this.txtRes = new System.Windows.Forms.TextBox();
            this.btnConfirmarEntrega = new System.Windows.Forms.Button();
            this.btnCancelarEntrega = new System.Windows.Forms.Button();
            this.txtObser = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesPendientes)).BeginInit();
            this.gbDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOrdenesPendientes
            // 
            this.dgvOrdenesPendientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenesPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenesPendientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumeroOrden,
            this.colEmpleado,
            this.colArea,
            this.colFechaSolicitud});
            this.dgvOrdenesPendientes.Location = new System.Drawing.Point(12, 22);
            this.dgvOrdenesPendientes.Name = "dgvOrdenesPendientes";
            this.dgvOrdenesPendientes.Size = new System.Drawing.Size(473, 46);
            this.dgvOrdenesPendientes.TabIndex = 0;
            // 
            // colNumeroOrden
            // 
            this.colNumeroOrden.HeaderText = "N° Orden";
            this.colNumeroOrden.Name = "colNumeroOrden";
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
            // colFechaSolicitud
            // 
            this.colFechaSolicitud.HeaderText = "Fecha Solicitud";
            this.colFechaSolicitud.Name = "colFechaSolicitud";
            // 
            // txtOrdenesPen
            // 
            this.txtOrdenesPen.AutoSize = true;
            this.txtOrdenesPen.Location = new System.Drawing.Point(12, 6);
            this.txtOrdenesPen.Name = "txtOrdenesPen";
            this.txtOrdenesPen.Size = new System.Drawing.Size(105, 13);
            this.txtOrdenesPen.TabIndex = 1;
            this.txtOrdenesPen.Text = "Ordenes pendientes:";
            // 
            // gbDatos
            // 
            this.gbDatos.Controls.Add(this.txtRes);
            this.gbDatos.Controls.Add(this.txtResp);
            this.gbDatos.Controls.Add(this.dtpFechaEntrega);
            this.gbDatos.Controls.Add(this.TxtFec);
            this.gbDatos.Location = new System.Drawing.Point(15, 83);
            this.gbDatos.Name = "gbDatos";
            this.gbDatos.Size = new System.Drawing.Size(493, 63);
            this.gbDatos.TabIndex = 2;
            this.gbDatos.TabStop = false;
            this.gbDatos.Text = "Datos de la entrega:";
            // 
            // TxtFec
            // 
            this.TxtFec.AutoSize = true;
            this.TxtFec.Location = new System.Drawing.Point(8, 26);
            this.TxtFec.Name = "TxtFec";
            this.TxtFec.Size = new System.Drawing.Size(94, 13);
            this.TxtFec.TabIndex = 0;
            this.TxtFec.Text = "Fecha de entrega:";
            // 
            // dtpFechaEntrega
            // 
            this.dtpFechaEntrega.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaEntrega.Location = new System.Drawing.Point(108, 23);
            this.dtpFechaEntrega.Name = "dtpFechaEntrega";
            this.dtpFechaEntrega.Size = new System.Drawing.Size(86, 20);
            this.dtpFechaEntrega.TabIndex = 1;
            // 
            // txtResp
            // 
            this.txtResp.AutoSize = true;
            this.txtResp.Location = new System.Drawing.Point(209, 26);
            this.txtResp.Name = "txtResp";
            this.txtResp.Size = new System.Drawing.Size(58, 13);
            this.txtResp.TabIndex = 2;
            this.txtResp.Text = "N° Remito:";
            this.txtResp.Click += new System.EventHandler(this.txtResp_Click);
            // 
            // txtRes
            // 
            this.txtRes.Location = new System.Drawing.Point(273, 23);
            this.txtRes.Name = "txtRes";
            this.txtRes.Size = new System.Drawing.Size(100, 20);
            this.txtRes.TabIndex = 3;
            this.txtRes.TextChanged += new System.EventHandler(this.txtRes_TextChanged);
            // 
            // btnConfirmarEntrega
            // 
            this.btnConfirmarEntrega.Location = new System.Drawing.Point(683, 214);
            this.btnConfirmarEntrega.Name = "btnConfirmarEntrega";
            this.btnConfirmarEntrega.Size = new System.Drawing.Size(105, 23);
            this.btnConfirmarEntrega.TabIndex = 3;
            this.btnConfirmarEntrega.Text = "Confirmar Entrega";
            this.btnConfirmarEntrega.UseVisualStyleBackColor = true;
            // 
            // btnCancelarEntrega
            // 
            this.btnCancelarEntrega.Location = new System.Drawing.Point(602, 214);
            this.btnCancelarEntrega.Name = "btnCancelarEntrega";
            this.btnCancelarEntrega.Size = new System.Drawing.Size(75, 23);
            this.btnCancelarEntrega.TabIndex = 4;
            this.btnCancelarEntrega.Text = "Cancelar";
            this.btnCancelarEntrega.UseVisualStyleBackColor = true;
            // 
            // txtObser
            // 
            this.txtObser.AutoSize = true;
            this.txtObser.Location = new System.Drawing.Point(15, 162);
            this.txtObser.Name = "txtObser";
            this.txtObser.Size = new System.Drawing.Size(81, 13);
            this.txtObser.TabIndex = 5;
            this.txtObser.Text = "Observaciones:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(18, 179);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(191, 45);
            this.textBox1.TabIndex = 6;
            // 
            // EntregaDeposito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(800, 249);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txtObser);
            this.Controls.Add(this.btnCancelarEntrega);
            this.Controls.Add(this.btnConfirmarEntrega);
            this.Controls.Add(this.gbDatos);
            this.Controls.Add(this.txtOrdenesPen);
            this.Controls.Add(this.dgvOrdenesPendientes);
            this.Name = "EntregaDeposito";
            this.Text = "EntregaDeposito";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesPendientes)).EndInit();
            this.gbDatos.ResumeLayout(false);
            this.gbDatos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOrdenesPendientes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumeroOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpleado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaSolicitud;
        private System.Windows.Forms.Label txtOrdenesPen;
        private System.Windows.Forms.GroupBox gbDatos;
        private System.Windows.Forms.DateTimePicker dtpFechaEntrega;
        private System.Windows.Forms.Label TxtFec;
        private System.Windows.Forms.Label txtResp;
        private System.Windows.Forms.TextBox txtRes;
        private System.Windows.Forms.Button btnConfirmarEntrega;
        private System.Windows.Forms.Button btnCancelarEntrega;
        private System.Windows.Forms.Label txtObser;
        private System.Windows.Forms.TextBox textBox1;
    }
}