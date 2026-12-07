using System;

namespace Proyecto_final_AlejandroAguilarArce_P2.CapaDatos
{
    public class Cls_Reparaciones
    {
        private int reparacionID;
        private int equipoID;
        private DateTime fechaSolicitud;
        private string estado;

        public int ReparacionID { get { return reparacionID; } set { reparacionID = value; } }
        public int EquipoID { get { return equipoID; } set { equipoID = value; } }
        public DateTime FechaSolicitud { get { return fechaSolicitud; } set { fechaSolicitud = value; } }
        public string Estado { get { return estado; } set { estado = value; } }

        public Cls_Reparaciones() { }

        public Cls_Reparaciones(int reparacionID, int equipoID, DateTime fechaSolicitud, string estado)
        {
            this.reparacionID = reparacionID;
            this.equipoID = equipoID;
            this.fechaSolicitud = fechaSolicitud;
            this.estado = estado;
        }
    }
}
