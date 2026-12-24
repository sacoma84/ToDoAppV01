using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoAppV01.Data;
using ToDoAppV01.Models;

namespace ToDoAppV01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public List<ToDoList?> testList = new List<ToDoList?>();

        // -------------------------------------------------------
        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="logger"></param>
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // -------------------------------------------------------
        /// <summary>
        /// Show the main page with the ToDoLists and their items.
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            
            ToDoList toDoList = new ToDoList()
            {
                Id = 0,
                ListTitle = "My ToDo List",
                ListDescription = "This is a test todo list",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                UserId = "user0"
            };
            toDoList.Items = new List<ToDoItem>()
            {
                new ToDoItem()
                {
                    Id = 1,
                    ItemTitle = "Test Item 1",
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now,
                    ToDoListId = toDoList.Id,
                    IsRepetitive = false
                },
                 new ToDoItem()
                {
                    Id = 2,
                    ItemTitle = "Test Item 2",
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now,
                    ToDoListId = toDoList.Id,
                    IsRepetitive = false
                }
            };

            testList.Add(toDoList);
            ViewBag.ToDoLists = testList;

            return View();
        }

        // -------------------------------------------------------
        /// <summary>
        /// Show the privacy policy page.
        /// </summary>
        /// <returns></returns>
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // -------------------------------------------------------
        /// <summary>
        /// Create a new ToDoItem in the specified ToDoList.
        /// </summary>
        /// <param name="toDoListId"></param>
        /// <param name="toDoText"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult CreateNewToDoItem(int toDoListId, string toDoText)
        {
            //if (!User.Identity?.IsAuthenticated ?? true)
            //    return Challenge(); // oder RedirectToAction("Login")
            Trace.WriteLine($"CreateNewToDoItem called: {toDoListId} - {toDoText}");

            foreach (var list in testList)
            {
                Trace.WriteLine($"ToDoList: {list?.Id} - {list?.ListTitle}");
                foreach (var item in list?.Items)
                {
                    Trace.WriteLine($"  ToDoItem: {item.Id} - {item.ItemTitle}");
                }
            }

            var toDoList = testList.FirstOrDefault(t => t?.Id == toDoListId); // Fehler, wenn kein User eingeloggt ist, ist die "testList" leer und es wird null zurückgegeben. Dann kommt es zu einem NullReferenceException, wenn versucht wird, auf "toDoList.Items" zuzugreifen.
            if (toDoList == null)
            {
                Trace.WriteLine($"ToDoList with Id {toDoListId} not found.");

                if (!User.Identity?.IsAuthenticated ?? true)
                    return Challenge(); // oder: RedirectToAction("Login")
                
                //toDoList = testList.FirstOrDefault(); // funktioniert NICHT!
            }
            toDoList.Items.Add(new ToDoItem()
            {
                Id = toDoList.Items.Count,
                ToDoListId = toDoListId,
                ItemTitle = toDoText,
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                IsRepetitive = false
            });
            //ToDoItem newToDoItem = new ToDoItem()
            //{
            //    ToDoListId = toDoListId,
            //    ItemTitle = toDoText,
            //    IsCompleted = false,
            //    CreatedAt = DateTime.Now,
            //    ModifiedAt = DateTime.Now
            //};

            //toDoList.Add(newToDoItem);

            return RedirectToAction("Index");
        }
    }
}
