using System;

namespace BXP_TaskTemplate.DTO.SAP.ServiceLayer
{
    public class SL_Invoice
    {
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime DocDueDate { get; set; }
        public string DocCurrency { get; set; }
        public double DocTotal { get; set; }
        public double PaidToDate { get; set; }
    }
}
