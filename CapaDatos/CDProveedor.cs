using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
	public class CDProveedor
	{
		public int Idproveedor { get; set; }
		public string Razonsocial { get; set; }
		public string Dni { get; set; }
		public string Rfc { get; set; }
		public string Telefono { get; set; }
		public string Direccion { get; set; }
		public string Estado { get; set; }
		public string Buscar { get; set; }

		public DataTable Listar()
		{
			DataTable resul = new DataTable("proveedor");
			SqlConnection conexion = new SqlConnection();

			try
			{
				conexion.ConnectionString = Conexion.Conn;
				SqlCommand Cmd = new SqlCommand("splistar_proveedor", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;

				SqlDataAdapter SqlDat = new SqlDataAdapter(Cmd);
				SqlDat.Fill(resul);
			}
			catch (Exception ex)
			{
				resul = null;
				throw ex;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}
			return resul;

		}

		public string Guardar(CDProveedor prov)
		{
			string resul = "";
			SqlConnection conexion = new SqlConnection();
			try
			{
				conexion.ConnectionString = Conexion.Conn;
				conexion.Open();
				SqlCommand Cmd = new SqlCommand("spguardar_proveedor", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;

				Cmd.Parameters.AddWithValue("@idproveedor", SqlDbType.Int).Direction = ParameterDirection.Output;
				Cmd.Parameters.AddWithValue("@razonsocial", prov.Razonsocial);
				Cmd.Parameters.AddWithValue("@dni", prov.Dni);
				Cmd.Parameters.AddWithValue("@rfc", prov.Rfc);
				Cmd.Parameters.AddWithValue("@telefono", prov.Telefono);
				Cmd.Parameters.AddWithValue("@direccion", prov.Direccion);
				Cmd.Parameters.AddWithValue("@estado", prov.Estado);


				resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se pudo guardaron los datos";
			}
			catch (Exception ex)
			{
				resul = ex.Message;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}
			return resul;
		}

		public string Editar(CDProveedor prov)
		{
			string resul = "";
			SqlConnection conexion = new SqlConnection();
			try
			{
				conexion.ConnectionString = Conexion.Conn;
				conexion.Open();
				SqlCommand Cmd = new SqlCommand("speditar_proveedor", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;

				Cmd.Parameters.AddWithValue("@idproveedor", SqlDbType.Int).Direction = ParameterDirection.Output;
				Cmd.Parameters.AddWithValue("@razonsocial", prov.Razonsocial);
				Cmd.Parameters.AddWithValue("@dni", prov.Dni);
				Cmd.Parameters.AddWithValue("@rfc", prov.Rfc);
				Cmd.Parameters.AddWithValue("@telefono", prov.Telefono);
				Cmd.Parameters.AddWithValue("@direccion", prov.Direccion);
				Cmd.Parameters.AddWithValue("@estado", prov.Estado);


				resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se editaron los datos";
			}
			catch (Exception ex)
			{
				resul = ex.Message;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}
			return resul;
		}

		public string Eliminar(CDProveedor prov)
		{
			string resul = "";
			SqlConnection conexion = new SqlConnection();
			try
			{
				conexion.ConnectionString = Conexion.Conn;
				conexion.Open();
				SqlCommand Cmd = new SqlCommand("speliminar_proveedor", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;

				Cmd.Parameters.AddWithValue("@idproveedor", prov.Idproveedor);

				resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar el registro";
			}
			catch (Exception ex)
			{
				resul = ex.Message;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}
			return resul;
		}

		public DataTable BuscarRazonsocial(CDProveedor prov)
		{
			DataTable resul = new DataTable("proveedor");
			SqlConnection conexion = new SqlConnection();
			try
			{
				conexion.ConnectionString = Conexion.Conn;
				SqlCommand Cmd = new SqlCommand("spbuscar_proveedor_razonsocial", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;
				Cmd.Parameters.AddWithValue("@razonsocial", prov.Buscar);
				SqlDataAdapter SqlDat = new SqlDataAdapter(Cmd);
				SqlDat.Fill(resul);
			}
			catch (Exception ex)
			{
				resul = null;
				throw ex;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}

			return resul;

		}

		public DataTable BuscarDni(CDProveedor prov)
		{
			DataTable resul = new DataTable("cliente");
			SqlConnection conexion = new SqlConnection();
			try
			{
				conexion.ConnectionString = Conexion.Conn;
				SqlCommand Cmd = new SqlCommand("spbuscar_proveedor_dni", conexion);
				Cmd.CommandType = CommandType.StoredProcedure;
				Cmd.Parameters.AddWithValue("@dni", prov.Buscar);
				SqlDataAdapter SqlDat = new SqlDataAdapter(Cmd);
				SqlDat.Fill(resul);
			}
			catch (Exception ex)
			{
				resul = null;
				throw ex;
			}
			finally
			{
				if (conexion.State == ConnectionState.Open)
				{
					conexion.Close();
				}
			}

			return resul;

		}
	}
}
