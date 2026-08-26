using BXP_TaskTemplate.DTO;
using System;
using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace BXP_TaskTemplate
{
    internal static class BXP_Global
    {
        public static bool bIsHana { get; set; }
        public static BXP_DTO_Configuracion oConfiguracion { get; private set; }

        public static void CargarConfiguracion()
        {
            BXP_DTO_Configuracion oConfig = new BXP_DTO_Configuracion();

            oConfig.oDatosConexionSAP = new BXP_DTO_DatosConexionSAP
            {
                ModoConexion = GetConfig("BXP_SAP_MODO", "DIAPI"),

                ServiceLayerUrl = GetConfig("BXP_SL_URL"),

                IsHana = GetConfigBoolYN("BXP_IS_HANA", false),
                Servidor = GetConfig("BXP_DI_Server"),
                BaseDatos = GetConfig("BXP_DI_CompanyDB"),
                UsuarioSAP = GetConfig("BXP_DI_User"),
                PasswordSAP = Seguridad.BXP_Criptografia.Descifrar(GetConfig("BXP_DI_Password")),
                UsuarioDB = GetConfig("BXP_DI_DbUser"),
                PasswordDB = Seguridad.BXP_Criptografia.Descifrar(GetConfig("BXP_DI_DbPassword"))
            };

            oConfig.oDatosCorreo = new BXP_DTO_DatosCorreo
            {
                Activo = GetConfigBoolYN("BXP_SEND_MAIL", false),
                ServidorCorreo = GetConfig("BXP_SMTP_HOST"),
                PuertoSMTP = GetConfigInt("BXP_SMTP_PORT", 587),
                ActivaSSL = GetConfigBoolYN("BXP_SMTP_SSL", true),
                TiempoEspera = GetConfigInt("BXP_SMTP_TIMEOUT", 0),
                CuentaEmisor = GetConfig("BXP_MAIL_FROM"),
                UsuarioEmisor = GetConfig("BXP_SMTP_USER"),
                NombreEmisor = GetConfig("BXP_MAIL_NAME"),
                Password = Seguridad.BXP_Criptografia.Descifrar(GetConfig("BXP_SMTP_PASSWORD")),
                Receptor = GetConfig("BXP_MAIL_TO"),
                Asunto = GetConfig("BXP_MAIL_SUBJECT", "Proceso automático"),
                Mensaje = GetConfig("BXP_MAIL_BODY", "Se adjunta archivo generado automáticamente.")
            };

            oConfig.oDatosLicencia = new BXP_DTO_DatosLicencia
            {
                NumeroInstalacion = Seguridad.BXP_Criptografia.Descifrar(GetConfig("BXP_LIC_NUMERO_INSTALACION")),
                SystemId = Seguridad.BXP_Criptografia.Descifrar(GetConfig("BXP_LIC_SYSTEM_ID")),
                BaseDatos = GetConfig("BXP_DI_CompanyDB"),
                NombreApp = Assembly.GetExecutingAssembly().GetName().Name
            };

            oConfiguracion = oConfig;
            bIsHana = oConfig.oDatosConexionSAP.IsHana;
        }

        public static string GetConfig(string sKey, string sDefault = "")
        {
            try
            {
                string sValor = ConfigurationManager.AppSettings[sKey];
                return string.IsNullOrWhiteSpace(sValor) ? sDefault : sValor.Trim();
            }
            catch
            {
                return sDefault;
            }
        }

        public static bool GetConfigBoolYN(string sKey, bool bDefault = false)
        {
            string sValor = GetConfig(sKey, bDefault ? "Y" : "N").ToUpperInvariant();
            return sValor == "Y" || sValor == "1" || sValor == "TRUE" || sValor == "T";
        }

        public static int GetConfigInt(string sKey, int iDefault)
        {
            if (int.TryParse(GetConfig(sKey, iDefault.ToString()), out int iValor))
                return iValor;

            return iDefault;
        }

        public static double GetConfigDouble(string sKey, double dDefault)
        {
            if (double.TryParse(
                GetConfig(sKey, dDefault.ToString(CultureInfo.InvariantCulture)),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double dValor))
                return dValor;

            return dDefault;
        }

        public static string Nz(string sValor, string sDefault = "")
        {
            return string.IsNullOrWhiteSpace(sValor) ? sDefault : sValor.Trim();
        }

        public static string EscapeSql(string sValor)
        {
            return (sValor ?? "").Replace("'", "''");
        }

        public static void LogInfo(string sMensaje)
        {
            BXP_Logger.Info(sMensaje);
        }

        public static void LogWarn(string sMensaje)
        {
            BXP_Logger.Warn(sMensaje);
        }

        public static void LogError(string sMensaje, Exception ex)
        {
            BXP_Logger.Error(sMensaje, ex);
        }
    }
}