using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Trialx.AppBack.Helper;
using Trialx.UnitOfWork.InterfacesGen;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.AppBack.Controllers.EntitiesGen
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/combosgen")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Administrator")]
    [ApiController]
    public class ComboGensController : ControllerBase
    {
        private readonly ICroUnitOfWork _croUnitOfWork;
        private readonly IDocumentTypeUnitOfWork _documentTypeUnitOfWork;
        private readonly IEnrollingUnitOfWork _enrollingUnitOfWork;
        private readonly IIndicationUnitOfWork _indicationUnitOfWork;
        private readonly IStudyUnitOfWork _studyUnitOfWork;
        private readonly IIrbUnitOfWork _irbUnitOfWork;
        private readonly ISponsorUnitOfWork _sponsorUnitOfWork;
        private readonly ITherapeuticAreaUnitOfWork _therapeuticUnitOfWork;
        private readonly IStringLocalizer _localizer;

        public ComboGensController(ICroUnitOfWork croUnitOfWork, IDocumentTypeUnitOfWork documentTypeUnitOfWork,
            IEnrollingUnitOfWork enrollingUnitOfWork, IIndicationUnitOfWork indicationUnitOfWork, IStudyUnitOfWork studyUnitOfWork,
            IIrbUnitOfWork irbUnitOfWork, ISponsorUnitOfWork sponsorUnitOfWork,
            ITherapeuticAreaUnitOfWork therapeuticUnitOfWork, IStringLocalizer localizer)
        {
            _croUnitOfWork = croUnitOfWork;
            _documentTypeUnitOfWork = documentTypeUnitOfWork;
            _enrollingUnitOfWork = enrollingUnitOfWork;
            _indicationUnitOfWork = indicationUnitOfWork;
            _studyUnitOfWork = studyUnitOfWork;
            _irbUnitOfWork = irbUnitOfWork;
            _sponsorUnitOfWork = sponsorUnitOfWork;
            _therapeuticUnitOfWork = therapeuticUnitOfWork;
            _localizer = localizer;
        }

        [HttpGet("loadComboPhase")]
        public async Task<IActionResult> GetPhaseAsync()
        {
            try
            {
                var response = await _studyUnitOfWork.ComboAsync();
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

        [HttpGet("ComboCros")]
        public async Task<IActionResult> GetCrosAsync()
        {
            try
            {
                var response = await _croUnitOfWork.ComboAsync();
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

        [HttpGet("ComboDocument")]
        public async Task<IActionResult> GetdocumentsAsync()
        {
            try
            {
                var response = await _documentTypeUnitOfWork.ComboAsync();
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

        [HttpGet("ComboEnrolling")]
        public async Task<IActionResult> GetEnrollingAsync()
        {
            try
            {
                var response = await _enrollingUnitOfWork.ComboAsync();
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

        [HttpGet("ComboIndication")]
        public async Task<IActionResult> GetIndicationAsync()
        {
            try
            {
                var response = await _indicationUnitOfWork.ComboAsync();
                return ResponseHelper.Format(response);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, _localizer["Generic_UnexpectedError"] + ": " + ex.Message);
            }
        }

        [HttpGet("ComboIrb")]
        public async Task<IActionResult> GetIrbAsync()
        {
            try
            {
                var response = await _irbUnitOfWork.ComboAsync();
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

        [HttpGet("ComboSponsor")]
        public async Task<IActionResult> GetSponsorAsync()
        {
            try
            {
                var response = await _sponsorUnitOfWork.ComboAsync();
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

        [HttpGet("ComboTherapeutic")]
        public async Task<IActionResult> GetComboTherapeuticAsync()
        {
            try
            {
                var response = await _therapeuticUnitOfWork.ComboAsync();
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