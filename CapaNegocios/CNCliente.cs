using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;

namespace CapaNegocios
{
    public class CNCliente
    {
		public static DataTable Listar()
		{
			CDCliente Datos = new CDCliente();
			return Datos.Listar();
		}
		//METODO PARA GUARDAR CLIENTE
		public static string Guardar(String nombre, string apellidos, string dni, string rfc, string telefono, string estado)
		{
			CDCliente Datos = new CDCliente();
			Datos.Nombre = nombre;
			Datos.Apellidos = apellidos;
			Datos.Dni = dni; 
			Datos.Rfc = rfc;
			Datos.Telefono = telefono;
			Datos.Estado = estado;
			return Datos.Guardar(Datos);
		}
		//METODO PARA EDITAR CLIENTE
		public static string Editar(int idcliente, string nombre, string apellidos, string dni, string rfc, string telefono, string estado)
		{
			CDCliente Datos = new CDCliente();
			Datos.Idcliente = idcliente;
			Datos.Nombre = nombre;
			Datos.Apellidos = apellidos;
			Datos.Dni = dni;
			Datos.Rfc = rfc;
			Datos.Telefono = telefono;
			Datos.Estado = estado;
			return Datos.Editar(Datos);
		}
		//METODO PARA ELIMINAR CLIENTE
		public static string Eliminar(int idcliente)
		{
			CDCliente Datos = new CDCliente();
			Datos.Idcliente = idcliente;
			return Datos.Eliminar(Datos);
		}
		//METODO  PARA BUSCAR POR NOMBRE
		public static DataTable BuscarNombre(string textobuscar)
		{
			CDCliente Datos = new CDCliente();
			Datos.Buscar = textobuscar;
			return Datos.BuscarNombre(Datos);
		}
		//METODO PARA BUSCAR POR DNI
		public static DataTable BuscarDni(string textobuscar)
		{
			CDCliente Datos = new CDCliente();
			Datos.Buscar = textobuscar;
			return Datos.BuscarDni(Datos);
		}


	}
}
