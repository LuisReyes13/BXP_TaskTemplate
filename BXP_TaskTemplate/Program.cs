using System;
using System.Globalization;
using System.Net;
using System.Threading.Tasks;
using BXP_TaskTemplate.Core;
using BXP_TaskTemplate.Seguridad;

namespace BXP_TaskTemplate
{
    internal static class Program
    {
        static async Task<int> Main(string[] args)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.Expect100Continue = false;
            ServicePointManager.UseNagleAlgorithm = false;

            IBXP_SapClient oSapClient = null;

            try
            {
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

                BXP_Global.CargarConfiguracion();

                BXP_Global.LogInfo("========================================");
                BXP_Global.LogInfo("Iniciando proceso programado.");

                string sErrorLicencia = "";
                if (!BXP_Licencia.Validar(BXP_Global.oConfiguracion.oDatosLicencia, ref sErrorLicencia))
                    throw new Exception(sErrorLicencia);

                BXP_Global.LogInfo("Licencia válida.");

                oSapClient = BXP_SapClientFactory.Crear(BXP_Global.oConfiguracion.oDatosConexionSAP);
                await oSapClient.ConnectAsync();

                BXP_Global.LogInfo("Conexión SAP OK.");

                BXP_TaskProcessor oProcessor = new BXP_TaskProcessor(oSapClient);
                await oProcessor.EjecutarAsync();

                BXP_Global.LogInfo("Proceso finalizado correctamente.");
                return 0;
            }
            catch (Exception ex)
            {
                BXP_Global.LogError("Error fatal de ejecución.", ex);
                return 1;
            }
            finally
            {
                try
                {
                    await oSapClient?.DisconnectAsync();
                    oSapClient?.Dispose();
                }
                catch (Exception ex)
                {
                    BXP_Global.LogWarn($"Error al liberar conexión SAP: {ex.Message}");
                }

                BXP_Global.LogInfo("Fin de ejecución.");
                BXP_Global.LogInfo("========================================");
            }
        }
    }
}
