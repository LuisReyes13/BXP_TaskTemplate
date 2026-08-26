using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BXP_TaskTemplate.Core;
using BXP_TaskTemplate.DTO;
using BXP_TaskTemplate.DTO.SAP;
using BXP_TaskTemplate.DTO.SAP.ServiceLayer;
using Newtonsoft.Json;

namespace BXP_TaskTemplate.Infraestructura.SAP
{
    internal sealed class BXP_SapClientServiceLayer : IBXP_SapClient
    {
        private readonly BXP_DTO_DatosConexionSAP oDatos;
        private readonly CookieContainer oCookies;
        private readonly Dictionary<string, string> oHeadersGlobales;
        private readonly Uri oBaseUri;

        private bool bConectado;

        public BXP_SapClientServiceLayer(
            BXP_DTO_DatosConexionSAP oDatos,
            Dictionary<string, string> oHeadersIniciales = null)
        {
            this.oDatos = oDatos ?? throw new ArgumentNullException(nameof(oDatos));

            oCookies = new CookieContainer();
            oBaseUri = new Uri(NormalizarBaseUrl(this.oDatos.ServiceLayerUrl), UriKind.Absolute);

            oHeadersGlobales = oHeadersIniciales != null
                ? new Dictionary<string, string>(oHeadersIniciales, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public async Task ConnectAsync()
        {
            ValidarConfiguracionLogin();

            string sCompanyDb = (oDatos.BaseDatos ?? string.Empty).Trim();
            string sUserName = (oDatos.UsuarioSAP ?? string.Empty).Trim();
            string sPassword = oDatos.PasswordSAP ?? string.Empty;

            var oLogin = new
            {
                CompanyDB = sCompanyDb,
                UserName = sUserName,
                Password = sPassword
            };

            string sJson = JsonConvert.SerializeObject(oLogin);

            string sBody = await SendWebRequestAsync(
                "Login",
                "POST",
                sJson,
                null,
                true);

            bConectado = true;
            BXP_Global.LogInfo("Login Service Layer exitoso.");
        }

        public async Task DisconnectAsync()
        {
            if (!bConectado)
                return;

            try
            {
                await SendWebRequestAsync(
                    "Logout",
                    "POST",
                    null,
                    null,
                    false);

                BXP_Global.LogInfo("Logout Service Layer exitoso.");
            }
            catch (Exception ex)
            {
                BXP_Global.LogWarn($"No se pudo hacer logout de Service Layer: {ex.Message}");
            }
            finally
            {
                bConectado = false;
            }
        }

        public void SetHeader(string sNombre, string sValor)
        {
            if (string.IsNullOrWhiteSpace(sNombre))
                throw new ArgumentException("Nombre de header inválido.", nameof(sNombre));

            if (sValor == null)
            {
                if (oHeadersGlobales.ContainsKey(sNombre))
                    oHeadersGlobales.Remove(sNombre);

                return;
            }

            oHeadersGlobales[sNombre] = sValor;
        }

        public async Task<List<BXP_DTO_SocioNegocio>> ObtenerSociosNegocioProveedoresAsync()
        {
            string sResource =
                "BusinessPartners" +
                "?$select=CardCode,CardName,FederalTaxID,Phone1,EmailAddress,Currency,Frozen,Valid" +
                "&$filter=CardType eq 'cSupplier'";

            List<SL_BusinessPartner> oItems = await GetCollectionAsync<SL_BusinessPartner>(sResource);

            List<BXP_DTO_SocioNegocio> oLista = new List<BXP_DTO_SocioNegocio>();

            foreach (SL_BusinessPartner oItem in oItems)
            {
                oLista.Add(new BXP_DTO_SocioNegocio
                {
                    CardCode = oItem.CardCode ?? string.Empty,
                    CardName = oItem.CardName ?? string.Empty,
                    LicTradNum = oItem.FederalTaxID ?? string.Empty,
                    Phone1 = oItem.Phone1 ?? string.Empty,
                    EMail = oItem.EmailAddress ?? string.Empty,
                    Currency = oItem.Currency ?? string.Empty,
                    Balance = 0,
                    FrozenFor = oItem.Frozen == "tYES" ? "Y" : "N",
                    ValidFor = oItem.Valid == "tYES" ? "Y" : "N"
                });
            }

            return oLista;
        }

        public async Task<List<BXP_DTO_FacturasAbiertas>> ObtenerFacturasAbiertasAsync()
        {
            string sResource =
                "Invoices" +
                "?$select=DocEntry,DocNum,CardCode,CardName,DocDate,DocDueDate,DocCurrency,DocTotal,PaidToDate,DocumentStatus" +
                "&$filter=DocumentStatus eq 'bost_Open'";

            List<SL_Invoice> oItems = await GetCollectionAsync<SL_Invoice>(sResource);

            List<BXP_DTO_FacturasAbiertas> oLista = new List<BXP_DTO_FacturasAbiertas>();

            foreach (SL_Invoice oItem in oItems)
            {
                oLista.Add(new BXP_DTO_FacturasAbiertas
                {
                    DocEntry = oItem.DocEntry,
                    DocNum = oItem.DocNum,
                    CardCode = oItem.CardCode ?? string.Empty,
                    CardName = oItem.CardName ?? string.Empty,
                    DocDate = oItem.DocDate.ToString("yyyyMMdd"),
                    DocDueDate = oItem.DocDueDate.ToString("yyyyMMdd"),
                    DocCur = oItem.DocCurrency ?? string.Empty,
                    DocTotal = oItem.DocTotal,
                    PaidToDate = oItem.PaidToDate,
                    SaldoPendiente = oItem.DocTotal - oItem.PaidToDate
                });
            }

            return oLista;
        }

        private async Task<List<T>> GetCollectionAsync<T>(
            string sResource,
            Dictionary<string, string> oHeadersRequest = null)
        {
            var oResultado = new List<T>();
            string sNextUrl = sResource;

            while (!string.IsNullOrWhiteSpace(sNextUrl))
            {
                string sBody = await GetAsync(sNextUrl, oHeadersRequest);

                SL_CollectionResponse<T> oPage =
                    JsonConvert.DeserializeObject<SL_CollectionResponse<T>>(sBody);

                if (oPage?.value != null && oPage.value.Count > 0)
                    oResultado.AddRange(oPage.value);

                sNextUrl = ObtenerNextLink(oPage);
            }

            return oResultado;
        }

        private async Task<string> GetAsync(
            string sResource,
            Dictionary<string, string> oHeadersRequest = null)
        {
            return await SendWebRequestAsync(
                sResource,
                "GET",
                null,
                oHeadersRequest,
                false);
        }

        private async Task<string> SendWebRequestAsync(
            string sResource,
            string sMethod,
            string sBody,
            Dictionary<string, string> oHeadersRequest,
            bool bEsLogin)
        {
            string sUrl = ConstruirUrl(sResource);

            if (oDatos.ServiceLayerIgnoreSslErrors)
            {
                ServicePointManager.ServerCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) => true;
            }

            var oRequest = (HttpWebRequest)WebRequest.Create(sUrl);
            oRequest.Method = sMethod;
            oRequest.Accept = "application/json";
            oRequest.ContentType = "application/json";
            oRequest.CookieContainer = oCookies;
            oRequest.Timeout = ObtenerTimeoutMs();
            oRequest.ReadWriteTimeout = ObtenerTimeoutMs();
            oRequest.ProtocolVersion = HttpVersion.Version11;
            oRequest.KeepAlive = true;
            oRequest.PreAuthenticate = false;

            AplicarHeaders(oRequest, oHeadersGlobales);
            AplicarHeaders(oRequest, oHeadersRequest);

            if (!string.IsNullOrWhiteSpace(sBody))
            {
                byte[] oBytes = Encoding.UTF8.GetBytes(sBody);

                using (var oStream = await oRequest.GetRequestStreamAsync())
                {
                    await oStream.WriteAsync(oBytes, 0, oBytes.Length);
                }
            }

            try
            {
                using (var oResponse = (HttpWebResponse)await oRequest.GetResponseAsync())
                using (var oReader = new StreamReader(oResponse.GetResponseStream()))
                {
                    string sResponseBody = await oReader.ReadToEndAsync();

                    if (bEsLogin)
                    {
                        GuardarCookiesDesdeRespuesta(oResponse);

                        if (!TieneSesionActiva())
                            throw new Exception("Login Service Layer exitoso pero no se encontraron cookies de sesión.");
                    }

                    return sResponseBody;
                }
            }
            catch (WebException ex)
            {
                string sErrorBody = string.Empty;
                HttpStatusCode oStatus = HttpStatusCode.InternalServerError;

                if (ex.Response is HttpWebResponse oErrorResponse)
                {
                    oStatus = oErrorResponse.StatusCode;

                    using (var oReader = new StreamReader(oErrorResponse.GetResponseStream()))
                    {
                        sErrorBody = await oReader.ReadToEndAsync();
                    }
                }

                LanzarErrorServiceLayer($"{sMethod} {sResource}", oStatus, sErrorBody);
                throw;
            }
        }

        private void GuardarCookiesDesdeRespuesta(HttpWebResponse oResponse)
        {
            if (oResponse == null)
                return;

            string[] oSetCookies = oResponse.Headers.GetValues("Set-Cookie");

            if (oSetCookies == null || oSetCookies.Length == 0)
                return;

            foreach (string sSetCookie in oSetCookies)
            {
                if (string.IsNullOrWhiteSpace(sSetCookie))
                    continue;

                string[] oPartes = sSetCookie.Split(';');
                if (oPartes.Length == 0)
                    continue;

                string[] oNombreValor = oPartes[0].Split(new[] { '=' }, 2);
                if (oNombreValor.Length != 2)
                    continue;

                string sNombre = oNombreValor[0]?.Trim();
                string sValor = oNombreValor[1]?.Trim();

                if (string.IsNullOrWhiteSpace(sNombre))
                    continue;

                var oCookie = new Cookie(sNombre, sValor, "/", oBaseUri.Host);

                try
                {
                    oCookies.Add(oBaseUri, oCookie);
                }
                catch
                {
                }
            }
        }

        private void AplicarHeaders(HttpWebRequest oRequest, Dictionary<string, string> oHeaders)
        {
            if (oHeaders == null || oHeaders.Count == 0)
                return;

            foreach (var kvp in oHeaders)
            {
                if (string.IsNullOrWhiteSpace(kvp.Key))
                    continue;

                switch (kvp.Key.Trim().ToLowerInvariant())
                {
                    case "accept":
                        oRequest.Accept = kvp.Value;
                        break;
                    case "content-type":
                        oRequest.ContentType = kvp.Value;
                        break;
                    case "user-agent":
                        oRequest.UserAgent = kvp.Value;
                        break;
                    default:
                        oRequest.Headers[kvp.Key] = kvp.Value;
                        break;
                }
            }
        }

        private bool TieneSesionActiva()
        {
            try
            {
                CookieCollection oCollection = oCookies.GetCookies(oBaseUri);

                foreach (Cookie oCookie in oCollection)
                {
                    if (string.Equals(oCookie.Name, "B1SESSION", StringComparison.OrdinalIgnoreCase) &&
                        !string.IsNullOrWhiteSpace(oCookie.Value))
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }

            return false;
        }

        private int ObtenerTimeoutMs()
        {
            int iSegundos = oDatos.ServiceLayerTimeoutSeconds > 0
                ? oDatos.ServiceLayerTimeoutSeconds
                : 100;

            return (int)TimeSpan.FromSeconds(iSegundos).TotalMilliseconds;
        }

        private string ConstruirUrl(string sResource)
        {
            if (string.IsNullOrWhiteSpace(sResource))
                return oBaseUri.ToString();

            if (Uri.TryCreate(sResource, UriKind.Absolute, out Uri oAbsoluta))
                return oAbsoluta.ToString();

            return new Uri(oBaseUri, sResource).ToString();
        }

        private static string ObtenerNextLink<T>(SL_CollectionResponse<T> oPage)
        {
            if (oPage == null)
                return null;

            if (!string.IsNullOrWhiteSpace(oPage.odata_nextLink))
                return oPage.odata_nextLink;

            if (!string.IsNullOrWhiteSpace(oPage.nextLink))
                return oPage.nextLink;

            return null;
        }

        private void ValidarConfiguracionLogin()
        {
            if (string.IsNullOrWhiteSpace(oDatos.ServiceLayerUrl))
                throw new Exception("Config faltante: ServiceLayerUrl");

            if (string.IsNullOrWhiteSpace(oDatos.BaseDatos))
                throw new Exception("Config faltante: BaseDatos");

            if (string.IsNullOrWhiteSpace(oDatos.UsuarioSAP))
                throw new Exception("Config faltante: UsuarioSAP");

            if (string.IsNullOrWhiteSpace(oDatos.PasswordSAP))
                throw new Exception("Config faltante: PasswordSAP");
        }

        private void LanzarErrorServiceLayer(
            string sOperacion,
            HttpStatusCode oStatusCode,
            string sBody,
            string sDetalleExtra = null)
        {
            string sMensaje = ObtenerMensajeErrorServiceLayer(
                sOperacion,
                oStatusCode,
                sBody,
                sDetalleExtra);

            throw new Exception(sMensaje);
        }

        private string ObtenerMensajeErrorServiceLayer(
            string sOperacion,
            HttpStatusCode oStatusCode,
            string sBody,
            string sDetalleExtra = null)
        {
            try
            {
                BXP_DTO_Error oError = JsonConvert.DeserializeObject<BXP_DTO_Error>(sBody);

                if (oError?.error != null)
                {
                    string sCode = oError.error.code ?? string.Empty;
                    string sValue = oError.error.message ?? "Error no especificado por Service Layer.";

                    string sMensaje =
                        $"Error en Service Layer [{sOperacion}]. " +
                        $"HTTP {(int)oStatusCode}. " +
                        $"Código SAP: {sCode}. " +
                        $"Mensaje: {sValue}";

                    if (!string.IsNullOrWhiteSpace(sDetalleExtra))
                        sMensaje += $". {sDetalleExtra}";

                    return sMensaje;
                }
            }
            catch
            {
            }

            string sFallback =
                $"Error en Service Layer [{sOperacion}]. " +
                $"HTTP {(int)oStatusCode}.";

            if (!string.IsNullOrWhiteSpace(sDetalleExtra))
                sFallback += $" {sDetalleExtra}";

            return sFallback;
        }

        private static string NormalizarBaseUrl(string sUrl)
        {
            if (string.IsNullOrWhiteSpace(sUrl))
                throw new Exception("ServiceLayerUrl vacío.");

            string sNormalizada = sUrl.Trim().TrimEnd('/');

            if (!sNormalizada.EndsWith("/b1s/v1", StringComparison.OrdinalIgnoreCase) &&
                !sNormalizada.EndsWith("/b1s/v2", StringComparison.OrdinalIgnoreCase))
            {
                sNormalizada += "/b1s/v1";
            }

            return sNormalizada + "/";
        }

        public void Dispose()
        {
        }
    }
}