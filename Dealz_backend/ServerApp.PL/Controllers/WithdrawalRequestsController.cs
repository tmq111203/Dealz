using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WithdrawalRequestsController : ControllerBase
    {
        private readonly IWithdrawalRequestService _withdrawalRequestService;

        public WithdrawalRequestsController(IWithdrawalRequestService withdrawalRequestService)
        {
            _withdrawalRequestService = withdrawalRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _withdrawalRequestService.GetAllVmAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _withdrawalRequestService.GetVmByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(InputWithdrawalRequestVm input)
        {
            var newId = await _withdrawalRequestService.AddAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = newId }, input);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InputWithdrawalRequestVm input)
        {
            var result = await _withdrawalRequestService.UpdateAsync(id, input);
            if (result == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _withdrawalRequestService.DeleteVmAsync(id);
            if (result == 0) return NotFound();
            return NoContent();
        }
    }
}
