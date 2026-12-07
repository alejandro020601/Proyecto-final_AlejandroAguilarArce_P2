using System;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class Reparaciones_CL
    {


        public static int AgregarReparacion(int equipoID, DateTime fechaSolicitud, string estado)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoID;
                    cmd.Parameters.Add("@FechaSolicitud", SqlDbType.Date).Value = fechaSolicitud;
                    cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 50).Value = estado;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarReparacion(int reparacionID, int equipoID, DateTime fechaSolicitud, string estado)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoID;
                    cmd.Parameters.Add("@FechaSolicitud", SqlDbType.Date).Value = fechaSolicitud;
                    cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 50).Value = estado;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarReparacion(int reparacionID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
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
