namespace CapaPresentacion
{
    partial class FrmRegistrarProducto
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
			this.txtidproducto = new System.Windows.Forms.TextBox();
			this.txtpreciocompra = new System.Windows.Forms.TextBox();
			this.txtdescripcion = new System.Windows.Forms.TextBox();
			this.btncancelar = new System.Windows.Forms.Button();
			this.btnguardar = new System.Windows.Forms.Button();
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
			this.dtfechaingreso = new System.Windows.Forms.DateTimePicker();
			this.dtfechavencimiento = new System.Windows.Forms.DateTimePicker();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.txtprecioventa = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.txtcantidad = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.txtcodigo = new System.Windows.Forms.TextBox();
			this.txtnombre = new System.Windows.Forms.TextBox();
			this.cboidcategoria = new System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			// 
			// txtidproducto
			// 
			this.txtidproducto.Location = new System.Drawing.Point(214, 100);
			this.txtidproducto.Name = "txtidproducto";
			this.txtidproducto.Size = new System.Drawing.Size(75, 22);
			this.txtidproducto.TabIndex = 33;
			this.txtidproducto.Visible = false;
			// 
			// txtpreciocompra
			// 
			this.txtpreciocompra.Location = new System.Drawing.Point(465, 214);
			this.txtpreciocompra.Name = "txtpreciocompra";
			this.txtpreciocompra.Size = new System.Drawing.Size(115, 22);
			this.txtpreciocompra.TabIndex = 32;
			// 
			// txtdescripcion
			// 
			this.txtdescripcion.Location = new System.Drawing.Point(82, 312);
			this.txtdescripcion.Name = "txtdescripcion";
			this.txtdescripcion.Size = new System.Drawing.Size(249, 22);
			this.txtdescripcion.TabIndex = 30;
			// 
			// btncancelar
			// 
			this.btncancelar.Location = new System.Drawing.Point(564, 396);
			this.btncancelar.Name = "btncancelar";
			this.btncancelar.Size = new System.Drawing.Size(75, 23);
			this.btncancelar.TabIndex = 28;
			this.btncancelar.Text = "Cancelar";
			this.btncancelar.UseVisualStyleBackColor = true;
			this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);
			// 
			// btnguardar
			// 
			this.btnguardar.Location = new System.Drawing.Point(465, 396);
			this.btnguardar.Name = "btnguardar";
			this.btnguardar.Size = new System.Drawing.Size(75, 23);
			this.btnguardar.TabIndex = 27;
			this.btnguardar.Text = "Guardar";
			this.btnguardar.UseVisualStyleBackColor = true;
			this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
			// 
			// rbinactivo
			// 
			this.rbinactivo.AutoSize = true;
			this.rbinactivo.Location = new System.Drawing.Point(564, 364);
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
			this.rbactivo.Location = new System.Drawing.Point(473, 364);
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
			this.label7.Location = new System.Drawing.Point(499, 396);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(0, 16);
			this.label7.TabIndex = 23;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(468, 106);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(112, 16);
			this.label6.TabIndex = 22;
			this.label6.Text = "Fecha de Ingreso";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(79, 353);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(66, 16);
			this.label5.TabIndex = 21;
			this.label5.Text = "Categoria";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(79, 280);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 16);
			this.label4.TabIndex = 20;
			this.label4.Text = "Descripcion";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(79, 197);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(134, 16);
			this.label3.TabIndex = 19;
			this.label3.Text = "Nombre del producto";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(79, 103);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(129, 16);
			this.label2.TabIndex = 18;
			this.label2.Text = "Codigo del producto";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(80, 46);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(217, 16);
			this.label1.TabIndex = 17;
			this.label1.Text = "REGISTRAR NUEVO PRODUCTO";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(635, 106);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(141, 16);
			this.label8.TabIndex = 34;
			this.label8.Text = "Fecha de Vencimiento";
			this.label8.Click += new System.EventHandler(this.label8_Click);
			// 
			// dtfechaingreso
			// 
			this.dtfechaingreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtfechaingreso.Location = new System.Drawing.Point(471, 132);
			this.dtfechaingreso.Name = "dtfechaingreso";
			this.dtfechaingreso.Size = new System.Drawing.Size(91, 22);
			this.dtfechaingreso.TabIndex = 35;
			// 
			// dtfechavencimiento
			// 
			this.dtfechavencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtfechavencimiento.Location = new System.Drawing.Point(653, 130);
			this.dtfechavencimiento.Name = "dtfechavencimiento";
			this.dtfechavencimiento.Size = new System.Drawing.Size(91, 22);
			this.dtfechavencimiento.TabIndex = 36;
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(468, 172);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(116, 16);
			this.label9.TabIndex = 37;
			this.label9.Text = "Precio de Compra";
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(641, 172);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(103, 16);
			this.label10.TabIndex = 38;
			this.label10.Text = "Precio de Venta";
			// 
			// txtprecioventa
			// 
			this.txtprecioventa.Location = new System.Drawing.Point(644, 214);
			this.txtprecioventa.Name = "txtprecioventa";
			this.txtprecioventa.Size = new System.Drawing.Size(115, 22);
			this.txtprecioventa.TabIndex = 39;
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(468, 258);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(61, 16);
			this.label11.TabIndex = 40;
			this.label11.Text = "Cantidad";
			// 
			// txtcantidad
			// 
			this.txtcantidad.Location = new System.Drawing.Point(465, 280);
			this.txtcantidad.Name = "txtcantidad";
			this.txtcantidad.Size = new System.Drawing.Size(115, 22);
			this.txtcantidad.TabIndex = 41;
			// 
			// label12
			// 
			this.label12.AutoSize = true;
			this.label12.Location = new System.Drawing.Point(470, 333);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(120, 16);
			this.label12.TabIndex = 42;
			this.label12.Text = "Seleccione estado";
			// 
			// txtcodigo
			// 
			this.txtcodigo.Location = new System.Drawing.Point(83, 145);
			this.txtcodigo.Name = "txtcodigo";
			this.txtcodigo.Size = new System.Drawing.Size(206, 22);
			this.txtcodigo.TabIndex = 43;
			// 
			// txtnombre
			// 
			this.txtnombre.Location = new System.Drawing.Point(83, 226);
			this.txtnombre.Name = "txtnombre";
			this.txtnombre.Size = new System.Drawing.Size(206, 22);
			this.txtnombre.TabIndex = 44;
			// 
			// cboidcategoria
			// 
			this.cboidcategoria.FormattingEnabled = true;
			this.cboidcategoria.Location = new System.Drawing.Point(82, 393);
			this.cboidcategoria.Name = "cboidcategoria";
			this.cboidcategoria.Size = new System.Drawing.Size(249, 24);
			this.cboidcategoria.TabIndex = 45;
			// 
			// FrmRegistrarProducto
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.cboidcategoria);
			this.Controls.Add(this.txtnombre);
			this.Controls.Add(this.txtcodigo);
			this.Controls.Add(this.label12);
			this.Controls.Add(this.txtcantidad);
			this.Controls.Add(this.label11);
			this.Controls.Add(this.txtprecioventa);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.label9);
			this.Controls.Add(this.dtfechavencimiento);
			this.Controls.Add(this.dtfechaingreso);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.txtidproducto);
			this.Controls.Add(this.txtpreciocompra);
			this.Controls.Add(this.txtdescripcion);
			this.Controls.Add(this.btncancelar);
			this.Controls.Add(this.btnguardar);
			this.Controls.Add(this.rbinactivo);
			this.Controls.Add(this.rbactivo);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FrmRegistrarProducto";
			this.Text = "FrmRegistrarProducto";
			this.Load += new System.EventHandler(this.FrmRegistrarProducto_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtidproducto;
        public System.Windows.Forms.TextBox txtpreciocompra;
        public System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.Button btncancelar;
        private System.Windows.Forms.Button btnguardar;
  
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
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TextBox txtprecioventa;
        private System.Windows.Forms.Label label11;
        public System.Windows.Forms.TextBox txtcantidad;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.TextBox txtcodigo;
        public System.Windows.Forms.TextBox txtnombre;
        public System.Windows.Forms.DateTimePicker dtfechaingreso;
        public System.Windows.Forms.DateTimePicker dtfechavencimiento;
        private System.Windows.Forms.ComboBox cboidcategoria;
    }
}