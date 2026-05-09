using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Contracts.Basic.MessageContracts.Response;

namespace Basic.Business
{
    public interface IBasicManager
    {
        public Task<GetIndustryTypeResponse> GetIndustryType(int companyId, int industrySectorId, int industryTypeId, bool forListing = false);
    }
}
