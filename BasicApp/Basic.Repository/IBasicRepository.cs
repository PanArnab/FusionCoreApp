using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Contracts.Basic.Models;
using Shared.Contracts.MessageContracts.CommonContracts;

namespace Basic.Repository
{
    public interface IBasicRepository
    {
        Task<(ResponseStatus ResponseStatus, List<IndustryType> IndustryTypes)>GetIndustryType(int companyId, int industrySectorId = 0, int industryTypeId = 0, bool forListing = false);
    }
}
