using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly BL.IAdministradorDeUsuarios ElAdministrador;
        public UsuariosController(PuestoDeVentas.BL.IAdministradorDeUsuarios administrador)
        {
            ElAdministrador = administrador;

        }
        // GET: UsuariosController
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string correo, string clave)
        {
            var usuario = ElAdministrador.ObtenElUsuario(correo, clave);
            if (usuario != null)
            {
              
                return RedirectToAction("Index", "Home");
            }
            else
            {
               
                TempData["ErrorMessage"] = "Correo electrónico o contraseña incorrectos.";
                return RedirectToAction("Login");
            }

        }
            // GET: UsuariosController/Details/5
            public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuariosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuariosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.Usuario usuario)
        {
            try
            {
                ElAdministrador.AgregaElUsuario(usuario);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;
                return View();
            }
        }

        // GET: UsuariosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UsuariosController/Edit/5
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

        // GET: UsuariosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsuariosController/Delete/5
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
