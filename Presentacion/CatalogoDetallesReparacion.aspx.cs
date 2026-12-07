using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoDetallesReparacion : System.Web.UI.Page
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
                    CargarReparaciones();
                    LlenarGrid();
                }
            }
        }

        private void CargarReparaciones()
        {
            try
            {
                ddlReparacionID.Items.Clear();
                ddlReparacionID.Items.Add(new ListItem("Seleccione una reparacion", ""));
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarReparaciones", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        while (registro.Read())
                        {
                            string texto = registro["ReparacionID"].ToString() + " - Equipo " + registro["EquipoID"].ToString() + " - " + registro["Estado"].ToString();
                            ddlReparacionID.Items.Add(new ListItem(texto, registro["ReparacionID"].ToString()));
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar las reparaciones.";
            }
        }

        private void LlenarGrid()
        {
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarDetallesReparacion", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvDetalles.DataSource = registro;
                        gvDetalles.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar los detalles.";
            }
        }

        private bool LeerFechas(out DateTime fechaInicio, out DateTime? fechaFin)
        {
            fechaFin = null;
            if (!DateTime.TryParse(txtFechaInicio.Text, out fechaInicio))
                return false;
            if (txtFechaFin.Text.Trim() != "")
            {
                DateTime fecha;
                if (!DateTime.TryParse(txtFechaFin.Text, out fecha))
                    return false;
                if (fecha < fechaInicio)
                    return false;
                fechaFin = fecha;
            }
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int reparacionID;
            DateTime fechaInicio;
            DateTime? fechaFin;
            if (!int.TryParse(ddlReparacionID.SelectedValue, out reparacionID) || txtDescripcion.Text.Trim() == "" || !LeerFechas(out fechaInicio, out fechaFin))
            {
                lblMensaje.Text = "Seleccione una reparacion, indique la descripcion y revise las fechas.";
                return;
            }
            if (DetallesReparacion_CL.AgregarDetalleReparacion(reparacionID, txtDescripcion.Text.Trim(), fechaInicio, fechaFin) > 0)
            {
                lblMensaje.Text = "Detalle agregado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el detalle.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int detalleID, reparacionID;
            DateTime fechaInicio;
            DateTime? fechaFin;
            if (!int.TryParse(txtDetalleID.Text.Trim(), out detalleID) || !int.TryParse(ddlReparacionID.SelectedValue, out reparacionID) || txtDescripcion.Text.Trim() == "" || !LeerFechas(out fechaInicio, out fechaFin))
            {
                lblMensaje.Text = "Indique un ID y complete la reparacion, descripcion y fechas.";
                return;
            }
            if (DetallesReparacion_CL.ActualizarDetalleReparacion(detalleID, reparacionID, txtDescripcion.Text.Trim(), fechaInicio, fechaFin) > 0)
            {
                lblMensaje.Text = "Detalle modificado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar el detalle. Verifique el ID.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int detalleID;
            if (!int.TryParse(txtDetalleID.Text.Trim(), out detalleID))
            {
                lblMensaje.Text = "Digite un Detalle ID numerico.";
                return;
            }
            if (DetallesReparacion_CL.EliminarDetalleReparacion(detalleID) > 0)
            {
                lblMensaje.Text = "Detalle eliminado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar el detalle. Verifique el ID.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDetalleID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Detalle ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin FROM DetallesReparacion WHERE DetalleID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtDetalleID.Text = registro["DetalleID"].ToString();
                            ddlReparacionID.SelectedValue = registro["ReparacionID"].ToString();
                            txtDescripcion.Text = registro["Descripcion"].ToString();
                            txtFechaInicio.Text = Convert.ToDateTime(registro["FechaInicio"]).ToString("yyyy-MM-dd");
                            txtFechaFin.Text = registro["FechaFin"] == DBNull.Value ? "" : Convert.ToDateTime(registro["FechaFin"]).ToString("yyyy-MM-dd");
                            lblMensaje.Text = "Detalle encontrado. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro un detalle con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar el detalle. Verifique que la reparacion asociada este disponible."; }
        }

    }
}
