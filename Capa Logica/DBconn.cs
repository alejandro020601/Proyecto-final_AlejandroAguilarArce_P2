using System.Configuration;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            string s = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            return conexion;
        }
    }
}
