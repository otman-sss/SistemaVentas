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
    public partial class FrmListadoCliente : Form
    {
        public FrmListadoCliente()
        {
            InitializeComponent();
        }

        private void FrmListadoCliente_Load(object sender, EventArgs e)
        {
            this.Top = 0;
            this.Left = 0;

            Mostrar();
        }

        public void Mostrar()
        {
            this.dlistado.DataSource = CNCliente.Listar();
        }

        public void BuscarNombre()
        {
			this.dlistado.DataSource = CNCliente.BuscarNombre(txtbuscar.Text);
		}

		public void BuscarDni()
		{
			this.dlistado.DataSource = CNCliente.BuscarDni(txtbuscar.Text);
		}

        private void btnnuevo_Click(object sender, EventArgs e)
        {
			FrmRegistrarCliente form = new FrmRegistrarCliente();

			form.Insert = true;

			form.Show();
			this.Hide();
		}

        private void btneditar_Click(object sender, EventArgs e)
        {
			FrmRegistrarCliente form = new FrmRegistrarCliente();

			form.Edit = true;

			form.txtidcliente.Text = this.dlistado.CurrentRow.Cells["idcliente"].Value.ToString();
			form.txtnombre.Text = this.dlistado.CurrentRow.Cells["nombre"].Value.ToString();
			form.txtapellidos.Text = this.dlistado.CurrentRow.Cells["apellidos"].Value.ToString();
			form.txtdni.Text = this.dlistado.CurrentRow.Cells["dni"].Value.ToString();
			form.txtrfc.Text = this.dlistado.CurrentRow.Cells["idcliente"].Value.ToString();
			form.txttelefono.Text = this.dlistado.CurrentRow.Cells["telefono"].Value.ToString();

			string estado = this.dlistado.CurrentRow.Cells["estado"].Value.ToString();
			if (estado == "ACTIVO")
			{
				form.rbactivo.Checked = true;
			}
			else
			{
				form.rbinactivo.Checked = true;
			}
			form.Show();
			this.Hide();
		}

        private void dlistado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
			if (rbtnnombre.Checked)
			{
				BuscarNombre();
			}
			else if (rbtndni.Checked)
			{
				BuscarDni();
			}
			else
			{
				MessageBox.Show("seleccione un crriterio de busuqeda.",
					"Sistema de Ventas,",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

        private void btneliminar_Click(object sender, EventArgs e)
        {
			if (dlistado.CurrentRow == null)
			{
				MessageBox.Show("Seleccione un registro");
				return;
			}

			DialogResult opcion = MessageBox.Show(
				"¿Desea eliminar el cliente seleccionado?",
				"Sistema",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (opcion == DialogResult.Yes)
			{
				int id = Convert.ToInt32(
					dlistado.CurrentRow.Cells["idcliente"].Value);

				string rpta = CNCliente.Eliminar(id);

				MessageBox.Show(rpta);

				Mostrar(); // refresca la tabla
			}
		}

       
    }
}
