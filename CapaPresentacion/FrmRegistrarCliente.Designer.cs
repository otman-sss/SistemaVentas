namespace CapaPresentacion
{
    partial class FrmRegistrarCliente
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.rbactivo = new System.Windows.Forms.RadioButton();
			this.rbinactivo = new System.Windows.Forms.RadioButton();
			this.txtnombre = new System.Windows.Forms.TextBox();
			this.btnguardar = new System.Windows.Forms.Button();
			this.btncancelar = new System.Windows.Forms.Button();
			this.txtapellidos = new System.Windows.Forms.TextBox();
			this.txtdni = new System.Windows.Forms.TextBox();
			this.txtrfc = new System.Windows.Forms.TextBox();
			this.txttelefono = new System.Windows.Forms.TextBox();
			this.txtidcliente = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(122, 45);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(145, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Registar Nuevo Cliente";
			this.label1.Click += new System.EventHandler(this.txtidcliente_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(122, 137);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 16);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nombre";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(122, 231);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(64, 16);
			this.label3.TabIndex = 2;
			this.label3.Text = "Apellidos";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(122, 314);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(76, 16);
			this.label4.TabIndex = 3;
			this.label4.Text = "Documento";
			this.label4.Click += new System.EventHandler(this.label4_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(528, 137);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(34, 16);
			this.label5.TabIndex = 4;
			this.label5.Text = "RFC";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(510, 217);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(61, 16);
			this.label6.TabIndex = 5;
			this.label6.Text = "Telefono";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(565, 380);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(0, 16);
			this.label7.TabIndex = 6;
			// 
			// rbactivo
			// 
			this.rbactivo.AutoSize = true;
			this.rbactivo.Location = new System.Drawing.Point(541, 324);
			this.rbactivo.Name = "rbactivo";
			this.rbactivo.Size = new System.Drawing.Size(65, 20);
			this.rbactivo.TabIndex = 7;
			this.rbactivo.TabStop = true;
			this.rbactivo.Text = "Activo";
			this.rbactivo.UseVisualStyleBackColor = true;
			// 
			// rbinactivo
			// 
			this.rbinactivo.AutoSize = true;
			this.rbinactivo.Location = new System.Drawing.Point(630, 324);
			this.rbinactivo.Name = "rbinactivo";
			this.rbinactivo.Size = new System.Drawing.Size(74, 20);
			this.rbinactivo.TabIndex = 8;
			this.rbinactivo.TabStop = true;
			this.rbinactivo.Text = "Inactivo";
			this.rbinactivo.UseVisualStyleBackColor = true;
			// 
			// txtnombre
			// 
			this.txtnombre.Location = new System.Drawing.Point(125, 166);
			this.txtnombre.Name = "txtnombre";
			this.txtnombre.Size = new System.Drawing.Size(249, 22);
			this.txtnombre.TabIndex = 9;
			// 
			// btnguardar
			// 
			this.btnguardar.Location = new System.Drawing.Point(531, 380);
			this.btnguardar.Name = "btnguardar";
			this.btnguardar.Size = new System.Drawing.Size(75, 23);
			this.btnguardar.TabIndex = 10;
			this.btnguardar.Text = "Guardar";
			this.btnguardar.UseVisualStyleBackColor = true;
			this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
			// 
			// btncancelar
			// 
			this.btncancelar.Location = new System.Drawing.Point(630, 380);
			this.btncancelar.Name = "btncancelar";
			this.btncancelar.Size = new System.Drawing.Size(75, 23);
			this.btncancelar.TabIndex = 11;
			this.btncancelar.Text = "Cancelar";
			this.btncancelar.UseVisualStyleBackColor = true;
			this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);
			// 
			// txtapellidos
			// 
			this.txtapellidos.Location = new System.Drawing.Point(125, 272);
			this.txtapellidos.Name = "txtapellidos";
			this.txtapellidos.Size = new System.Drawing.Size(249, 22);
			this.txtapellidos.TabIndex = 12;
			// 
			// txtdni
			// 
			this.txtdni.Location = new System.Drawing.Point(125, 346);
			this.txtdni.Name = "txtdni";
			this.txtdni.Size = new System.Drawing.Size(249, 22);
			this.txtdni.TabIndex = 13;
			// 
			// txtrfc
			// 
			this.txtrfc.Location = new System.Drawing.Point(513, 166);
			this.txtrfc.Name = "txtrfc";
			this.txtrfc.Size = new System.Drawing.Size(249, 22);
			this.txtrfc.TabIndex = 14;
			// 
			// txttelefono
			// 
			this.txttelefono.Location = new System.Drawing.Point(513, 251);
			this.txttelefono.Name = "txttelefono";
			this.txttelefono.Size = new System.Drawing.Size(249, 22);
			this.txttelefono.TabIndex = 15;
			// 
			// txtidcliente
			// 
			this.txtidcliente.Location = new System.Drawing.Point(227, 134);
			this.txtidcliente.Name = "txtidcliente";
			this.txtidcliente.Size = new System.Drawing.Size(75, 22);
			this.txtidcliente.TabIndex = 16;
			this.txtidcliente.Visible = false;
			// 
			// FrmRegistrarCliente
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtidcliente);
			this.Controls.Add(this.txttelefono);
			this.Controls.Add(this.txtrfc);
			this.Controls.Add(this.txtdni);
			this.Controls.Add(this.txtapellidos);
			this.Controls.Add(this.btncancelar);
			this.Controls.Add(this.btnguardar);
			this.Controls.Add(this.txtnombre);
			this.Controls.Add(this.rbinactivo);
			this.Controls.Add(this.rbactivo);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FrmRegistrarCliente";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.FrmRegistrarCliente_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.Button btncancelar;
        public System.Windows.Forms.RadioButton rbactivo;
        public System.Windows.Forms.RadioButton rbinactivo;
        public System.Windows.Forms.TextBox txtnombre;
        public System.Windows.Forms.TextBox txtapellidos;
        public System.Windows.Forms.TextBox txtdni;
        public System.Windows.Forms.TextBox txtrfc;
        public System.Windows.Forms.TextBox txttelefono;
        public System.Windows.Forms.TextBox txtidcliente;
    }
}