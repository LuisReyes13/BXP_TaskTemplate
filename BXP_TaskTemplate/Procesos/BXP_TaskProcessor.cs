using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BXP_TaskTemplate.Core;
using BXP_TaskTemplate.DTO.SAP;

namespace BXP_TaskTemplate
{
    internal sealed class BXP_TaskProcessor
    {
        private readonly IBXP_SapClient oSapClient;

        public BXP_TaskProcessor(IBXP_SapClient oSapClient)
        {
            this.oSapClient = oSapClient ?? throw new ArgumentNullException(nameof(oSapClient));
        }

        public async Task EjecutarAsync()
        {
            BXP_Global.LogInfo("Iniciando EjecutarAsync.");

            List<BXP_DTO_SocioNegocio> oProveedores = await oSapClient.ObtenerSociosNegocioProveedoresAsync();
            List<BXP_DTO_FacturasAbiertas> oFacturas = await oSapClient.ObtenerFacturasAbiertasAsync();

            if (oProveedores.Count == 0 && oFacturas.Count == 0)
            {
                BXP_Global.LogInfo("No se encontraron datos para exportar.");
                return;
            }

            BXP_Global.LogInfo($"Proveedores encontrados: {oProveedores.Count}");
            BXP_Global.LogInfo($"Facturas abiertas encontradas: {oFacturas.Count}");

            string sRutaArchivo = GenerarArchivoExportacion(oProveedores, oFacturas);

            BXP_Global.LogInfo($"Archivo Excel generado correctamente: {sRutaArchivo}");

            if (BXP_Global.oConfiguracion.oDatosCorreo != null &&
                BXP_Global.oConfiguracion.oDatosCorreo.Activo)
            {
                string sAsunto = $"Exportación SAP - {DateTime.Now:yyyy-MM-dd}";
                string sMensaje =
                    $"Se adjunta archivo Excel generado automáticamente.{Environment.NewLine}" +
                    $"Proveedores: {oProveedores.Count}{Environment.NewLine}" +
                    $"Facturas abiertas: {oFacturas.Count}";

                BXP_Correo.Enviar(sAsunto, sMensaje, sRutaArchivo);
            }

            BXP_Global.LogInfo("Finalizado EjecutarAsync correctamente.");
        }

        private string GenerarArchivoExportacion(
            List<BXP_DTO_SocioNegocio> oProveedores,
            List<BXP_DTO_FacturasAbiertas> oFacturas)
        {
            string sTipoArchivo = BXP_Global.GetConfig("BXP_TIPO_ARCHIVO", "EXCEL").ToUpperInvariant();

            switch (sTipoArchivo)
            {
                case "TXT":
                    return GenerarArchivoTexto(oProveedores, oFacturas);

                case "CSV":
                    return GenerarArchivoCsv(oProveedores, oFacturas);

                case "EXCEL":
                default:
                    return GenerarArchivoExcel(oProveedores, oFacturas);
            }
        }

        private string GenerarArchivoExcel(
            List<BXP_DTO_SocioNegocio> oProveedores,
            List<BXP_DTO_FacturasAbiertas> oFacturas)
        {
            string sRutaSalida = BXP_Global.GetConfig("BXP_PATH_SALIDA", System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output"));
            string sPrefijoArchivo = BXP_Global.GetConfig("BXP_NOMBRE_ARCHIVO", "Exportacion_SAP");

            List<string> oColumnasSocios = new List<string>
            {
                "Codigo SN",
                "Nombre SN",
                "RFC",
                "Telefono",
                "Correo",
                "Moneda",
                "Balance",
                "Bloqueado",
                "Activo"
            };

            List<List<object>> oFilasSocios = new List<List<object>>();

            foreach (BXP_DTO_SocioNegocio oProveedor in oProveedores)
            {
                oFilasSocios.Add(new List<object>
                {
                    oProveedor.CardCode,
                    oProveedor.CardName,
                    oProveedor.LicTradNum,
                    oProveedor.Phone1,
                    oProveedor.EMail,
                    oProveedor.Currency,
                    oProveedor.Balance,
                    oProveedor.FrozenFor == "Y" ? "SI" : "NO",
                    oProveedor.ValidFor == "Y" ? "SI" : "NO"
                });
            }

            List<string> oColumnasFacturas = new List<string>
            {
                "DocEntry",
                "DocNum",
                "Codigo SN",
                "Nombre SN",
                "Fecha Documento",
                "Fecha Vencimiento",
                "Moneda",
                "Total Documento",
                "Pagado",
                "Saldo Pendiente"
            };

            List<List<object>> oFilasFacturas = new List<List<object>>();

            foreach (BXP_DTO_FacturasAbiertas oFactura in oFacturas)
            {
                oFilasFacturas.Add(new List<object>
                {
                    oFactura.DocEntry,
                    oFactura.DocNum,
                    oFactura.CardCode,
                    oFactura.CardName,
                    oFactura.DocDate,
                    oFactura.DocDueDate,
                    oFactura.DocCur,
                    oFactura.DocTotal,
                    oFactura.PaidToDate,
                    oFactura.SaldoPendiente
                });
            }

            using (var oExcel = new BXP_TaskTemplate.Infraestructura.Archivos.BXP_Excel())
            {
                if (oFilasSocios.Count > 0)
                    oExcel.CrearHoja("SociosNegocio", oColumnasSocios, oFilasSocios);

                if (oFilasFacturas.Count > 0)
                    oExcel.CrearHoja("FacturasAbiertas", oColumnasFacturas, oFilasFacturas);

                return oExcel.GuardarConNombreAutomatico(sRutaSalida, sPrefijoArchivo);
            }
        }

        private string GenerarArchivoTexto(
            List<BXP_DTO_SocioNegocio> oProveedores,
            List<BXP_DTO_FacturasAbiertas> oFacturas)
        {
            throw new NotImplementedException("Generación TXT aún no implementada.");
        }

        private string GenerarArchivoCsv(
            List<BXP_DTO_SocioNegocio> oProveedores,
            List<BXP_DTO_FacturasAbiertas> oFacturas)
        {
            throw new NotImplementedException("Generación CSV aún no implementada.");
        }
    }
}