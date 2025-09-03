using FirstSolution.Exceptions;
using FirstSolution.Services;
using Microsoft.AspNetCore.Mvc;

namespace FirstSolution.Controllers
{
    public class AdvertisingController : ControllerBase
    {
        private AdvertisingService _service;
        public AdvertisingController(AdvertisingService services)
        {
            _service = services;
        }

        [HttpGet]
        [Route("[controller]/load")]
        public IActionResult LoadDocument()
        {
            try
            {
                _service.LoadFile();
                return Ok();
            }
            catch (InitialLocateException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet]
        [Route("[controller]/find-platform-by-location")]
        public IActionResult GetPlatformsForLocate(string location)
        {
            try
            {
                return Ok(_service.GetPlatformByLocate(location));
            }
            catch(NotFoundPlatformsByLocate ex)
            {
                return BadRequest(ex.Message);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
