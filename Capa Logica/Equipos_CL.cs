using System;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class Equipos_CL
    {


        public static int AgregarEquipo(string tipoEquipo, string modelo, int usuarioID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarEquipo", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 100).Value = tipoEquipo;
                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = modelo;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioID;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarEquipo(int equipoID, string tipoEquipo, string modelo, int usuarioID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarEquipo", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoID;
                    cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 100).Value = tipoEquipo;
                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = modelo;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioID;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarEquipo(int equipoID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarEquipo", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoID;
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
