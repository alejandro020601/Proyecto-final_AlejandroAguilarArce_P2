using System;
using System.Data;
using System.Data.SqlClient;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoTecnicos : System.Web.UI.Page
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
                using (SqlCommand cmd = new SqlCommand("ListarTecnicos", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvTecnicos.DataSource = registro;
                        gvTecnicos.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo consultar la informacion de tecnicos.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtEspecialidad.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete el nombre y la especialidad del tecnico.";
                return;
            }

            int resultado = Tecnicos_CL.AgregarTecnico(txtNombre.Text.Trim(), txtEspecialidad.Text.Trim());
            if (resultado > 0)
            {
                lblMensaje.Text = "Tecnico agregado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el tecnico.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out id) || txtNombre.Text.Trim() == "" || txtEspecialidad.Text.Trim() == "")
            {
                lblMensaje.Text = "Indique un Tecnico ID valido y complete los campos.";
                return;
            }

            int resultado = Tecnicos_CL.ActualizarTecnico(id, txtNombre.Text.Trim(), txtEspecialidad.Text.Trim());
            if (resultado > 0)
            {
                lblMensaje.Text = "Tecnico modificado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar el tecnico. Verifique el ID.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Tecnico ID numerico para eliminar.";
                return;
            }

            int resultado = Tecnicos_CL.EliminarTecnico(id);
            if (resultado > 0)
            {
                lblMensaje.Text = "Tecnico eliminado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Verifique que el tecnico no tenga asignaciones.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Tecnico ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT TecnicoID, Nombre, Especialidad FROM Tecnicos WHERE TecnicoID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtTecnicoID.Text = registro["TecnicoID"].ToString();
                            txtNombre.Text = registro["Nombre"].ToString();
                            txtEspecialidad.Text = registro["Especialidad"].ToString();
                            lblMensaje.Text = "Tecnico encontrado. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro un tecnico con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar el tecnico."; }
        }

    }
}
