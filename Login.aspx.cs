using System;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !string.IsNullOrEmpty(cls_usuario.nombre))
            {
                Response.Redirect("~/Presentacion/Menu.aspx");
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtCorreoElectronico.Text.Trim() == "" || txtClave.Text == "")
            {
                lblMensaje.Text = "Digite el correo electronico y la contrasena.";
                return;
            }

            if (Usuarios_CL.ValidarUsuario(txtCorreoElectronico.Text.Trim(), txtClave.Text) == 1)
            {
                Response.Redirect("~/Presentacion/Menu.aspx");
            }
            else
            {
                lblMensaje.Text = "Correo electronico o contrasena incorrectos.";
            }
        }
    }
}
