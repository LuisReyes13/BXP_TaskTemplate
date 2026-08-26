using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BXP_TaskTemplate.DTO.SAP
{
    public class BXP_DTO_FacturasAbiertas
    {
        public int DocEntry { get; set; } = 0;
        public int DocNum { get; set; } = 0;
        public string CardCode { get; set; } = "";
        public string CardName { get; set; } = "";
        public string DocDate { get; set; } = "";
        public string DocDueDate { get; set; } = "";
        public string DocCur { get; set; } = "";
        public double DocTotal { get; set; } = 0;
        public double PaidToDate { get; set; } = 0;
        public double SaldoPendiente { get; set; } = 0;
    }
}
