using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocios;

namespace CapaPresentacion
{
    public partial class FrmListadoCategoria : Form
    {
        public FrmListadoCategoria()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FrmListadoCategoria_Load(object sender, EventArgs e)
        {
            this.Top = 0;
            this.Left = 0;

            this.Mostrar();
        }

        public void Mostrar()
        {
            this.dlistado.DataSource = CNCategoria.Listar();
        }

        public void Buscar()
        {
            this.dlistado.DataSource = CNCategoria.BuscarNombre(txtbuscar.Text);
		}
        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            FrmRegistrarCategoria form = new FrmRegistrarCategoria();
            form.Show();
            form.Insert = true;
            this.Hide();

        }

        private void btneditar_Click(object sender, EventArgs e)
        {
			FrmRegistrarCategoria form = new FrmRegistrarCategoria();

			form.Edit = true;
            form.Insert = false;

			form.txtidcategoria.Text = this.dlistado.CurrentRow.Cells["idcategoria"].Value.ToString();
			form.txtdescripcion.Text = this.dlistado.CurrentRow.Cells["descripcion"].Value.ToString();   

			form.Show();
			this.Hide();
		}

        private void btneliminar_Click(object sender, EventArgs e)
        {
			if (dlistado.CurrentRow == null)
			{
				MessageBox.Show("Seleccione un registro");
				return;
			}

			DialogResult opcion = MessageBox.Show(
				"¿Desea eliminar la categoria seleccionado?",
				"Sistema",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (opcion == DialogResult.Yes)
			{
				int id = Convert.ToInt32(
					dlistado.CurrentRow.Cells["idcategoria"].Value);

				string rpta = CNCategoria.Eliminar(id);

				MessageBox.Show(rpta);

				Mostrar(); // refresca la tabla
			}
		}

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
