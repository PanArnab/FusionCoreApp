using Dapper;
using Shared.Contracts.Basic.Models;
using Shared.Contracts.MessageContracts.CommonContracts;

namespace Basic.Repository
{
    public class BasicRepository: IBasicRepository
    {
        private readonly DapperContext _dapperContext;

        public BasicRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<(ResponseStatus ResponseStatus, List<IndustryType> IndustryTypes)>GetIndustryType(int companyId, int industrySectorId = 0, int industryTypeId = 0, bool forListing = false)
        {            
            DapperColumnMapper.EnsureTypeMap<IndustryType>();

            var industryTypes = new List<IndustryType>();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@IndustrySectorId", industrySectorId);
            parameters.Add("@IndustryTypeId", industryTypeId);
            parameters.Add("@ForListing", forListing);

            using var multi = await _dapperContext.QueryMultipleAsync("spg_GetIndustryType", parameters);

            var responseStatus = await multi.ReadFirstOrDefaultAsync<ResponseStatus>();

            if (responseStatus != null && !responseStatus.IsError && !responseStatus.IsValidation)
            {
                industryTypes = (await multi.ReadAsync<IndustryType>()).ToList();
            }

            return (ResponseStatus:responseStatus, IndustryTypes:industryTypes);
        }
    }

}