namespace CapaPresentacion
{
    partial class FrmRegistrarProveedor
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
			this.txtidproveedor = new System.Windows.Forms.TextBox();
			this.txttelefono = new System.Windows.Forms.TextBox();
			this.txtrfc = new System.Windows.Forms.TextBox();
			this.txtdni = new System.Windows.Forms.TextBox();
			this.txtdireccion = new System.Windows.Forms.TextBox();
			this.btncancelar = new System.Windows.Forms.Button();
			this.btnguardar = new System.Windows.Forms.Button();
			this.txtrazonsocial = new System.Windows.Forms.TextBox();
			this.rbinactivo = new System.Windows.Forms.RadioButton();
			this.rbactivo = new System.Windows.Forms.RadioButton();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// txtidproveedor
			// 
			this.txtidproveedor.Location = new System.Drawing.Point(185, 135);
			this.txtidproveedor.Name = "txtidproveedor";
			this.txtidproveedor.Size = new System.Drawing.Size(75, 22);
			this.txtidproveedor.TabIndex = 33;
			this.txtidproveedor.Visible = false;
			// 
			// txttelefono
			// 
			this.txttelefono.Location = new System.Drawing.Point(471, 167);
			this.txttelefono.Name = "txttelefono";
			this.txttelefono.Size = new System.Drawing.Size(249, 22);
			this.txttelefono.TabIndex = 32;
			// 
			// txtrfc
			// 
			this.txtrfc.Location = new System.Drawing.Point(83, 350);
			this.txtrfc.Name = "txtrfc";
			this.txtrfc.Size = new System.Drawing.Size(249, 22);
			this.txtrfc.TabIndex = 31;
			// 
			// txtdni
			// 
			this.txtdni.Location = new System.Drawing.Point(83, 267);
			this.txtdni.Name = "txtdni";
			this.txtdni.Size = new System.Drawing.Size(249, 22);
			this.txtdni.TabIndex = 30;
			// 
			// txtdireccion
			// 
			this.txtdireccion.Location = new System.Drawing.Point(471, 267);
			this.txtdireccion.Name = "txtdireccion";
			this.txtdireccion.Size = new System.Drawing.Size(249, 22);
			this.txtdireccion.TabIndex = 29;
			// 
			// btncancelar
			// 
			this.btncancelar.Location = new System.Drawing.Point(588, 381);
			this.btncancelar.Name = "btncancelar";
			this.btncancelar.Size = new System.Drawing.Size(75, 23);
			this.btncancelar.TabIndex = 28;
			this.btncancelar.Text = "Cancelar";
			this.btncancelar.UseVisualStyleBackColor = true;
			this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);
			// 
			// btnguardar
			// 
			this.btnguardar.Location = new System.Drawing.Point(489, 381);
			this.btnguardar.Name = "btnguardar";
			this.btnguardar.Size = new System.Drawing.Size(75, 23);
			this.btnguardar.TabIndex = 27;
			this.btnguardar.Text = "Guardar";
			this.btnguardar.UseVisualStyleBackColor = true;
			this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
			// 
			// txtrazonsocial
			// 
			this.txtrazonsocial.Location = new System.Drawing.Point(83, 167);
			this.txtrazonsocial.Name = "txtrazonsocial";
			this.txtrazonsocial.Size = new System.Drawing.Size(249, 22);
			this.txtrazonsocial.TabIndex = 26;
			// 
			// rbinactivo
			// 
			this.rbinactivo.AutoSize = true;
			this.rbinactivo.Location = new System.Drawing.Point(588, 325);
			this.rbinactivo.Name = "rbinactivo";
			this.rbinactivo.Size = new System.Drawing.Size(74, 20);
			this.rbinactivo.TabIndex = 25;
			this.rbinactivo.TabStop = true;
			this.rbinactivo.Text = "Inactivo";
			this.rbinactivo.UseVisualStyleBackColor = true;
			// 
			// rbactivo
			// 
			this.rbactivo.AutoSize = true;
			this.rbactivo.Location = new System.Drawing.Point(499, 325);
			this.rbactivo.Name = "rbactivo";
			this.rbactivo.Size = new System.Drawing.Size(65, 20);
			this.rbactivo.TabIndex = 24;
			this.rbactivo.TabStop = true;
			this.rbactivo.Text = "Activo";
			this.rbactivo.UseVisualStyleBackColor = true;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(523, 381);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(0, 16);
			this.label7.TabIndex = 23;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(468, 218);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(64, 16);
			this.label6.TabIndex = 22;
			this.label6.Text = "Direccion";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(80, 315);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(34, 16);
			this.label5.TabIndex = 21;
			this.label5.Text = "RFC";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(468, 141);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(61, 16);
			this.label4.TabIndex = 20;
			this.label4.Text = "Telefono";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(80, 232);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(76, 16);
			this.label3.TabIndex = 19;
			this.label3.Text = "Documento";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(80, 138);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(87, 16);
			this.label2.TabIndex = 18;
			this.label2.Text = "Razón Social";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(80, 46);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(168, 16);
			this.label1.TabIndex = 17;
			this.label1.Text = "Registar Nuevo Proveedor";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(468, 306);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(120, 16);
			this.label8.TabIndex = 34;
			this.label8.Text = "Seleccione estado";
			// 
			// FrmRegistrarProveedor
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.txtidproveedor);
			this.Controls.Add(this.txttelefono);
			this.Controls.Add(this.txtrfc);
			this.Controls.Add(this.txtdni);
			this.Controls.Add(this.txtdireccion);
			this.Controls.Add(this.btncancelar);
			this.Controls.Add(this.btnguardar);
			this.Controls.Add(this.txtrazonsocial);
			this.Controls.Add(this.rbinactivo);
			this.Controls.Add(this.rbactivo);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FrmRegistrarProveedor";
			this.Text = "FrmRegistrarProveedor";
			this.Load += new System.EventHandler(this.FrmRegistrarProveedor_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtidproveedor;
        public System.Windows.Forms.TextBox txttelefono;
        public System.Windows.Forms.TextBox txtrfc;
        public System.Windows.Forms.TextBox txtdni;
        public System.Windows.Forms.TextBox txtdireccion;
        private System.Windows.Forms.Button btncancelar;
        private System.Windows.Forms.Button btnguardar;
        public System.Windows.Forms.TextBox txtrazonsocial;
        public System.Windows.Forms.RadioButton rbinactivo;
        public System.Windows.Forms.RadioButton rbactivo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
    }
}