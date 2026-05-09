using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Contracts.Basic.Models;
using Shared.Contracts.MessageContracts.CommonContracts;

namespace Shared.Contracts.Basic.MessageContracts.Response
{
    public class GetIndustryTypeResponse: BaseResponse
    {
        public List<IndustryType> IndustryTypes { get; set; }
    }
}
