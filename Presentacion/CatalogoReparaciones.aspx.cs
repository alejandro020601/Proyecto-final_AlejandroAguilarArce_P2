using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoReparaciones : System.Web.UI.Page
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
                    CargarEquipos();
                    LlenarGrid();
                }
            }
        }

        private void CargarEquipos()
        {
            try
            {
                ddlEquipoID.Items.Clear();
                ddlEquipoID.Items.Add(new ListItem("Seleccione un equipo", ""));
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarEquipos", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        while (registro.Read())
                        {
                            string texto = registro["EquipoID"].ToString() + " - " + registro["Modelo"].ToString();
                            ddlEquipoID.Items.Add(new ListItem(texto, registro["EquipoID"].ToString()));
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar los equipos.";
            }
        }

        private void LlenarGrid()
        {
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarReparaciones", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvReparaciones.DataSource = registro;
                        gvReparaciones.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar las reparaciones.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int equipoID;
            DateTime fechaSolicitud;
            if (!int.TryParse(ddlEquipoID.SelectedValue, out equipoID) ||
                !DateTime.TryParse(txtFechaSolicitud.Text, out fechaSolicitud) ||
                txtEstado.Text.Trim() == "")
            {
                lblMensaje.Text = "Seleccione un equipo e indique la fecha y el estado.";
                return;
            }

            if (Reparaciones_CL.AgregarReparacion(equipoID, fechaSolicitud, txtEstado.Text.Trim()) > 0)
            {
                lblMensaje.Text = "Reparacion agregada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar la reparacion.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int reparacionID, equipoID;
            DateTime fechaSolicitud;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out reparacionID) ||
                !int.TryParse(ddlEquipoID.SelectedValue, out equipoID) ||
                !DateTime.TryParse(txtFechaSolicitud.Text, out fechaSolicitud) ||
                txtEstado.Text.Trim() == "")
            {
                lblMensaje.Text = "Indique un ID, equipo, fecha y estado validos.";
                return;
            }

            if (Reparaciones_CL.ActualizarReparacion(reparacionID, equipoID, fechaSolicitud, txtEstado.Text.Trim()) > 0)
            {
                lblMensaje.Text = "Reparacion modificada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar la reparacion. Verifique el ID.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int reparacionID;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out reparacionID))
            {
                lblMensaje.Text = "Digite un Reparacion ID numerico.";
                return;
            }
            if (Reparaciones_CL.EliminarReparacion(reparacionID) > 0)
            {
                lblMensaje.Text = "Reparacion eliminada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise si tiene detalles o asignaciones asociadas.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Reparacion ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT ReparacionID, EquipoID, FechaSolicitud, Estado FROM Reparaciones WHERE ReparacionID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtReparacionID.Text = registro["ReparacionID"].ToString();
                            ddlEquipoID.SelectedValue = registro["EquipoID"].ToString();
                            txtFechaSolicitud.Text = Convert.ToDateTime(registro["FechaSolicitud"]).ToString("yyyy-MM-dd");
                            txtEstado.Text = registro["Estado"].ToString();
                            lblMensaje.Text = "Reparacion encontrada. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro una reparacion con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar la reparacion. Verifique que el equipo asociado este disponible."; }
        }

    }
}
