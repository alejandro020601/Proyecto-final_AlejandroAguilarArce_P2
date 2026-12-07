using System;

namespace Proyecto_final_AlejandroAguilarArce_P2.CapaDatos
{
    public class Cls_Asignaciones
    {
        private int asignacionID;
        private int reparacionID;
        private int tecnicoID;
        private DateTime fechaAsignacion;

        public int AsignacionID { get { return asignacionID; } set { asignacionID = value; } }
        public int ReparacionID { get { return reparacionID; } set { reparacionID = value; } }
        public int TecnicoID { get { return tecnicoID; } set { tecnicoID = value; } }
        public DateTime FechaAsignacion { get { return fechaAsignacion; } set { fechaAsignacion = value; } }

        public Cls_Asignaciones() { }

        public Cls_Asignaciones(int asignacionID, int reparacionID, int tecnicoID, DateTime fechaAsignacion)
        {
            this.asignacionID = asignacionID;
            this.reparacionID = reparacionID;
            this.tecnicoID = tecnicoID;
            this.fechaAsignacion = fechaAsignacion;
        }
    }
}
