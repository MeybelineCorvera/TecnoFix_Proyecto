namespace TecnoFix.Clases
{
    //Tabla Usuario
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUser { get; set; }
        public string Clave { get; set; }   //hash SHA-256, nunca la clave real
        public string Rol { get; set; }     //"Administrador", "Tecnico Jefe" o "Tecnico"
        public bool DebeCambiarClave { get; set; }   //true = clave temporal dada por el admin: debe cambiarla al ingresar

        public Usuario Copiar() { return (Usuario)this.MemberwiseClone(); }
    }
}

