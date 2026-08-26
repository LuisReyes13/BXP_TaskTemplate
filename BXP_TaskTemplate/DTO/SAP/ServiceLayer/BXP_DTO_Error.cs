using System.Collections.Generic;

namespace BXP_TaskTemplate.DTO.SAP.ServiceLayer
{
    public class BXP_DTO_Error
    {
        public BXP_DTO_ErrorCuerpo error { get; set; }
    }

    public class BXP_DTO_ErrorCuerpo
    {
        public string code { get; set; }
        public string message { get; set; }
        public List<BXP_DTO_ErrorDetalle> details { get; set; }
    }

    public class BXP_DTO_ErrorDetalle
    {
        public string code { get; set; }
        public string message { get; set; }
    }
}
