using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TodoList.Models;
using UserCase;

namespace TodoList.Controllers
{
    public class HomeController : Controller
    {
        private readonly TodoListManager _listManager;

        public HomeController(TodoListManager todoListManager)
        {
            _listManager = todoListManager;
        }
        public IActionResult Index()
        {
            var todoListItems = _listManager.GetTodoItems();
            return View(new TodoListViewModel() 
            { Items = todoListItems.Select(ti => new Item() {
                Text = ti.Text,
                Id = ti.Id,
                IsCompleted = ti.IsCompleted
             }) 
            });
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");

        }

        [HttpPost]
        public IActionResult Add(Item item)
        {
            _listManager.AddTodoItem(new TodoItem()
            {
                Text = item.Text,
                Id = item.Id,
                IsCompleted = false
            });

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            _listManager.Delete(id);
            var todoListItems = _listManager.GetTodoItems();
            return RedirectToAction("Index", new TodoListViewModel()
            {
                Items = todoListItems.Select(ti => new Item()
                {
                    Text = ti.Text,
                    Id = ti.Id,
                    IsCompleted = ti.IsCompleted
                })
            });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _listManager.GetTodoItems().First(i => i.Id == id);

            var updateItem = new EditItemViewModel()
            {
                Id = item.Id,
                Text = item.Text,
                IsCompleted = item.IsCompleted
            };
            return View(updateItem);
        }

        [HttpPost] 
        public IActionResult Edit(EditItemViewModel edit)
        {
            _listManager.Update(new TodoItem()
            {
                Id = edit.Id,
                Text = edit.Text,
                IsCompleted = edit.IsCompleted
            });

            return RedirectToAction("index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
