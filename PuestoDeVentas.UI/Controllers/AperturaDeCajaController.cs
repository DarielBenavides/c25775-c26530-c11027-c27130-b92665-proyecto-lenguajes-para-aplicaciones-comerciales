using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class AperturaDeCajaController : Controller
    {
        private readonly BL.IAdministradorDeCajas ElAdministrador;


        public AperturaDeCajaController(PuestoDeVentas.BL.IAdministradorDeCajas administrador)
        {
            ElAdministrador = administrador;
        }
        // GET: AperturaDeCajaController
        [Authorize]
        public ActionResult Index()
        {

            string nombreDeUsuario = HttpContext.Session.GetString("Username");
            ViewBag.UsuarioTieneCajaAbierta = ElAdministrador.ElUsuarioTieneUnaCajaAbierta(nombreDeUsuario);

            List<Model.AperturasCaja> lista;
            lista = ElAdministrador.ObtengaLaListaDeCajasAbiertas(nombreDeUsuario);
            return View(lista);
            
        }

        // GET: AperturaDeCajaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AperturaDeCajaController/Create
        [Authorize]
        public ActionResult Create()
        {

            return View();
        }

        // POST: AperturaDeCajaController/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.AperturasCaja caja)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                caja.UserId = nombreDeUsuario;

                ElAdministrador.AbreLaCaja(caja);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorAbrirCaja"] = excepcion.Message;

                return View();
            }
        }


        // GET: AperturaDeCajaController/Edit/5
        [Authorize]
        public ActionResult Edit(int id)
        {
            

            return View();

        }

        // POST: AperturaDeCajaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Model.AperturasCaja caja)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                caja.UserId = nombreDeUsuario;
                ElAdministrador.CerrarCaja(caja);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorCerrarCaja"] = excepcion.Message;

                return View();
            }
        }

        // GET: AperturaDeCajaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AperturaDeCajaController/Delete/5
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
