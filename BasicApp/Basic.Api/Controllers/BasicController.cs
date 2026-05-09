using Basic.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Basic.MessageContracts.Response;
using System.Security;

namespace Basic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasicController : ControllerBase
    {
        public readonly IBasicManager _IBasicManager;

        public BasicController (IBasicManager basicManager)
        {
            _IBasicManager = basicManager;
        }

        /// <summary>
        /// Get Industry Types based on company and optional industryTypeId
        /// </summary>
        /// <param name="consumer">Web</param>
        /// <param name="companyId"></param>
        /// <param name="industryTypeId">Optional Industry Type ID (default is 0)</param>
        /// <returns>List of Industry Types</returns>
        /// <StoredProcedure>spg_GetIndustryType</StoredProcedure>

        [HttpGet("GetIndustryType")]
        //[Authorize]
        //[PermissionAuthorizeAttribute($"{nameof(HRPermission.HR)}, {nameof(ManagerPermission.MANAGER)}")]
        public async Task<ActionResult<GetIndustryTypeResponse>> GetIndustryType(int industrySectorId = 0, int industryTypeId = 0, bool forListing = false)
        {
            int companyId = 2;// _headerUtility.GetHeaderValueAsInt("CompanyId");

            var response = await _IBasicManager.GetIndustryType(companyId, industrySectorId, industryTypeId, forListing).ConfigureAwait(false);

            return Ok(
                response
                );
        }


    }
}
