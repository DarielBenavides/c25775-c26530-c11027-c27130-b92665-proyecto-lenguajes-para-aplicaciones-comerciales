using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Facebook;
using System.Security.Claims;
using PuestoDeVentas.Model;

namespace PuestoDeVentas.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly PuestoDeVentas.BL.IAdministradorDeUsuarios ElAdministrador;


        public UsuariosController(PuestoDeVentas.BL.IAdministradorDeUsuarios administrador)
        {
            ElAdministrador = administrador;
        }

        // GET: UsuariosController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LoginGoogle(string returnUrl = "Home/Index")
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("ExternalLoginCallback", "Usuarios", new { ReturnUrl = returnUrl })
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = "/Home/Index")
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!authenticateResult.Succeeded)
            {
                return RedirectToAction("Login");
            }

            // Obtener el nombre del usuario
            var claimsIdentity = authenticateResult.Principal.Identity as ClaimsIdentity;
            var userName = claimsIdentity.FindFirst(ClaimTypes.Name)?.Value;

            // Almacenar el nombre del usuario en la sesión
            HttpContext.Session.SetString("Username", userName);

            return LocalRedirect(returnUrl);
        }
        public ActionResult InicioDeSesionConFacebook(string code)
        {

            var fb = new FacebookClient();
            dynamic result = fb.Get("/oauth/access_token", new
            {

                client_id = "1795556190924809",
                client_secret = "63ed063d771da4da68d1ebcc15dd93b5",
                redirect_uri = "https://localhost:7210/Usuarios/InicioDeSesionConFacebook",
                code = code

            });


            fb.AccessToken = result.access_token;



            dynamic me = fb.Get("/me?fields=name,email");
            string name = me.name;
            string email = me.email;

            var claims = new List<Claim>
              {
                  new Claim(ClaimTypes.Name, name),
                  new Claim(ClaimTypes.Email, email)
              };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties();

            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            HttpContext.Session.SetString("Username", name);
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Login()
        {

            var fb = new FacebookClient();
            var loginUrl = fb.GetLoginUrl(new
            {

                client_id = "1795556190924809",
                redirect_uri = "https://localhost:7210/Usuarios/InicioDeSesionConFacebook",
                scope = "public_profile, email"
            });

            ViewBag.Url = loginUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string nombreDeUsuario, string clave)
        {
            var usuario = ElAdministrador.ObtenElUsuario(nombreDeUsuario, clave);

            if (TempData["IntentosFallidos"] == null)
            {
                TempData["IntentosFallidos"] = 0;
            }

            int intentosFallidos = (int)TempData["IntentosFallidos"];

            if (nombreDeUsuario == "google" && clave == "google")
            {
                var properties = new AuthenticationProperties
                {
                    RedirectUri = Url.Action("GoogleLoginCallback")
                };
                return Challenge(properties, "Google");
            }

            if (intentosFallidos < 3)
            {
                if (usuario != null && !ElAdministrador.CompruebeSiEstaBloqueado(nombreDeUsuario))
                {
                    ElAdministrador.NotifiqueElIngresoAlUsuario(usuario);
                    TempData.Remove("IntentosFallidos");
                    ElAdministrador.ElimineElBloqueoDelUsuario(usuario);
                    HttpContext.Session.SetString("Username", nombreDeUsuario);

                    var claims = new List<Claim>
                    {
                           new Claim(ClaimTypes.Name, nombreDeUsuario),
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties();
                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
                    return RedirectToAction("Index", "Home");
                }
                else if (ElAdministrador.ExisteElUsuario(nombreDeUsuario) && !ElAdministrador.CompruebeSiEstaBloqueado(nombreDeUsuario))
                {
                    intentosFallidos++;
                    TempData["IntentosFallidos"] = intentosFallidos;
                    TempData.Keep("IntentosFallidos");

                    if (intentosFallidos == 3)
                    {
                        ElAdministrador.BloqueaElUsuario(nombreDeUsuario);
                        TempData["ErrorMessage"] = "Usuario bloqueado.";
                        TempData["IntentosFallidos"] = 0;
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Nombre de usuario o contraseña incorrectos.";
                        return RedirectToAction("Login");
                    }
                }
                else if (ElAdministrador.CompruebeSiEstaBloqueado(nombreDeUsuario))
                {
                    ElAdministrador.NotifiqueElIntentoDeIngresoAlUsuarioBloqueado(nombreDeUsuario);

                    TempData["ErrorMessage"] = "Usuario bloqueado.";
                    return RedirectToAction("Login");
                }
                else
                {
                    TempData["ErrorMessage"] = "Nombre de usuario o contraseña incorrectos.";
                    return RedirectToAction("Login");
                }
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        [HttpGet]
        public IActionResult Logout()
        {
             HttpContext.Session.Clear();

            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return SignOut(new AuthenticationProperties { RedirectUri = "/" }, CookieAuthenticationDefaults.AuthenticationScheme);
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
                return RedirectToAction(nameof(Login));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;
                return View();
            }
        }

        public ActionResult CambioDeClave()
        {

            return View();
        }

        // POST: UsuariosController/Create
        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult CambioDeClave(CambioDeClave cambioDeClave)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Model.Usuario elUsuario = ElAdministrador.ObtenElUsuarioPorNombreDeUsuario(cambioDeClave.elNombreDelUsuario);
                    if (elUsuario == null)
                    {
                        ModelState.AddModelError("", "Usuario no encontrado.");
                        return View(cambioDeClave);
                    }

                    ElAdministrador.CambieLaClaveDelUsuario(elUsuario, cambioDeClave.laClaveNueva);
                    return RedirectToAction(nameof(Login));
                }
                catch (Exception excepcion)
                {
                    TempData["ErrorMessage"] = excepcion.Message;
                    return View(cambioDeClave);
                }
            }

            return View(cambioDeClave);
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
