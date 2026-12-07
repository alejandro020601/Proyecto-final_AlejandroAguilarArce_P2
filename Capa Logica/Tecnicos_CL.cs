using System;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class Tecnicos_CL
    {


        public static int AgregarTecnico(string nombre, string especialidad)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarTecnico", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = especialidad;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarTecnico(int tecnicoID, string nombre, string especialidad)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarTecnico", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoID;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = especialidad;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarTecnico(int tecnicoID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarTecnico", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoID;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

    }
}
