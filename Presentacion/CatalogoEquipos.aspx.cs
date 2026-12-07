using System;
using System.Data;
using System.Data.SqlClient;
using Proyecto_final_AlejandroAguilarArce_P2.Capa_Logica;
using Proyecto_final_AlejandroAguilarArce_P2.CapaDatos;

namespace Proyecto_final_AlejandroAguilarArce_P2.Presentacion
{
    public partial class CatalogoEquipos : System.Web.UI.Page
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
                using (SqlCommand cmd = new SqlCommand("ListarEquipos", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        gvEquipos.DataSource = registro;
                        gvEquipos.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo consultar la informacion de equipos.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int usuarioID;
            if (txtTipoEquipo.Text.Trim() == "" || txtModelo.Text.Trim() == "" || !int.TryParse(txtUsuarioID.Text.Trim(), out usuarioID))
            {
                lblMensaje.Text = "Complete tipo de equipo, modelo y un Usuario ID numerico.";
                return;
            }

            int resultado = Equipos_CL.AgregarEquipo(txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID);
            if (resultado > 0)
            {
                lblMensaje.Text = "Equipo agregado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Verifique que el Usuario ID exista.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            int equipoID;
            int usuarioID;
            if (!int.TryParse(txtEquipoID.Text.Trim(), out equipoID) || txtTipoEquipo.Text.Trim() == "" || txtModelo.Text.Trim() == "" || !int.TryParse(txtUsuarioID.Text.Trim(), out usuarioID))
            {
                lblMensaje.Text = "Indique Equipo ID y Usuario ID validos y complete los campos.";
                return;
            }

            int resultado = Equipos_CL.ActualizarEquipo(equipoID, txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID);
            if (resultado > 0)
            {
                lblMensaje.Text = "Equipo modificado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar. Verifique los identificadores.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtEquipoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Equipo ID numerico para eliminar.";
                return;
            }

            int resultado = Equipos_CL.EliminarEquipo(id);
            if (resultado > 0)
            {
                lblMensaje.Text = "Equipo eliminado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Verifique que el equipo no tenga reparaciones asociadas.";
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtEquipoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Digite un Equipo ID numerico para consultar.";
                return;
            }
            try
            {
                using (SqlConnection Conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT EquipoID, TipoEquipo, Modelo, UsuarioID FROM Equipos WHERE EquipoID = @ID", Conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    using (SqlDataReader registro = cmd.ExecuteReader())
                    {
                        if (registro.Read())
                        {
                            txtEquipoID.Text = registro["EquipoID"].ToString();
                            txtTipoEquipo.Text = registro["TipoEquipo"].ToString();
                            txtModelo.Text = registro["Modelo"].ToString();
                            txtUsuarioID.Text = registro["UsuarioID"].ToString();
                            lblMensaje.Text = "Equipo encontrado. Se muestran sus datos.";
                        }
                        else lblMensaje.Text = "No se encontro un equipo con ese ID.";
                    }
                }
                LlenarGrid();
            }
            catch (Exception) { lblMensaje.Text = "No se pudo consultar el equipo."; }
        }

    }
}
