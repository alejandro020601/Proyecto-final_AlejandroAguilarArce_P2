using System;

namespace Proyecto_final_AlejandroAguilarArce_P2.CapaDatos
{
    public class Cls_Equipos
    {
        private int equipoID;
        private string tipoEquipo;
        private string modelo;
        private int usuarioID;

        public int EquipoID { get { return equipoID; } set { equipoID = value; } }
        public string TipoEquipo { get { return tipoEquipo; } set { tipoEquipo = value; } }
        public string Modelo { get { return modelo; } set { modelo = value; } }
        public int UsuarioID { get { return usuarioID; } set { usuarioID = value; } }

        public Cls_Equipos() { }

        public Cls_Equipos(int equipoID, string tipoEquipo, string modelo, int usuarioID)
        {
            this.equipoID = equipoID;
            this.tipoEquipo = tipoEquipo;
            this.modelo = modelo;
            this.usuarioID = usuarioID;
        }
    }
}
