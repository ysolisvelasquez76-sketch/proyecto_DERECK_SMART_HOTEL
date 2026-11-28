using System;
using System.Data.SqlClient;

namespace DERECK_SMART_HOTEL
{
    internal class Conexion
    {
        private static string cadena =
            @"Data Source=localhost;
              Initial Catalog=HOTEL_DERECK;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}