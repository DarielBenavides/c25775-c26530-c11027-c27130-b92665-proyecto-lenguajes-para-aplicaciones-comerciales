using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class AjusteDeInventarioController : Controller
    {//
        // GET: AjusteDeInventarioController
        public ActionResult Index()
        {
            return View();
        }
//
        // GET: AjusteDeInventarioController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AjusteDeInventarioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AjusteDeInventarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AjusteDeInventarioController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AjusteDeInventarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AjusteDeInventarioController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AjusteDeInventarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
