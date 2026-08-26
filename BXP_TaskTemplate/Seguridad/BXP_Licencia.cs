using BXP_TaskTemplate.DTO;
using System;
using System.Reflection;

namespace BXP_TaskTemplate.Seguridad
{
    internal static class BXP_Licencia
    {
        public static bool Validar(BXP_DTO_DatosLicencia oDatosLicencia, ref string sError)
        {
            try
            {

                if (oDatosLicencia == null)
                {
                    sError = "No se encontró la configuración de licencia.";
                    return false;
                }

                ValidarConfiguracion(oDatosLicencia);

                string sRespuesta = string.Empty;
                var oLicenciamiento = new BXP_LicStatus.LIC_STATUS();

                string sNumeroInstalacion = oDatosLicencia.NumeroInstalacion.Trim();
                string sSystemId = oDatosLicencia.SystemId.Trim();
                string sBaseDatos = oDatosLicencia.BaseDatos.Trim();
                string sNombreAddon = string.IsNullOrWhiteSpace(oDatosLicencia.NombreApp)
                    ? Assembly.GetExecutingAssembly().GetName().Name
                    : oDatosLicencia.NombreApp.Trim();

                sRespuesta = oLicenciamiento.ValidaStatus(
                    sNumeroInstalacion,
                    sSystemId,
                    sBaseDatos,
                    sNombreAddon
                );

                if (sRespuesta == "A")
                    return true;

                sError = $"Licencia inválida: {sRespuesta}, contactar a Soporte Técnico de BEXAP";
                return false;
            }
            catch (Exception ex)
            {
                sError = ex.Message;
                return false;
            }
        }

        private static void ValidarConfiguracion(BXP_DTO_DatosLicencia oDatosLicencia)
        {
            if (string.IsNullOrWhiteSpace(oDatosLicencia.NumeroInstalacion))
                throw new Exception("Config faltante: BXP_LIC_NUMERO_INSTALACION");

            if (string.IsNullOrWhiteSpace(oDatosLicencia.SystemId))
                throw new Exception("Config faltante: BXP_LIC_SYSTEM_ID");

            if (string.IsNullOrWhiteSpace(oDatosLicencia.BaseDatos))
                throw new Exception("Config faltante: BXP_LIC_BASE_DATOS");
        }
    }
}
