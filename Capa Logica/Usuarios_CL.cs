using System;
using System.Data;
using System.Data.SqlClient;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica
{
    public class Usuarios_CL
    {


        public static int AgregarUsuario(string nombre, string correoElectronico, string telefono, string clave)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("IngresarUsuario", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = telefono;
                    cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 50).Value = clave;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarUsuario(int usuarioID, string nombre, string correoElectronico, string telefono, string clave)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ActualizarUsuario", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioID;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = telefono;
                    cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 50).Value = clave;
                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarUsuario(int usuarioID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("BorrarUsuario", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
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

        public static int ValidarUsuario(string correoElectronico, string clave)
        {
            cls_usuario.correo = correoElectronico;
            cls_usuario.clave = clave;
            cls_usuario.nombre = string.Empty;
            int resultado = 0;

            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ValidarUsuario", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = cls_usuario.correo;
                    cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 50).Value = cls_usuario.clave;

                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            cls_usuario.nombre = registro["Nombre"].ToString();
                            resultado = 1;
                        }
                    }
                }
            }
            catch (Exception)
            {
                resultado = 0;
            }

            return resultado;
        }

    }
}
