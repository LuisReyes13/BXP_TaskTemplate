using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;

namespace BXP_TaskTemplate.Infraestructura.Archivos
{
    internal sealed class BXP_Excel : IDisposable
    {
        private readonly XLWorkbook oLibro;
        private bool bDispose;

        public BXP_Excel()
        {
            oLibro = new XLWorkbook();
        }

        public void CrearHoja(string sNombreHoja, List<string> oColumnas, List<List<object>> oFilas, bool bAutoAjustarColumnas = true)
        {
            if (string.IsNullOrWhiteSpace(sNombreHoja))
                throw new Exception("El nombre de la hoja es obligatorio.");

            if (oColumnas == null || oColumnas.Count == 0)
                throw new Exception("La lista de columnas no puede venir vacía.");

            if (oFilas == null)
                oFilas = new List<List<object>>();

            string sNombreHojaFinal = ObtenerNombreHojaValido(sNombreHoja);

            var oHoja = oLibro.Worksheets.Add(sNombreHojaFinal);

            EscribirEncabezados(oHoja, oColumnas);
            EscribirFilas(oHoja, oFilas);

            AplicarFormatoEncabezado(oHoja, oColumnas.Count);

            if (bAutoAjustarColumnas)
                oHoja.Columns().AdjustToContents();
        }

        public void CrearHojaDesdeDiccionarios(string sNombreHoja, List<Dictionary<string, object>> oRegistros, bool bAutoAjustarColumnas = true)
        {
            if (oRegistros == null || oRegistros.Count == 0)
                throw new Exception("No hay registros para crear la hoja.");

            List<string> oColumnas = new List<string>(oRegistros[0].Keys);
            List<List<object>> oFilas = new List<List<object>>();

            foreach (Dictionary<string, object> oRegistro in oRegistros)
            {
                List<object> oFila = new List<object>();

                foreach (string sColumna in oColumnas)
                {
                    object oValor = oRegistro.ContainsKey(sColumna) ? oRegistro[sColumna] : null;
                    oFila.Add(oValor);
                }

                oFilas.Add(oFila);
            }

            CrearHoja(sNombreHoja, oColumnas, oFilas, bAutoAjustarColumnas);
        }

        public string Guardar(string sRutaDirectorio, string sNombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(sRutaDirectorio))
                throw new Exception("La ruta del directorio es obligatoria.");

            if (string.IsNullOrWhiteSpace(sNombreArchivo))
                throw new Exception("El nombre del archivo es obligatorio.");

            if (!Directory.Exists(sRutaDirectorio))
                Directory.CreateDirectory(sRutaDirectorio);

            string sNombreFinal = sNombreArchivo.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                ? sNombreArchivo
                : sNombreArchivo + ".xlsx";

            string sRutaCompleta = Path.Combine(sRutaDirectorio, sNombreFinal);

            oLibro.SaveAs(sRutaCompleta);

            return sRutaCompleta;
        }

        public string GuardarConNombreAutomatico(string sRutaDirectorio, string sPrefijoArchivo)
        {
            if (string.IsNullOrWhiteSpace(sPrefijoArchivo))
                sPrefijoArchivo = "Archivo";

            string sNombreArchivo = $"{sPrefijoArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return Guardar(sRutaDirectorio, sNombreArchivo);
        }

        private void EscribirEncabezados(IXLWorksheet oHoja, List<string> oColumnas)
        {
            for (int iColumna = 0; iColumna < oColumnas.Count; iColumna++)
            {
                oHoja.Cell(1, iColumna + 1).Value = oColumnas[iColumna];
            }
        }

        private void EscribirFilas(IXLWorksheet oHoja, List<List<object>> oFilas)
        {
            for (int iFila = 0; iFila < oFilas.Count; iFila++)
            {
                List<object> oFilaActual = oFilas[iFila];

                for (int iColumna = 0; iColumna < oFilaActual.Count; iColumna++)
                {
                    object oValor = oFilaActual[iColumna];
                    oHoja.Cell(iFila + 2, iColumna + 1).Value = oValor == null ? "" : oValor.ToString();
                }
            }
        }

        private void AplicarFormatoEncabezado(IXLWorksheet oHoja, int iTotalColumnas)
        {
            var oRango = oHoja.Range(1, 1, 1, iTotalColumnas);

            oRango.Style.Font.Bold = true;
            oRango.Style.Fill.BackgroundColor = XLColor.LightGray;
            oRango.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private string ObtenerNombreHojaValido(string sNombreHoja)
        {
            string sNombre = sNombreHoja.Trim();

            foreach (char cCaracter in Path.GetInvalidFileNameChars())
            {
                sNombre = sNombre.Replace(cCaracter.ToString(), "");
            }

            sNombre = sNombre.Replace("[", "")
                             .Replace("]", "")
                             .Replace("*", "")
                             .Replace("?", "")
                             .Replace("/", "")
                             .Replace("\\", "")
                             .Replace(":", "");

            if (string.IsNullOrWhiteSpace(sNombre))
                sNombre = "Hoja1";

            if (sNombre.Length > 31)
                sNombre = sNombre.Substring(0, 31);

            return sNombre;
        }

        public void Dispose()
        {
            if (!bDispose)
            {
                oLibro.Dispose();
                bDispose = true;
            }
        }
    }
}