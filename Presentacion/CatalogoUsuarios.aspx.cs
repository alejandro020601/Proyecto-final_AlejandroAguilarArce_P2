using System;
using System.Data;
using System.Data.SqlClient;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoUsuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(cls_usuario.nombre))
                {
                    Response.Redirect("~/Login.aspx");
                }
                else
                {
                    LlenarGrid();
                }
            }
        }

        private void LlenarGrid()
        {
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarUsuarios", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvUsuarios.DataSource = registro;
                        gvUsuarios.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo consultar la informacion de usuarios.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtCorreoElectronico.Text.Trim() == "" || txtTelefono.Text.Trim() == "" || txtClave.Text == "")
            {
                lblMensaje.Text = "Complete todos los campos para agregar el usuario.";
                return;
            }

            int resultado = Usuarios_CL.AgregarUsuario(txtNombre.Text.Trim(), txtCorreoElectronico.Text.Trim(), txtTelefono.Text.Trim(), txtClave.Text);
            if (resultado > 0)
            {
                lblMensaje.Text = "Usuario agregado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el usuario. Verifique que el correo no este registrado.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out id) || txtNombre.Text.Trim() == "" || txtCorreoElectronico.Text.Trim() == "" || txtTelefono.Text.Trim() == "" || txtClave.Text == "")
            {
                lblMensaje.Text = "Indique un Usuario ID valido y complete todos los campos.";
                return;
            }

            int resultado = Usuarios_CL.ActualizarUsuario(id, txtNombre.Text.Trim(), txtCorreoElectronico.Text.Trim(), txtTelefono.Text.Trim(), txtClave.Text);
            if (resultado > 0)
            {
                lblMensaje.Text = "Usuario modificado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar el usuario. Verifique el ID y el correo.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Usuario ID numerico para eliminar.";
                return;
            }

            int resultado = Usuarios_CL.EliminarUsuario(id);
            if (resultado > 0)
            {
                lblMensaje.Text = "Usuario eliminado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Verifique el ID y que el usuario no tenga equipos asociados.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Usuario ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT UsuarioID, Nombre, CorreoElectronico, Telefono, Clave FROM Usuarios WHERE UsuarioID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtUsuarioID.Text = registro["UsuarioID"].ToString();
                            txtNombre.Text = registro["Nombre"].ToString();
                            txtCorreoElectronico.Text = registro["CorreoElectronico"].ToString();
                            txtTelefono.Text = registro["Telefono"].ToString();
                            txtClave.Text = registro["Clave"].ToString();
                            lblMensaje.Text = "Usuario encontrado. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro un usuario con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar el usuario."; }
        }

    }
}
