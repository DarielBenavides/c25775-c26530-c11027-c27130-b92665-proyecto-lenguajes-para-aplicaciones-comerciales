using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.Protocol.Plugins;
using System.Net.Http;
using System.Net.Http.Headers;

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
        public async Task<IActionResult> Index()
        {
            var httpClient = new HttpClient();

            string nombreDeUsuario = HttpContext.Session.GetString("Username");
            var uriCajaAbierta = $"https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeCajas/ElUsuarioTieneUnaCajaAbierta?usuarioId={nombreDeUsuario}";
            var responseCajaAbierta = await httpClient.GetAsync(uriCajaAbierta);
            responseCajaAbierta.EnsureSuccessStatusCode();
            ViewBag.UsuarioTieneCajaAbierta = JsonConvert.DeserializeObject<bool>(await responseCajaAbierta.Content.ReadAsStringAsync());

            List<Model.AperturasCaja> lista;
            try
            {
                var query = new Dictionary<string, string>()
                {
                    ["nombre"] = nombreDeUsuario
                };
                var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeCajas/ObtengaLaListaDeCajasAbiertas", query);
                var response = await httpClient.GetAsync(uri);
                string apiResponse = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<Model.AperturasCaja>>(apiResponse);
                return View(lista);
            }
            catch
            {
                return View();
            }
        


        }

        
        [Authorize]
        public ActionResult Create()
        {

            return View();
        }
  

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Model.AperturasCaja caja)
        {
            try
            {
                var httpClient = new HttpClient();

                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                caja.UserId = nombreDeUsuario; 

                string json = JsonConvert.SerializeObject(caja);
                var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await httpClient.PostAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeCajas/AbreLaCaja", byteContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    var cajaCreada = JsonConvert.DeserializeObject<Model.AperturaCajaResponse>(responseData);


                    if (cajaCreada != null && cajaCreada.Id != 0)
                    {
                        int idCaja = cajaCreada.Id;

                        HttpContext.Session.SetInt32("IdCaja", idCaja);
                        CookieOptions options = new CookieOptions();
                        options.Expires = DateTime.Now.AddMonths(1);
                        Response.Cookies.Append("IdCaja", idCaja.ToString(), options);
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Error: el ID de la caja no se recibió correctamente del API.";
                        return View();
                    }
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
        public async Task<IActionResult> Edit(Model.AperturasCaja caja)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                caja.UserId = nombreDeUsuario; 

                var httpClient = new HttpClient();
                string json = JsonConvert.SerializeObject(caja);
                var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await httpClient.PutAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeCajas/CerrarCaja", byteContent);

                if (response.IsSuccessStatusCode)
                {
                    HttpContext.Session.Remove("IdCaja");
                    Response.Cookies.Delete("IdCaja");
                    return RedirectToAction(nameof(Index));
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
                TempData["ErrorCerrarCaja"] = excepcion.Message;
                return View();
            }
        }


    }
}
