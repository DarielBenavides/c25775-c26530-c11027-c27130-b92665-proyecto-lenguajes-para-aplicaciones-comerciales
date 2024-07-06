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
using System.Net.Http.Headers;
using Azure;
using System.Net.Http;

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
        public async Task<IActionResult> ListaDeDesautorizados()
        {
            try
            {
                List<Model.Usuario> lista;
                var httpClient = new HttpClient();
                var respuesta = await httpClient.GetAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/ObtengaLaListaDeUsuariosDesautorizados");
                string apiResponse = await respuesta.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<Model.Usuario>>(apiResponse);
                return View(lista);


            }
            catch
            {
                return View();

            }

        }
        public async Task<IActionResult> Autorizar(int id)
        {
            var httpClient = new HttpClient();

            try
            {
                var query = new Dictionary<string, string>()
                {

                    ["id"] = id.ToString()
                };
                var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/Autorizar", query);

                var response = await httpClient.PutAsync(uri, null);
                return RedirectToAction("ListaDeDesautorizados");

            }
            catch
            {
                return View();
            }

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
            var httpClient = new HttpClient();
            Model.Usuario usuario;
            var resultadoDeAutenticacion = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!resultadoDeAutenticacion.Succeeded)
            {
                return RedirectToAction("Login");
            }

            var identidad = resultadoDeAutenticacion.Principal.Identity as ClaimsIdentity;
            var nombreDeUsuario = identidad.FindFirst(ClaimTypes.Name)?.Value;
            var email = identidad.FindFirst(ClaimTypes.Email)?.Value;
            try
            {
                var query = new Dictionary<string, string>()
                {
                    ["correo"] = email.ToString(),
                    ["nombre"] = nombreDeUsuario.ToString()
                };
                var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/ObtenUsuarioPorCorreoElectronico", query);
                var response = await httpClient.GetAsync(uri);
                string apiResponse = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Model.Usuario>(apiResponse);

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
            catch
            {
                return View();
            }

        }

        public async Task<IActionResult> InicioDeSesionConFacebook(string code)
        {

            var facebook = new FacebookClient();
            dynamic result = facebook.Get("/oauth/access_token", new
            {

                client_id = "1795556190924809",
                client_secret = "63ed063d771da4da68d1ebcc15dd93b5",
                redirect_uri = "https://puestodeventasui20240705210925.azurewebsites.net/Usuarios/InicioDeSesionConFacebook",
                code = code

            });

            var httpClient = new HttpClient();

            facebook.AccessToken = result.access_token;

          

            dynamic me = facebook.Get("/me?fields=name,email");
            string nombre = me.name;
            string email = me.email;
            Model.Usuario usuario;
            try
            {
                var query = new Dictionary<string, string>()
                {
                    ["correo"] = email.ToString(),
                    ["nombre"] = nombre.ToString()
                };
                var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/ObtenUsuarioPorCorreoElectronico", query);
                var response = await httpClient.GetAsync(uri);
                string apiResponse = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Model.Usuario>(apiResponse);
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
            catch
            {
                return View();
            }

         
        }
            public ActionResult Login()
            {

                var facebook = new FacebookClient();
                var loginUrl = facebook.GetLoginUrl(new
                {

                    client_id = "1795556190924809",
                    redirect_uri = "https://puestodeventasui20240705210925.azurewebsites.net/Usuarios/InicioDeSesionConFacebook",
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
                var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/ObtenElUsuario", query);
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
        public async Task<IActionResult> Create(Model.Usuario usuario)
        {
            try
            {
                var httpClient = new HttpClient();
                string json = JsonConvert.SerializeObject(usuario);
                var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await httpClient.PostAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/AgregaElUsuario", byteContent);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Login));
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Error: {response.StatusCode}, {errorContent}";
                    return View();
                }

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
        public async Task <IActionResult> CambioDeClave(CambioDeClave cambioDeClave)
        {
            if (ModelState.IsValid)
            {
                var httpClient = new HttpClient();

                try
                {
                    Model.Usuario elUsuario;
                    var query = new Dictionary<string, string>()
                    {
                        ["nombre"] = cambioDeClave.NombreDelUsuario
                    };

                    var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeUsuarios/ObtenElUsuarioPorNombreDeUsuario", query);
                    var response = await httpClient.GetAsync(uri);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    elUsuario = JsonConvert.DeserializeObject<Model.Usuario>(apiResponse);
                    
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
