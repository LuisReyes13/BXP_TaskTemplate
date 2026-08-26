using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BXP_TaskTemplate.DTO.SAP
{
    public class BXP_DTO_SocioNegocio
    {
        public string CardCode { get; set; } = "";
        public string CardName { get; set; } = "";
        public string LicTradNum { get; set; } = "";
        public string Phone1 { get; set; } = "";
        public string EMail { get; set; } = "";
        public string Currency { get; set; } = "";
        public double Balance { get; set; } = 0;
        public string FrozenFor { get; set; } = "";
        public string ValidFor { get; set; } = "";
    }
}
