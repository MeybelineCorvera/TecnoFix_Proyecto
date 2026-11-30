namespace TecnoFix.Clases
{
    //se guarda al usuario que inicio sesion mientras la aplicacion esta abierta
    public static class Sesion
    {
        public static Usuario Actual { get; set; }

        public static bool HayUsuario { get { return Actual != null; } }
        public static bool EsAdministrador { get { return Actual != null && Actual.Rol == "Administrador"; } }
        public static bool EsJefe { get { return Actual != null && Actual.Rol == "Tecnico Jefe"; } }

        //El administrador y el tecnico jefe ven y administran todo; el tecnico comun solo lo suyo
        public static bool VeTodo { get { return EsAdministrador || EsJefe; } }

        public static void Cerrar() { Actual = null; }
    }
}