using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiTrainingsController : ControllerBase
    {
        private readonly ITrainModelService _trainModelService;

        public AiTrainingsController(ITrainModelService trainModelService)
        {
            _trainModelService = trainModelService;
        }

        [HttpPost("run")]
        public async Task<IActionResult> RunTraining()
        {
            var success = await _trainModelService.RunTrainingScriptAsync();
            return success ? Ok("Training completed successfully.") : StatusCode(500, "Training failed.");
        }
    }
}
