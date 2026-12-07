using System;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class Menu : System.Web.UI.Page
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
                    lblUsuario.Text = "Bienvenido, " + cls_usuario.nombre;
                }
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            cls_usuario.clave = string.Empty;
            cls_usuario.correo = string.Empty;
            cls_usuario.nombre = string.Empty;
            Response.Redirect("~/Login.aspx");
        }
    }
}
