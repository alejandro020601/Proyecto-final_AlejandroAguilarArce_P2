using System;

namespace Proyecto_final_AlejandroAguilarArce_P2.CapaDatos
{
    public class Cls_DetallesReparacion
    {
        private int detalleID;
        private int reparacionID;
        private string descripcion;
        private DateTime fechaInicio;
        private DateTime? fechaFin;

        public int DetalleID { get { return detalleID; } set { detalleID = value; } }
        public int ReparacionID { get { return reparacionID; } set { reparacionID = value; } }
        public string Descripcion { get { return descripcion; } set { descripcion = value; } }
        public DateTime FechaInicio { get { return fechaInicio; } set { fechaInicio = value; } }
        public DateTime? FechaFin { get { return fechaFin; } set { fechaFin = value; } }

        public Cls_DetallesReparacion() { }

        public Cls_DetallesReparacion(int detalleID, int reparacionID, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            this.detalleID = detalleID;
            this.reparacionID = reparacionID;
            this.descripcion = descripcion;
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
        }
    }
}
