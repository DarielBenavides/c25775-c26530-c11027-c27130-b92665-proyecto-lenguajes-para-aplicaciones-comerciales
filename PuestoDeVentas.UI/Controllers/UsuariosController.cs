using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Facebook;
using System.Security.Claims;
using PuestoDeVentas.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;

namespace PuestoDeVentas.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly PuestoDeVentas.BL.IAdministradorDeUsuarios ElAdministrador;


        public UsuariosController(PuestoDeVentas.BL.IAdministradorDeUsuarios administrador)
        {
            ElAdministrador = administrador;
        }
        [Authorize(Roles = "Administrador del sistema")]
        public ActionResult ListaDeDesautorizados()
        {
           List<Model.Usuario> lista= ElAdministrador.ObtengaLaListaDeUsuariosDesautorizados();

            return View(lista);
        }
        public ActionResult Autorizar(int id)
        {
            ElAdministrador.Autorizar(id);
            return RedirectToAction("ListaDeDesautorizados");
        }

        [HttpGet]
        public IActionResult LoginGoogle(string devolverURL = "Home/Index")
        {
            var propiedades = new AuthenticationProperties
            {
                RedirectUri = Url.Action("ExternalLoginCallback", "Usuarios", new { ReturnUrl = devolverURL })
            };
            return Challenge(propiedades, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string devolverURL = "/Home/Index")
        {
            var resultadoDeAutenticacion = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!resultadoDeAutenticacion.Succeeded)
            {
                return RedirectToAction("Login");
            }

            var identidad = resultadoDeAutenticacion.Principal.Identity as ClaimsIdentity;
            var nombreDeUsuario = identidad.FindFirst(ClaimTypes.Name)?.Value;
            var email = identidad.FindFirst(ClaimTypes.Email)?.Value;

            var usuario = ElAdministrador.ObtenUsuarioPorCorreoElectronico(email,nombreDeUsuario);
            if (usuario == null)
            {
                
                usuario = new Usuario
                {
                    NombreDelUsuario = nombreDeUsuario,
                    CorreoElectronicoDelUsuario = email,
                    Estado = EstadoDeUsuario.Desautorizado,
                    ClaveDelUsuario = Guid.NewGuid().ToString(), 
                };
                ElAdministrador.AgregarUsuarioExterno(usuario);
            }

            if (usuario.Estado == EstadoDeUsuario.Autorizado)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, nombreDeUsuario),
            new Claim(ClaimTypes.Email, email)
        };

                var identidadUsuario = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var propiedadesDeAutor = new AuthenticationProperties();

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidadUsuario), propiedadesDeAutor);

                HttpContext.Session.SetString("Username", nombreDeUsuario);
                return LocalRedirect(devolverURL);
            }
            else
            {
                TempData["ErrorMessage"] = "Su usuario aún no ha sido autorizado por el administrador";
                return RedirectToAction("Login");
            }
        }
        public ActionResult InicioDeSesionConFacebook(string code)
        {

            var facebook = new FacebookClient();
            dynamic result = facebook.Get("/oauth/access_token", new
            {

                client_id = "1795556190924809",
                client_secret = "63ed063d771da4da68d1ebcc15dd93b5",
                redirect_uri = "https://localhost:7210/Usuarios/InicioDeSesionConFacebook",
                code = code

            });


            facebook.AccessToken = result.access_token;



            dynamic me = facebook.Get("/me?fields=name,email");
            string nombre = me.name;
            string email = me.email;

            var usuario = ElAdministrador.ObtenUsuarioPorCorreoElectronico(email,nombre);
            if (usuario == null)
            {
                usuario = new Usuario
                {
                    NombreDelUsuario = nombre,
                    CorreoElectronicoDelUsuario = email,
                    Estado = EstadoDeUsuario.Desautorizado,
                    ClaveDelUsuario = Guid.NewGuid().ToString()
                };
                ElAdministrador.AgregarUsuarioExterno(usuario);
            }

            if (usuario.Estado == EstadoDeUsuario.Autorizado)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, nombre),
            new Claim(ClaimTypes.Email, email)
        };

                var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var propiedadesDeAutor = new AuthenticationProperties();

                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad), propiedadesDeAutor);

                HttpContext.Session.SetString("Username", nombre);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["ErrorMessage"] = "Su usuario aún no ha sido autorizado por el administrador";
                return RedirectToAction("Login");
            }
        }
            public ActionResult Login()
            {

                var facebook = new FacebookClient();
                var loginUrl = facebook.GetLoginUrl(new
                {

                    client_id = "1795556190924809",
                    redirect_uri = "https://localhost:7210/Usuarios/InicioDeSesionConFacebook",
                    scope = "public_profile, email"
                });

                ViewBag.Url = loginUrl;
                return View();
            }

            [HttpPost]
            public async Task<IActionResult> Login(string nombreDeUsuario, string clave)
            {
            var httpClient = new HttpClient();
            Model.Usuario usuario;
            try
            {
                var query = new Dictionary<string, string>()
                {
                    ["nombre"] = nombreDeUsuario.ToString(),
                    ["clave"] = clave.ToString()
                };  
                var uri = QueryHelpers.AddQueryString("https://localhost:7019/api/ServicioDeUsuarios/ObtenElUsuario", query);
                var response = await httpClient.GetAsync(uri);
                string apiResponse = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Model.Usuario>(apiResponse);
                if (TempData["IntentosFallidos"] == null)
                {
                    TempData["IntentosFallidos"] = 0;
                }

                int intentosFallidos = (int)TempData["IntentosFallidos"];

                if (nombreDeUsuario == "google" && clave == "google")
                {
                    var propiedades = new AuthenticationProperties
                    {
                        RedirectUri = Url.Action("GoogleLoginCallback")
                    };
                    return Challenge(propiedades, "Google");
                }

                if (intentosFallidos < 3)
                {
                    if (usuario != null && !ElAdministrador.CompruebeSiEstaBloqueado(nombreDeUsuario))
                    {
                        if (usuario.Estado == EstadoDeUsuario.Autorizado)
                        {


                            ElAdministrador.NotifiqueElIngresoAlUsuario(usuario);
                            TempData.Remove("IntentosFallidos");
                            ElAdministrador.ElimineElBloqueoDelUsuario(usuario);
                            HttpContext.Session.SetString("Username", nombreDeUsuario);

                            var reclamos = new List<Claim>
                         {
                                new Claim(ClaimTypes.Name, nombreDeUsuario),
                                new Claim(ClaimTypes.Role, usuario.RolDelUsuaurio)
                         };
                            var idCaja = Request.Cookies["IdCaja"];
                            if (!string.IsNullOrEmpty(idCaja))
                            {
                                HttpContext.Session.SetInt32("IdCaja", int.Parse(idCaja));
                            }

                            var reclamaIdentidad = new ClaimsIdentity(reclamos, CookieAuthenticationDefaults.AuthenticationScheme);
                            var propiedadesDeAutor = new AuthenticationProperties();
                            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(reclamaIdentidad), propiedadesDeAutor);
                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {

                            TempData["ErrorMessage"] = "Su usuario aún no ha sido autorizado por el administrador";
                            return RedirectToAction("Login");

                        }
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
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = "Algo salio mal "+ex;

                return RedirectToAction("Login");

            }

            /* var usuario = ElAdministrador.ObtenElUsuario(nombreDeUsuario, clave);

                 if (TempData["IntentosFallidos"] == null)
                 {
                     TempData["IntentosFallidos"] = 0;
                 }

                 int intentosFallidos = (int)TempData["IntentosFallidos"];

                 if (nombreDeUsuario == "google" && clave == "google")
                 {
                     var propiedades = new AuthenticationProperties
                     {
                         RedirectUri = Url.Action("GoogleLoginCallback")
                     };
                     return Challenge(propiedades, "Google");
                 }

                 if (intentosFallidos < 3)
                 {
                     if (usuario != null && !ElAdministrador.CompruebeSiEstaBloqueado(nombreDeUsuario))
                     {
                         if (usuario.Estado == EstadoDeUsuario.Autorizado)
                         {


                             ElAdministrador.NotifiqueElIngresoAlUsuario(usuario);
                             TempData.Remove("IntentosFallidos");
                             ElAdministrador.ElimineElBloqueoDelUsuario(usuario);
                             HttpContext.Session.SetString("Username", nombreDeUsuario);

                             var reclamos = new List<Claim>
                         {
                                new Claim(ClaimTypes.Name, nombreDeUsuario),
                                new Claim(ClaimTypes.Role, usuario.RolDelUsuaurio)
                         };
                             var idCaja = Request.Cookies["IdCaja"];
                             if (!string.IsNullOrEmpty(idCaja))
                             {
                                 HttpContext.Session.SetInt32("IdCaja", int.Parse(idCaja));
                             }

                             var reclamaIdentidad = new ClaimsIdentity(reclamos, CookieAuthenticationDefaults.AuthenticationScheme);
                             var propiedadesDeAutor = new AuthenticationProperties();
                             HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(reclamaIdentidad), propiedadesDeAutor);
                             return RedirectToAction("Index", "Home");
                         }
                         else
                         {

                             TempData["ErrorMessage"]= "Su usuario aún no ha sido autorizado por el administrador";
                             return RedirectToAction("Login");

                         }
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
                 }*/
        }
        [HttpGet]
        public IActionResult Logout()
        {
             HttpContext.Session.Clear();

            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return SignOut(new AuthenticationProperties { RedirectUri = "/" }, CookieAuthenticationDefaults.AuthenticationScheme);
        }
        public ActionResult Create()
        {
            return View();
        }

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

        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult CambioDeClave(CambioDeClave cambioDeClave)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Model.Usuario elUsuario = ElAdministrador.ObtenElUsuarioPorNombreDeUsuario(cambioDeClave.NombreDelUsuario);
                    if (elUsuario == null)
                    {
                        ModelState.AddModelError("", "Usuario no encontrado.");
                        return View(cambioDeClave);
                    }

                    ElAdministrador.CambieLaClaveDelUsuario(elUsuario, cambioDeClave.ClaveNueva);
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
        
    }
}
