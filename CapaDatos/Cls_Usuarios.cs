using System;

namespace Proyecto_final_AlejandroAguilarArce_P2.CapaDatos
{
    public class Cls_Usuarios
    {
        private int usuarioID;
        private string nombre;
        private string correoElectronico;
        private string telefono;
        private string clave;

        public int UsuarioID { get { return usuarioID; } set { usuarioID = value; } }
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string CorreoElectronico { get { return correoElectronico; } set { correoElectronico = value; } }
        public string Telefono { get { return telefono; } set { telefono = value; } }
        public string Clave { get { return clave; } set { clave = value; } }

        public Cls_Usuarios() { }

        public Cls_Usuarios(int usuarioID, string nombre, string correoElectronico, string telefono, string clave)
        {
            this.usuarioID = usuarioID;
            this.nombre = nombre;
            this.correoElectronico = correoElectronico;
            this.telefono = telefono;
            this.clave = clave;
        }
    }
}
