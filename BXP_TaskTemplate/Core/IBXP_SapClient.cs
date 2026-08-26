using BXP_TaskTemplate.DTO.SAP;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BXP_TaskTemplate.Core
{
    public interface IBXP_SapClient : IDisposable
    {
        Task ConnectAsync();
        Task DisconnectAsync();

        Task<List<BXP_DTO_SocioNegocio>> ObtenerSociosNegocioProveedoresAsync();
        Task<List<BXP_DTO_FacturasAbiertas>> ObtenerFacturasAbiertasAsync();
    }
}
