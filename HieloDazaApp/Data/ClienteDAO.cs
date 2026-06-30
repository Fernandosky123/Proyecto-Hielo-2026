using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using HieloDazaApp.Models;

namespace HieloDazaApp.Data
{
    public class ClienteDAO
    {
        Conexion conexion = new Conexion();

        public bool Guardar(Cliente cliente)
        {
            try
            {
                SqlConnection cn = conexion.AbrirConexion();

                string sql = @"INSERT INTO Clientes
                              (Nombre,Apellido,CI,Telefono,Direccion)
                              VALUES
                              (@Nombre,@Apellido,@CI,@Telefono,@Direccion)";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                cmd.Parameters.AddWithValue("@CI", cliente.CI);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                cmd.ExecuteNonQuery();

                conexion.CerrarConexion();

                return true;
            }
            catch
            {
                conexion.CerrarConexion();
                return false;
            }
        }
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            try
            {
                SqlConnection cn = conexion.AbrirConexion();

                string sql = "SELECT * FROM Clientes";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);

                da.Fill(dt);

                conexion.CerrarConexion();
            }
            catch
            {
                conexion.CerrarConexion();
            }

            return dt;
        }
        public bool Editar(Cliente cliente)
        {
            try
            {
                SqlConnection cn = conexion.AbrirConexion();

                string sql = @"UPDATE Clientes
                       SET Nombre=@Nombre,
                           Apellido=@Apellido,
                           CI=@CI,
                           Telefono=@Telefono,
                           Direccion=@Direccion
                       WHERE IdCliente=@IdCliente";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                cmd.Parameters.AddWithValue("@CI", cliente.CI);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                cmd.ExecuteNonQuery();

                conexion.CerrarConexion();

                return true;
            }
            catch
            {
                conexion.CerrarConexion();
                return false;
            }
        }
        public bool Eliminar(int idCliente)
        {
            try
            {
                SqlConnection cn = conexion.AbrirConexion();

                string sql = "DELETE FROM Clientes WHERE IdCliente=@IdCliente";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                cmd.ExecuteNonQuery();

                conexion.CerrarConexion();

                return true;
            }
            catch
            {
                conexion.CerrarConexion();
                return false;
            }
        }
        public DataTable Buscar(string nombre)
        {
            DataTable dt = new DataTable();

            SqlConnection cn = conexion.AbrirConexion();

            string sql = @"SELECT * FROM Clientes
                   WHERE Nombre LIKE @Nombre
                   OR Apellido LIKE @Nombre";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@Nombre", "%" + nombre + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            conexion.CerrarConexion();

            return dt;
        }
    }
}
