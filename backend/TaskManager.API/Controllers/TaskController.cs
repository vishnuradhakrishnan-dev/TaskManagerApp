using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Models;
using TaskManager.API.Services;

namespace TaskManager.API.Controllers
{
    // "api/tasks" എന്ന് വിളിച്ചാൽ ഈ കൗണ്ടറിലേക്ക് വരണം എന്ന് പറയുന്ന ബോർഡ്
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        // നമ്മുടെ അടുക്കളക്കാരൻ (Service)
        private readonly ITaskService _taskService;

        // ഹോട്ടൽ തുടങ്ങുമ്പോൾ മാനേജർ ഈ അടുക്കളക്കാരനെ കൗണ്ടറിലേക്ക് വിട്ടുതരുന്നു (Constructor)
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // 1. എല്ലാ ടാസ്കുകളും കാണാൻ (GET: api/tasks)
        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _taskService.GetAll();
            return Ok(tasks); // 200 OK എന്ന മറുപടിയും ടാസ്കുകളുടെ ലിസ്റ്റും കൊടുക്കുന്നു
        }

        // 2. പുതിയ ടാസ്ക് ചേർക്കാൻ (POST: api/tasks)
        [HttpPost]
        public IActionResult Add(TaskItem task)
        {
            var createdTask = _taskService.Add(task);
            return Ok(createdTask); // ഉണ്ടാക്കിയ ടാസ്ക് തിരിച്ചു കൊടുക്കുന്നു
        }

        // 3. ഉള്ള ടാസ്ക് തിരുത്താൻ (PUT: api/tasks/1)
        [HttpPut("{id}")]
        public IActionResult Update(int id, TaskItem task)
        {
            var updatedTask = _taskService.Update(id, task);

            // ആ id ഉള്ള ടാസ്ക് ഇല്ലെങ്കിൽ
            if (updatedTask == null)
            {
                return NotFound("ആ ടാസ്ക് ഇവിടെ ഇല്ല!"); // 404 Not Found
            }

            return Ok(updatedTask);
        }

        // 4. ഒരു ടാസ്ക് ഡിലീറ്റ് ചെയ്യാൻ (DELETE: api/tasks/1)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var isDeleted = _taskService.Delete(id);

            if (!isDeleted)
            {
                return NotFound("ഡിലീറ്റ് ചെയ്യാൻ ആ ടാസ്ക് കണ്ടില്ല!"); // 404 Not Found
            }

            return Ok("ടാസ്ക് ഡിലീറ്റ് ചെയ്തു!");
        }
    }
}
