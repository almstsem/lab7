using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; // Нужно для List

namespace lab7blin.Controllers
{
    // Класс для выпадающего списка (из пункта 5.5 методички)
    public class ListDemo
    {
        public int ListItemValue { get; set; }
        public string ListItemText { get; set; }
    }

    public class HomeController : Controller
    {
        // Коллекция для списка
        private List<ListDemo> _listDemo;

        // Конструктор, где мы заполняем список
        public HomeController()
        {
            _listDemo = new List<ListDemo>
            {
                new ListDemo { ListItemValue = 1, ListItemText = "Item 1" },
                new ListDemo { ListItemValue = 2, ListItemText = "Item 2" },
                new ListDemo { ListItemValue = 3, ListItemText = "Item 3" }
            };
        }

        public IActionResult Index()
        {
            // Передаем текст через ViewData (пункт 3.3 m)
            ViewData["Text"] = "Лабораторная работа №2";

            // Передаем список для select через ViewData (пункт 5.5)
            ViewData["Lst"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_listDemo, "ListItemValue", "ListItemText");

            return View();
        }
    }
}