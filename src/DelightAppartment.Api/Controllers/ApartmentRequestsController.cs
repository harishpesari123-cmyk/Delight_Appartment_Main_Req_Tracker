using Microsoft.AspNetCore.Mvc;
using DelightAppartment.Core.Models;
using DelightAppartment.Core.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DelightAppartment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApartmentRequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public ApartmentRequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApartmentRequest>>> GetAllRequests()
        {
            var requests = await _requestService.GetAllRequests();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApartmentRequest>> GetRequestById(int id)
        {
            var request = await _requestService.GetRequestById(id);
            if (request == null)
            {
                return NotFound();
            }
            return Ok(request);
        }

        [HttpPost]
        public async Task<ActionResult<ApartmentRequest>> CreateRequest(ApartmentRequest request)
        {
            var createdRequest = await _requestService.CreateRequest(request);
            return CreatedAtAction(nameof(GetRequestById), new { id = createdRequest.Id }, createdRequest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRequest(int id, ApartmentRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest();
            }

            await _requestService.UpdateRequest(request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var request = await _requestService.GetRequestById(id);
            if (request == null)
            {
                return NotFound();
            }

            await _requestService.DeleteRequest(id);
            return NoContent();
        }
    }
}