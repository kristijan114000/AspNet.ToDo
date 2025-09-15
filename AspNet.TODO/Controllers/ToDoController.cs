using AspNet.TODO.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AspNet.TODO.Controllers
{
    public class ToDoController : Controller
    {
        private readonly IToDoRepository tRepository;

        public ToDoController(IToDoRepository tRepository)
        {
            this.tRepository = tRepository;
        }
        public IActionResult Index()
        {
            var todos = tRepository.GetTodos();
            return View(todos);
        }
    }
}
