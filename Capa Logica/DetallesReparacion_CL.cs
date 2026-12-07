using System;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class DetallesReparacion_CL
    {


        public static int AgregarDetalleReparacion(int reparacionID, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarDetalleReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 250).Value = descripcion;
                    cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio;
                    cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = (fechaFin.HasValue ? (object)fechaFin.Value : DBNull.Value);
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarDetalleReparacion(int detalleID, int reparacionID, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarDetalleReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleID;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 250).Value = descripcion;
                    cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio;
                    cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = (fechaFin.HasValue ? (object)fechaFin.Value : DBNull.Value);
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarDetalleReparacion(int detalleID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarDetalleReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleID;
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
