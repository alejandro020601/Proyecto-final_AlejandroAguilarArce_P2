using System;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class Asignaciones_CL
    {


        public static int AgregarAsignacion(int reparacionID, int tecnicoID, DateTime fechaAsignacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarAsignacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoID;
                    cmd.Parameters.Add("@FechaAsignacion", SqlDbType.Date).Value = fechaAsignacion;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarAsignacion(int asignacionID, int reparacionID, int tecnicoID, DateTime fechaAsignacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarAsignacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionID;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoID;
                    cmd.Parameters.Add("@FechaAsignacion", SqlDbType.Date).Value = fechaAsignacion;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarAsignacion(int asignacionID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarAsignacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionID;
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
