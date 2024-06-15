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
        [Authorize]
        public ActionResult Index()
        {

            string nombreDeUsuario = HttpContext.Session.GetString("Username");
            ViewBag.UsuarioTieneCajaAbierta = ElAdministrador.ElUsuarioTieneUnaCajaAbierta(nombreDeUsuario);

            List<Model.AperturasCaja> lista;
            lista = ElAdministrador.ObtengaLaListaDeCajasAbiertas(nombreDeUsuario);
            return View(lista);

        }

        
        [Authorize]
        public ActionResult Create()
        {

            return View();
        }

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


        [Authorize]
        public ActionResult Edit(int id)
        {


            return View();

        }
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


    }
}
