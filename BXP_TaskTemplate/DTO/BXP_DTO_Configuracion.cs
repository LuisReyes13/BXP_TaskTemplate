
namespace BXP_TaskTemplate.DTO
{
    public class BXP_DTO_Configuracion
    {
        public BXP_DTO_DatosConexionSAP oDatosConexionSAP { get; set; } = new BXP_DTO_DatosConexionSAP();
        public BXP_DTO_DatosCorreo oDatosCorreo { get; set; } = new BXP_DTO_DatosCorreo();
        public BXP_DTO_DatosLicencia oDatosLicencia { get; set; } = new BXP_DTO_DatosLicencia();
    }

}
