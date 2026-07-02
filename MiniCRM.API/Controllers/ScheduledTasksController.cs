using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniCRM.Application.Services;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduledTasksController : ControllerBase
    {
        private readonly IScheduledTaskService _taskService;

        public ScheduledTasksController(IScheduledTaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("overdue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ScheduledTaskDto>))]
        public async Task<IActionResult> GetOverdue()
        {
            var tasks = await _taskService.GetOverdueTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("upcoming")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ScheduledTaskDto>))]
        public async Task<IActionResult> GetUpcoming()
        {
            var tasks = await _taskService.GetUpcomingTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("active-count")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
        public async Task<IActionResult> GetActiveCount()
        {
            var count = await _taskService.GetActiveCountAsync();
            return Ok(count);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ScheduledTaskDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateScheduledTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdTask = await _taskService.CreateTaskAsync(dto);
            return CreatedAtAction(nameof(GetUpcoming), new { id = createdTask.Id }, createdTask);
        }

        [HttpPut("{id}/complete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Complete(int id)
        {
            var result = await _taskService.CompleteTaskAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteTaskAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
