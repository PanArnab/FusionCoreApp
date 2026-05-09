using Basic.Repository;
using Microsoft.Extensions.Configuration;
using Shared.Contracts.Basic.MessageContracts.Response;
using Shared.Contracts.Basic.Models;
using Shared.Contracts.MessageContracts.CommonContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic.Business
{
    public class BasicManager: IBasicManager
    {
        private readonly IBasicRepository _IBasicRepository;

        // It lets your code read values from appsettings.json.
        private readonly IConfiguration _configuration;

        public BasicManager(IBasicRepository basicRepository, IConfiguration configuration)
        {
            _IBasicRepository = basicRepository;
            _configuration = configuration;
        }

    public async Task<GetIndustryTypeResponse> GetIndustryType(int companyId, int industrySectorId, int industryTypeId, bool forListing = false)
    {

        var res = await _IBasicRepository.GetIndustryType(companyId, industrySectorId, industryTypeId, forListing).ConfigureAwait(false);

        if (res.ResponseStatus.IsError || res.ResponseStatus.IsValidation)
        {
            res.ResponseStatus.IsSuccess = false;
            res.ResponseStatus.lstErrorsOrValidations.Add(new ErrorOrValidationMessage
            {
                ErrorMessage = res.ResponseStatus.Comment
            });
        }

        return new GetIndustryTypeResponse
        {
            ResponseStatus = res.ResponseStatus,
            IndustryTypes = res.IndustryTypes
        };
    }



    }

}