using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Trialx.AppBack.Helper;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.AppBack.Controllers.EntitiesStudy
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/edocsigners")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Administrator, Member, Investigator, Coordinator")]
    [ApiController]
    public class EdocSignersController : ControllerBase
    {
        private readonly IEdocSignerUnitOfWork _unitOfWork;
        private readonly IStringLocalizer _localizer;

        public EdocSignersController(IEdocSignerUnitOfWork unitOfWork, IStringLocalizer localizer)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationDTO pagination)
        {
            try
            {
                ClaimsDTOs userClaimsInfo = User.GetEmailOrThrow(_localizer, HttpContext);
                var response = await _unitOfWork.GetAsync(pagination, userClaimsInfo);
                return ResponseHelper.Format(response);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message); // Ya está localizado
            }
            catch (Exception ex)
            {
                return StatusCode(500, _localizer["Generic_UnexpectedError"] + ": " + ex.Message);
            }
        }
    }
}