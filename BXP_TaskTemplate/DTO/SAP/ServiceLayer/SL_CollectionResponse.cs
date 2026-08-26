using System.Collections.Generic;
using Newtonsoft.Json;

namespace BXP_TaskTemplate.DTO.SAP.ServiceLayer
{
    internal sealed class SL_CollectionResponse<T>
    {
        [JsonProperty("value")]
        public List<T> value { get; set; }

        [JsonProperty("odata.nextLink")]
        public string nextLink { get; set; }

        [JsonProperty("@odata.nextLink")]
        public string odata_nextLink { get; set; }
    }
}