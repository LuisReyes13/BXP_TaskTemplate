
namespace BXP_TaskTemplate.DTO
{
    public class BXP_DTO_DatosCorreo
    {
        public bool Activo { get; set; } = false;
        public bool ActivaSSL { get; set; } = true;

        public int PuertoSMTP { get; set; } = 587;
        public int TiempoEspera { get; set; } = 0;

        public string ServidorCorreo { get; set; } = "";
        public string CuentaEmisor { get; set; } = "";
        public string UsuarioEmisor { get; set; } = "";
        public string NombreEmisor { get; set; } = "";
        public string Password { get; set; } = "";
        public string Receptor { get; set; } = "";
        public string Asunto { get; set; } = "Proceso automático";
        public string Mensaje { get; set; } = "Se adjunta archivo generado automáticamente.";
    }
}
