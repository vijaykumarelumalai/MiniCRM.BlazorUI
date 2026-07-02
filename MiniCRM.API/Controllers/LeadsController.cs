using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniCRM.Application.Services;
using MiniCRM.Shared.DTOs;
using MiniCRM.Shared.Enums;

namespace MiniCRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leadService;

        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LeadDto>))]
        public async Task<IActionResult> GetAll()
        {
            var leads = await _leadService.GetAllLeadsAsync();
            return Ok(leads);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LeadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var lead = await _leadService.GetLeadByIdAsync(id);
            if (lead == null) return NotFound($"Lead with ID {id} was not found.");
            return Ok(lead);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(LeadDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateLeadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdLead = await _leadService.CreateLeadAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdLead.Id }, createdLead);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLeadDto dto)
        {
            if (id != dto.Id) return BadRequest("Mismatched Lead ID in route and body.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _leadService.UpdateLeadAsync(dto);
            if (!success) return NotFound($"Lead with ID {id} was not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _leadService.DeleteLeadAsync(id);
            if (!success) return NotFound($"Lead with ID {id} was not found.");

            return NoContent();
        }

        [HttpPost("{id}/convert")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Convert(int id, [FromQuery] CustomerType customerType)
        {
            var customer = await _leadService.ConvertLeadToCustomerAsync(id, customerType);
            return Ok(customer);
        }
    }
}
