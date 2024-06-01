using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class InicioDeSesionController : Controller
    {
        // GET: InicioDeSesionController
        public ActionResult Index()
        {
            return View();
        }

        // GET: InicioDeSesionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: InicioDeSesionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InicioDeSesionController/Create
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

        // GET: InicioDeSesionController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InicioDeSesionController/Edit/5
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

        // GET: InicioDeSesionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InicioDeSesionController/Delete/5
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
