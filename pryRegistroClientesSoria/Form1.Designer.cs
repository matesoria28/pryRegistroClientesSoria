namespace pryRegistroClientesSoria
{
    partial class frmRegistroCLientes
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
            this.gbCargaDatos = new System.Windows.Forms.GroupBox();
            this.mskLimite = new System.Windows.Forms.MaskedTextBox();
            this.mskDeuda = new System.Windows.Forms.MaskedTextBox();
            this.mskUsuario = new System.Windows.Forms.MaskedTextBox();
            this.mskCodigo = new System.Windows.Forms.MaskedTextBox();
            this.btnListar = new System.Windows.Forms.Button();
            this.btnCargar = new System.Windows.Forms.Button();
            this.lblLimiteCredito = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDeuda = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.gbConsultaDatos = new System.Windows.Forms.GroupBox();
            this.dgvRegistro = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbCargaDatos.SuspendLayout();
            this.gbConsultaDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).BeginInit();
            this.SuspendLayout();
            // 
            // gbCargaDatos
            // 
            this.gbCargaDatos.Controls.Add(this.mskLimite);
            this.gbCargaDatos.Controls.Add(this.mskDeuda);
            this.gbCargaDatos.Controls.Add(this.mskUsuario);
            this.gbCargaDatos.Controls.Add(this.mskCodigo);
            this.gbCargaDatos.Controls.Add(this.btnListar);
            this.gbCargaDatos.Controls.Add(this.btnCargar);
            this.gbCargaDatos.Controls.Add(this.lblLimiteCredito);
            this.gbCargaDatos.Controls.Add(this.lblNombre);
            this.gbCargaDatos.Controls.Add(this.lblDeuda);
            this.gbCargaDatos.Controls.Add(this.lblCodigo);
            this.gbCargaDatos.Location = new System.Drawing.Point(6, 4);
            this.gbCargaDatos.Name = "gbCargaDatos";
            this.gbCargaDatos.Size = new System.Drawing.Size(504, 165);
            this.gbCargaDatos.TabIndex = 0;
            this.gbCargaDatos.TabStop = false;
            this.gbCargaDatos.Text = "Carga de Datos";
            this.gbCargaDatos.Enter += new System.EventHandler(this.gbCargaDatos_Enter);
            // 
            // mskLimite
            // 
            this.mskLimite.Location = new System.Drawing.Point(284, 74);
            this.mskLimite.Mask = "99999";
            this.mskLimite.Name = "mskLimite";
            this.mskLimite.Size = new System.Drawing.Size(128, 20);
            this.mskLimite.TabIndex = 12;
            this.mskLimite.ValidatingType = typeof(int);
            this.mskLimite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskLimite_KeyPress);
            // 
            // mskDeuda
            // 
            this.mskDeuda.Location = new System.Drawing.Point(64, 74);
            this.mskDeuda.Mask = "99999";
            this.mskDeuda.Name = "mskDeuda";
            this.mskDeuda.Size = new System.Drawing.Size(100, 20);
            this.mskDeuda.TabIndex = 11;
            this.mskDeuda.ValidatingType = typeof(int);
            this.mskDeuda.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskDeuda_KeyPress);
            // 
            // mskUsuario
            // 
            this.mskUsuario.Location = new System.Drawing.Point(282, 17);
            this.mskUsuario.Name = "mskUsuario";
            this.mskUsuario.Size = new System.Drawing.Size(130, 20);
            this.mskUsuario.TabIndex = 10;
            this.mskUsuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskUsuario_KeyPress);
            // 
            // mskCodigo
            // 
            this.mskCodigo.Location = new System.Drawing.Point(65, 21);
            this.mskCodigo.Mask = "99999";
            this.mskCodigo.Name = "mskCodigo";
            this.mskCodigo.Size = new System.Drawing.Size(100, 20);
            this.mskCodigo.TabIndex = 9;
            this.mskCodigo.ValidatingType = typeof(int);
            this.mskCodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskCodigo_KeyPress);
            // 
            // btnListar
            // 
            this.btnListar.Location = new System.Drawing.Point(256, 126);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(75, 23);
            this.btnListar.TabIndex = 1;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // btnCargar
            // 
            this.btnCargar.Enabled = false;
            this.btnCargar.Location = new System.Drawing.Point(365, 126);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(100, 23);
            this.btnCargar.TabIndex = 8;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.AutoSize = true;
            this.lblLimiteCredito.Location = new System.Drawing.Point(181, 81);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Size = new System.Drawing.Size(88, 13);
            this.lblLimiteCredito.TabIndex = 3;
            this.lblLimiteCredito.Text = "Limite de Credito:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(181, 24);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(95, 13);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre y Apellido:";
            // 
            // lblDeuda
            // 
            this.lblDeuda.AutoSize = true;
            this.lblDeuda.Location = new System.Drawing.Point(16, 81);
            this.lblDeuda.Name = "lblDeuda";
            this.lblDeuda.Size = new System.Drawing.Size(42, 13);
            this.lblDeuda.TabIndex = 1;
            this.lblDeuda.Text = "Deuda:";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(16, 24);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(43, 13);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Codigo:";
            // 
            // gbConsultaDatos
            // 
            this.gbConsultaDatos.Controls.Add(this.dgvRegistro);
            this.gbConsultaDatos.Location = new System.Drawing.Point(6, 175);
            this.gbConsultaDatos.Name = "gbConsultaDatos";
            this.gbConsultaDatos.Size = new System.Drawing.Size(504, 253);
            this.gbConsultaDatos.TabIndex = 1;
            this.gbConsultaDatos.TabStop = false;
            this.gbConsultaDatos.Text = "Consulta de Datos";
            // 
            // dgvRegistro
            // 
            this.dgvRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistro.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvRegistro.Location = new System.Drawing.Point(6, 19);
            this.dgvRegistro.Name = "dgvRegistro";
            this.dgvRegistro.Size = new System.Drawing.Size(491, 228);
            this.dgvRegistro.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Codigo";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Nombre y Apellido";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Limite de Credito";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Deuda";
            this.Column4.Name = "Column4";
            // 
            // frmRegistroCLientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 440);
            this.Controls.Add(this.gbConsultaDatos);
            this.Controls.Add(this.gbCargaDatos);
            this.Name = "frmRegistroCLientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro Clientes";
            this.Load += new System.EventHandler(this.frmRegistroCLientes_Load);
            this.gbCargaDatos.ResumeLayout(false);
            this.gbCargaDatos.PerformLayout();
            this.gbConsultaDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCargaDatos;
        private System.Windows.Forms.GroupBox gbConsultaDatos;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Label lblLimiteCredito;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDeuda;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.DataGridView dgvRegistro;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.MaskedTextBox mskCodigo;
        private System.Windows.Forms.MaskedTextBox mskLimite;
        private System.Windows.Forms.MaskedTextBox mskDeuda;
        private System.Windows.Forms.MaskedTextBox mskUsuario;
    }
}

