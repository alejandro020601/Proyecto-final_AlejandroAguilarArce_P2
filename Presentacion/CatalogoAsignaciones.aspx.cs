using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoAsignaciones : System.Web.UI.Page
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
                    CargarTecnicos();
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

        private void CargarTecnicos()
        {
            try
            {
                ddlTecnicoID.Items.Clear();
                ddlTecnicoID.Items.Add(new ListItem("Seleccione un tecnico", ""));
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarTecnicos", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        while (registro.Read())
                        {
                            string texto = registro["TecnicoID"].ToString() + " - " + registro["Nombre"].ToString();
                            ddlTecnicoID.Items.Add(new ListItem(texto, registro["TecnicoID"].ToString()));
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar los tecnicos.";
            }
        }

        private void LlenarGrid()
        {
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("ListarAsignaciones", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvAsignaciones.DataSource = registro;
                        gvAsignaciones.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron consultar las asignaciones.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int reparacionID, tecnicoID;
            DateTime fechaAsignacion;
            if (!int.TryParse(ddlReparacionID.SelectedValue, out reparacionID) || !int.TryParse(ddlTecnicoID.SelectedValue, out tecnicoID) ||
                !DateTime.TryParse(txtFechaAsignacion.Text, out fechaAsignacion))
            {
                lblMensaje.Text = "Seleccione una reparacion, un tecnico y una fecha.";
                return;
            }
            if (Asignaciones_CL.AgregarAsignacion(reparacionID, tecnicoID, fechaAsignacion) > 0)
            {
                lblMensaje.Text = "Asignacion agregada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar la asignacion.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int asignacionID, reparacionID, tecnicoID;
            DateTime fechaAsignacion;
            if (!int.TryParse(txtAsignacionID.Text.Trim(), out asignacionID) || !int.TryParse(ddlReparacionID.SelectedValue, out reparacionID) ||
                !int.TryParse(ddlTecnicoID.SelectedValue, out tecnicoID) ||
                !DateTime.TryParse(txtFechaAsignacion.Text, out fechaAsignacion))
            {
                lblMensaje.Text = "Indique el ID y complete la reparacion, tecnico y fecha.";
                return;
            }
            if (Asignaciones_CL.ActualizarAsignacion(asignacionID, reparacionID, tecnicoID, fechaAsignacion) > 0)
            {
                lblMensaje.Text = "Asignacion modificada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar la asignacion. Verifique el ID.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int asignacionID;
            if (!int.TryParse(txtAsignacionID.Text.Trim(), out asignacionID))
            {
                lblMensaje.Text = "Digite un Asignacion ID numerico.";
                return;
            }
            if (Asignaciones_CL.EliminarAsignacion(asignacionID) > 0)
            {
                lblMensaje.Text = "Asignacion eliminada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar la asignacion. Verifique el ID.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAsignacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Asignacion ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT AsignacionID, ReparacionID, TecnicoID, FechaAsignacion FROM Asignaciones WHERE AsignacionID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtAsignacionID.Text = registro["AsignacionID"].ToString();
                            ddlReparacionID.SelectedValue = registro["ReparacionID"].ToString();
                            ddlTecnicoID.SelectedValue = registro["TecnicoID"].ToString();
                            txtFechaAsignacion.Text = Convert.ToDateTime(registro["FechaAsignacion"]).ToString("yyyy-MM-dd");
                            lblMensaje.Text = "Asignacion encontrada. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro una asignacion con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar la asignacion. Verifique los datos relacionados."; }
        }

    }
}
