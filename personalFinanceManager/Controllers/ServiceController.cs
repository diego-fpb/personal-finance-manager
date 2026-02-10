using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personalFinanceManager.Context;
using personalFinanceManager.Entities;
using personalFinanceManager.Managers;
using personalFinanceManager.Models;
using System.Security.Claims;

namespace personalFinanceManager.Controllers
{
    [Authorize]
    public class ServiceController(ServiceManager _serviceManager) : Controller
    {
        public IActionResult Index()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var list = _serviceManager.GetAll(int.Parse(userId));

            return View(list);
        }

        [HttpGet]
        public IActionResult New()
        {
            return View();
        }

        [HttpPost]
        public IActionResult New(ServiceVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            model.UserId = int.Parse(userId);
            var response = _serviceManager.New(model);
            if (response == 1) return RedirectToAction("Index");

            ViewBag.message = "Error";
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _serviceManager.GetById(id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ServiceVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = _serviceManager.Edit(model);
            if (response == 1) return RedirectToAction("Index");

            ViewBag.message = "Error";
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var response = _serviceManager.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
