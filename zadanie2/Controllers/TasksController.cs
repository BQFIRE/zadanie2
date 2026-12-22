using Microsoft.AspNetCore.Mvc;
using zadanie2.Models;
namespace zadanie2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskaController: ControllerBase
    {
        private static List<TaskItem> tasks = new()
        {
            new TaskItem { Id = 1, Name = "Выучить теорию", Status = true },
            new TaskItem { Id = 2, Name = "Сделать практику", Status = false },
            new TaskItem { Id = 3, Name = "Сдать экзамен", Status = false }
        };
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(tasks);
        }
    }
}
