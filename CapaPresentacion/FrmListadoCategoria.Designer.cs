namespace CapaPresentacion
{
    partial class FrmListadoCategoria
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
			this.panel1 = new System.Windows.Forms.Panel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.btnsalir = new System.Windows.Forms.Button();
			this.btnbuscar = new System.Windows.Forms.Button();
			this.txtbuscar = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btneliminar = new System.Windows.Forms.Button();
			this.btneditar = new System.Windows.Forms.Button();
			this.btnnuevo = new System.Windows.Forms.Button();
			this.dlistado = new System.Windows.Forms.DataGridView();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dlistado)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.dlistado);
			this.panel1.Location = new System.Drawing.Point(37, 180);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(726, 133);
			this.panel1.TabIndex = 3;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.btnsalir);
			this.groupBox1.Controls.Add(this.btnbuscar);
			this.groupBox1.Controls.Add(this.txtbuscar);
			this.groupBox1.Location = new System.Drawing.Point(56, 68);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(674, 106);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Buscar Categotia";
			this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
			// 
			// btnsalir
			// 
			this.btnsalir.Location = new System.Drawing.Point(586, 42);
			this.btnsalir.Name = "btnsalir";
			this.btnsalir.Size = new System.Drawing.Size(75, 23);
			this.btnsalir.TabIndex = 5;
			this.btnsalir.Text = "Salir";
			this.btnsalir.UseVisualStyleBackColor = true;
			this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
			// 
			// btnbuscar
			// 
			this.btnbuscar.Location = new System.Drawing.Point(505, 42);
			this.btnbuscar.Name = "btnbuscar";
			this.btnbuscar.Size = new System.Drawing.Size(75, 23);
			this.btnbuscar.TabIndex = 4;
			this.btnbuscar.Text = "Buscar";
			this.btnbuscar.UseVisualStyleBackColor = true;
			// 
			// txtbuscar
			// 
			this.txtbuscar.Location = new System.Drawing.Point(183, 42);
			this.txtbuscar.Name = "txtbuscar";
			this.txtbuscar.Size = new System.Drawing.Size(302, 22);
			this.txtbuscar.TabIndex = 1;
			this.txtbuscar.TextChanged += new System.EventHandler(this.txtbuscar_TextChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(34, 26);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(85, 16);
			this.label1.TabIndex = 2;
			this.label1.Text = "CATEGORIA";
			// 
			// btneliminar
			// 
			this.btneliminar.Location = new System.Drawing.Point(702, 415);
			this.btneliminar.Name = "btneliminar";
			this.btneliminar.Size = new System.Drawing.Size(75, 23);
			this.btneliminar.TabIndex = 11;
			this.btneliminar.Text = "E&liminar";
			this.btneliminar.UseVisualStyleBackColor = true;
			this.btneliminar.Click += new System.EventHandler(this.btneliminar_Click);
			// 
			// btneditar
			// 
			this.btneditar.Location = new System.Drawing.Point(621, 415);
			this.btneditar.Name = "btneditar";
			this.btneditar.Size = new System.Drawing.Size(75, 23);
			this.btneditar.TabIndex = 10;
			this.btneditar.Text = "&Editar";
			this.btneditar.UseVisualStyleBackColor = true;
			this.btneditar.Click += new System.EventHandler(this.btneditar_Click);
			// 
			// btnnuevo
			// 
			this.btnnuevo.Location = new System.Drawing.Point(540, 415);
			this.btnnuevo.Name = "btnnuevo";
			this.btnnuevo.Size = new System.Drawing.Size(75, 23);
			this.btnnuevo.TabIndex = 9;
			this.btnnuevo.Text = "&Nuevo";
			this.btnnuevo.UseVisualStyleBackColor = true;
			this.btnnuevo.Click += new System.EventHandler(this.btnnuevo_Click);
			// 
			// dlistado
			// 
			this.dlistado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dlistado.Location = new System.Drawing.Point(0, -26);
			this.dlistado.Name = "dlistado";
			this.dlistado.RowHeadersWidth = 51;
			this.dlistado.RowTemplate.Height = 24;
			this.dlistado.Size = new System.Drawing.Size(726, 159);
			this.dlistado.TabIndex = 12;
			// 
			// FrmListadoCategoria
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.btneliminar);
			this.Controls.Add(this.btneditar);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.btnnuevo);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.label1);
			this.Name = "FrmListadoCategoria";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.FrmListadoCategoria_Load);
			this.panel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dlistado)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Button btnbuscar;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.Button btneditar;
        private System.Windows.Forms.Button btnnuevo;
        private System.Windows.Forms.DataGridView dlistado;
    }
}