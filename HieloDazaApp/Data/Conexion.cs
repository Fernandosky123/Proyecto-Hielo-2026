using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace HieloDazaApp.Data
{
    public class Conexion
    {
        private SqlConnection conexion = new SqlConnection(

        @"Data Source=(localdb)\ProjectModels;

        Initial Catalog=HieloDazaDB;

        Integrated Security=True");

        public SqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public void CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}
