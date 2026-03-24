using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using System.Data.SqlClient;


namespace CapaNegocios
{
    public class CNCategoria
    {
		public static DataTable Listar()
		{
			CDCategoria Datos = new CDCategoria();
			return Datos.Listar();
		}
		//METODO PARA GUARDAR CLIENTE
		public static string Guardar(String descripcion)
		{
			CDCategoria Datos = new CDCategoria();
			Datos.Descripcion = descripcion;
			return Datos.Guardar(Datos);

		}
		//METODO PARA EDITAR CLIENTE
		public static string Editar(int idcategoria, string descripcion)
		{
			CDCategoria Datos = new CDCategoria();
			Datos.IdCategoria = idcategoria;
			Datos.Descripcion = descripcion;
			return Datos.Editar(Datos);

		}
		//METODO PARA ELIMINAR CLIENTE
		public static string Eliminar(int idcategoria)
		{
			CDCategoria Datos = new CDCategoria();
			Datos.IdCategoria = idcategoria;
			return Datos.Eliminar(Datos);
		}
		//METODO  PARA BUSCAR POR NOMBRE
		public static DataTable BuscarNombre(string textobuscar)
		{
			CDCategoria Datos = new CDCategoria();
			Datos.Buscar = textobuscar;
			return Datos.BuscarNombre(Datos);
		}

	}
}

