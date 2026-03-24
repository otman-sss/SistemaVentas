using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocios;

namespace CapaPresentacion
{
    public partial class FrmListadoProducto : Form
    {
		public FrmListadoProducto()
        {
            InitializeComponent();
        }

        private void FrmListadoProducto_Load(object sender, EventArgs e)
        {
            this.Top = 0;
            this.Left = 0;
			Mostrar();
        }

		public void Mostrar()
		{
			this.dlistado.DataSource = CNProducto.Listar();
		}

		public void BuscarNombre()
		{
			this.dlistado.DataSource = CNProducto.BuscarNombre(txtbuscar.Text);
		}

		public void BuscarCodigo()
		{
			this.dlistado.DataSource = CNProducto.BuscarCodigo(txtbuscar.Text);
		}

		private void btnbuscar_Click(object sender, EventArgs e)
		{
			if (rbtnnombre.Checked)
			{
				BuscarNombre();
			}
			else if (rbtncodigo.Checked)
			{
				BuscarCodigo();
			}
			else
			{
				MessageBox.Show("seleccione un criterio de busuqeda.",
					"Sistema de Ventas,",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

        private void btnnuevo_Click(object sender, EventArgs e)
        {
			FrmRegistrarProducto form = new FrmRegistrarProducto();
			form.Insert = true;
			form.Show();

		}

		private void btneditar_Click(object sender, EventArgs e)
		{
			FrmRegistrarProducto form = new FrmRegistrarProducto();

			form.Edit = true;

			form.txtidproducto.Text = this.dlistado.CurrentRow.Cells["idproducto"].Value.ToString();
			form.txtcodigo.Text = this.dlistado.CurrentRow.Cells["codigo"].Value.ToString();
			form.txtnombre.Text = this.dlistado.CurrentRow.Cells["nombre"].Value.ToString();
			form.txtdescripcion.Text = this.dlistado.CurrentRow.Cells["descripcion"].Value.ToString();
			form.txtpreciocompra.Text = this.dlistado.CurrentRow.Cells["precio_compra"].Value.ToString();
			form.txtprecioventa.Text = this.dlistado.CurrentRow.Cells["precio_venta"].Value.ToString();

			form.dtfechaingreso.Value = Convert.ToDateTime(this.dlistado.CurrentRow.Cells["f_ingreso"].Value);
			form.dtfechavencimiento.Value = Convert.ToDateTime(this.dlistado.CurrentRow.Cells["f_vencimiento"].Value);

			string estado = this.dlistado.CurrentRow.Cells["estado"].Value.ToString();

			if (estado == "ACTIVO")
				form.rbactivo.Checked = true;
			else
				form.rbinactivo.Checked = true;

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
				"¿Desea eliminar el producto seleccionado?",
				"Sistema",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (opcion == DialogResult.Yes)
			{
				int id = Convert.ToInt32(
					dlistado.CurrentRow.Cells["idproducto"].Value);

				string rpta = CNProducto.Eliminar(id);

				MessageBox.Show(rpta);

				Mostrar(); // refresca la tabla
			}
		}
	}
}
