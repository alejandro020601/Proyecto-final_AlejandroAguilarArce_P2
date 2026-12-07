using System;

namespace Proyecto_final_AlejandroAguilarArce_P2
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}
