using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BXP_TaskTemplate.Core;
using BXP_TaskTemplate.DTO.SAP;
using BXP_TaskTemplate.DTO;

namespace BXP_TaskTemplate.Infraestructura.SAP
{
    internal sealed class BXP_SapClientDIAPI : IBXP_SapClient
    {
        private readonly BXP_DTO_DatosConexionSAP oDatos;
        private Company oCompany;

        public BXP_SapClientDIAPI(BXP_DTO_DatosConexionSAP oDatos)
        {
            this.oDatos = oDatos ?? throw new ArgumentNullException(nameof(oDatos));
        }

        public Task ConnectAsync()
        {
            oCompany = BXP_ConexionSAP.Conectar(oDatos);
            return Task.CompletedTask;
        }

        public Task DisconnectAsync()
        {
            BXP_ConexionSAP.Desconectar(oCompany);
            return Task.CompletedTask;
        }

        public Task<List<BXP_DTO_SocioNegocio>> ObtenerSociosNegocioProveedoresAsync()
        {
            string sSql = BXP_Consultas.ObtenerSociosNegocioProveedores(BXP_Global.bIsHana);
            List<BXP_DTO_SocioNegocio> oResultado = EjecutarSociosNegocio(sSql);
            return Task.FromResult(oResultado);
        }

        public Task<List<BXP_DTO_FacturasAbiertas>> ObtenerFacturasAbiertasAsync()
        {
            string sSql = BXP_Consultas.ObtenerFacturasAbiertas(BXP_Global.bIsHana);
            List<BXP_DTO_FacturasAbiertas> oResultado = EjecutarFacturasAbiertas(sSql);
            return Task.FromResult(oResultado);
        }

        private List<BXP_DTO_SocioNegocio> EjecutarSociosNegocio(string sSql)
        {
            List<BXP_DTO_SocioNegocio> oLista = new List<BXP_DTO_SocioNegocio>();
            Recordset oRs = null;

            try
            {
                oRs = (Recordset)oCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                oRs.DoQuery(sSql);

                while (!oRs.EoF)
                {
                    oLista.Add(new BXP_DTO_SocioNegocio
                    {
                        CardCode = BXP_Global.Nz(oRs.Fields.Item("CardCode").Value?.ToString()),
                        CardName = BXP_Global.Nz(oRs.Fields.Item("CardName").Value?.ToString()),
                        LicTradNum = BXP_Global.Nz(oRs.Fields.Item("LicTradNum").Value?.ToString()),
                        Phone1 = BXP_Global.Nz(oRs.Fields.Item("Phone1").Value?.ToString()),
                        EMail = BXP_Global.Nz(oRs.Fields.Item("EMail").Value?.ToString()),
                        Currency = BXP_Global.Nz(oRs.Fields.Item("Currency").Value?.ToString()),
                        Balance = ConvertirADouble(oRs.Fields.Item("Balance").Value),
                        FrozenFor = BXP_Global.Nz(oRs.Fields.Item("FrozenFor").Value?.ToString()),
                        ValidFor = BXP_Global.Nz(oRs.Fields.Item("ValidFor").Value?.ToString())
                    });

                    oRs.MoveNext();
                }
            }
            finally
            {
                if (oRs != null)
                    Marshal.ReleaseComObject(oRs);
            }

            return oLista;
        }

        private List<BXP_DTO_FacturasAbiertas> EjecutarFacturasAbiertas(string sSql)
        {
            List<BXP_DTO_FacturasAbiertas> oLista = new List<BXP_DTO_FacturasAbiertas>();
            Recordset oRs = null;

            try
            {
                oRs = (Recordset)oCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                oRs.DoQuery(sSql);

                while (!oRs.EoF)
                {
                    oLista.Add(new BXP_DTO_FacturasAbiertas
                    {
                        DocEntry = ConvertirAEntero(oRs.Fields.Item("DocEntry").Value),
                        DocNum = ConvertirAEntero(oRs.Fields.Item("DocNum").Value),
                        CardCode = BXP_Global.Nz(oRs.Fields.Item("CardCode").Value?.ToString()),
                        CardName = BXP_Global.Nz(oRs.Fields.Item("CardName").Value?.ToString()),
                        DocDate = BXP_Global.Nz(oRs.Fields.Item("DocDate").Value?.ToString()),
                        DocDueDate = BXP_Global.Nz(oRs.Fields.Item("DocDueDate").Value?.ToString()),
                        DocCur = BXP_Global.Nz(oRs.Fields.Item("DocCur").Value?.ToString()),
                        DocTotal = ConvertirADouble(oRs.Fields.Item("DocTotal").Value),
                        PaidToDate = ConvertirADouble(oRs.Fields.Item("PaidToDate").Value),
                        SaldoPendiente = ConvertirADouble(oRs.Fields.Item("SaldoPendiente").Value)
                    });

                    oRs.MoveNext();
                }
            }
            finally
            {
                if (oRs != null)
                    Marshal.ReleaseComObject(oRs);
            }

            return oLista;
        }

        private int ConvertirAEntero(object oValor)
        {
            if (oValor == null)
                return 0;

            try
            {
                return Convert.ToInt32(oValor);
            }
            catch
            {
                return 0;
            }
        }

        private double ConvertirADouble(object oValor)
        {
            if (oValor == null)
                return 0;

            try
            {
                return Convert.ToDouble(oValor);
            }
            catch
            {
                return 0;
            }
        }

        public void Dispose()
        {
            try
            {
                BXP_ConexionSAP.Desconectar(oCompany);
            }
            catch
            {
            }
        }
    }
}