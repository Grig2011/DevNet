using DevNet.Models;
using DevNet.Repasitories.Quesion;
using Microsoft.AspNetCore.Mvc;

namespace DevNet.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IQuesion quesion;
        public QuestionController(IQuesion quesion)
        {
            this.quesion = quesion;
        }
        public async Task<IActionResult> Index()
        {
            var a = await quesion.GetAllQuesions();    
            return View(a);
        }
        [HttpPost]
        public async Task Delete(int id)
        {
            await quesion.DeleteQuesion(id);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var a = quesion.GetQuesionById(id);
            return View(a);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Quesion model)
        {
            await quesion.Edit(model);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(Quesion model)
        {
            await quesion.AddQuesion(model);
            return RedirectToAction("Index");
        }
    }
}
