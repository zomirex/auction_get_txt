using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auction_get_txt.DTO.llm
{
    public class CaseInfo
    {
        public string Court { get; set; }
        public string Branch { get; set; }
        public string CaseNumber { get; set; }
        public string ExecutionNumber { get; set; }
    }
}
