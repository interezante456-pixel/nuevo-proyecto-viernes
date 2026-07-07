namespace Final_proyecto.ViewModels
{
    public class UsuarioVM
    {
        public string NomCompleto { get; set; }
        public string NomUsuario { get; set; }
        public string CorreoUsuario { get; set; }
        public string Contraseña { get; set; }
        public string RepiteContraseña { get; set; }
        public bool Estado { get; set; }
        public int Rol_ID { get; set; }
    }
}
