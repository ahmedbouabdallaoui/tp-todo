using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TODO_Correction.Filters;
using TODO_Correction.Mappers;
using TODO_Correction.Models;
using TODO_Correction.Services;
using TODO_Correction.ViewModels;

namespace TODO_Correction.Controllers
{
    [AuthenticationFilter]  
    [ThemeFilter]           
    [LoggingFilter]        
    public class TodosController : Controller
    {
        private readonly ISessionManagerService _session;

        public TodosController(ISessionManagerService session)
        {
            _session = session;
        }

        // REMOVED duplicate [ThemeFilter] here
        public IActionResult Index()
        {
            // Load todos from session
            List<Todo> todos = new List<Todo>();
            var todosJson = HttpContext.Session.GetString("todos");

            if (!string.IsNullOrEmpty(todosJson))
            {
                todos = JsonSerializer.Deserialize<List<Todo>>(todosJson);
            }

            return View(todos);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        // REMOVED duplicate [ThemeFilter] here
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos"));
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);

            _session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
    }
}