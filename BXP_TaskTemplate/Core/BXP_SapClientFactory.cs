using BXP_TaskTemplate.DTO;
using BXP_TaskTemplate.Infraestructura.SAP;
using System;

namespace BXP_TaskTemplate.Core
{
    internal static class BXP_SapClientFactory
    {
        public static IBXP_SapClient Crear(BXP_DTO_DatosConexionSAP config)
        {
            string modo = (config.ModoConexion ?? "DIAPI").Trim().ToUpperInvariant();

            switch (modo)
            {
                case "SL":
                case "SERVICELAYER":
                    return new BXP_SapClientServiceLayer(config);

                case "DI":
                case "DIAPI":
                default:
                    return new BXP_SapClientDIAPI(config);

                case "DB":
                case "DIRECTDB":
                    return new BXP_SapClientDirectoDb(config);
            }
        }
    }
}
