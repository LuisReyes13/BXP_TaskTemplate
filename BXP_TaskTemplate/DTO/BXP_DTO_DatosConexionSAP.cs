namespace BXP_TaskTemplate.DTO
{
    public class BXP_DTO_DatosConexionSAP
    {
        // Selector
        public string ModoConexion { get; set; } = "DIAPI";

        // Service Layer
        public string ServiceLayerUrl { get; set; }
        public bool ServiceLayerIgnoreSslErrors { get; set; } = true;
        public int ServiceLayerTimeoutSeconds { get; set; } = 3600;

        // DI API
        public bool IsHana { get; set; } = false;
        public string Servidor { get; set; } = "";
        public string BaseDatos { get; set; } = "";
        public string UsuarioSAP { get; set; } = "";
        public string PasswordSAP { get; set; } = "";
        public string UsuarioDB { get; set; } = "";
        public string PasswordDB { get; set; } = "";
    }
}
