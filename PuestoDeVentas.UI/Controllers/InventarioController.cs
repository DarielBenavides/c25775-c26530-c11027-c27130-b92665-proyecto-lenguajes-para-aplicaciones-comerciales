using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using PuestoDeVentas.Model;
using System;
using System.Net.Http.Headers;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PuestoDeVentas.UI.Controllers
{
    public class InventarioController : Controller
    {
        private readonly BL.IAdministradorDeInventarios ElAdministrador;
        

        public InventarioController(PuestoDeVentas.BL.IAdministradorDeInventarios administrador)
        {
            ElAdministrador = administrador;
            
        }

        [Authorize]
        public async Task<IActionResult> Index(string nombre)
        {
            List<Model.Inventario> lista ;
            bool filtroRealizado = !string.IsNullOrEmpty(nombre);

            var httpClient = new HttpClient();
            try
            {
                var respuesta = await httpClient.GetAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/ObtengaElInventario");
                string apiResponse = await respuesta.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<Model.Inventario>>(apiResponse);
                if (filtroRealizado)
                {
                    List<Model.Inventario> listaFiltrado = lista
                        .Where(x => x.NombreDelItem.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    ViewBag.FiltroRealizado = true;
                    return View(listaFiltrado);
                }
                else
                {
                    ViewBag.FiltroRealizado = false;
                    return View(lista);
                }
            }
            catch
            {
                return View();

            }

        }

        [Authorize]
        public async Task<IActionResult> Details(int id)
        {


            Model.Inventario inventario;
            List<Model.HistoricoInventario> historial;
     

            var cliente = new HttpClient();
            var query = new Dictionary<string, string>()
            {
                ["id"] = id.ToString()
            };

            var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/ObtenerItemPorId", query);

            var respuesta = await cliente.GetAsync(uri);
            string respuestaDelApi = await respuesta.Content.ReadAsStringAsync();

            inventario = JsonConvert.DeserializeObject<PuestoDeVentas.Model.Inventario>(respuestaDelApi);


            var queryparaWiewModel = new Dictionary<string, string>()
            {
                ["idInventario"] = id.ToString()
            };


            var uriParaViewModel = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/ObtengaElHistorialDeUnItem", queryparaWiewModel);
            var respuestaDeWiewModel = await cliente.GetAsync(uriParaViewModel);
            string respuestaDelApiParaWiewModel = await respuestaDeWiewModel.Content.ReadAsStringAsync();

            historial = JsonConvert.DeserializeObject<List<PuestoDeVentas.Model.HistoricoInventario>>(respuestaDelApiParaWiewModel);



            var viewModel = new DetalleDeInventario
            {
                Item = inventario,
                Historico = historial,
            };

            return View(viewModel);
        }

        [Authorize]
        public ActionResult Create()
        {

            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Model.Inventario item)
        {
            string nombreDeUsuario = HttpContext.Session.GetString("Username");
            item.ModificadoPor = nombreDeUsuario;


            try
            {
                var cliente = new HttpClient();

                string json = JsonConvert.SerializeObject(item);
                var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                var byteContent = new ByteArrayContent(buffer);

                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                await cliente.PostAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/AgregueElItem", byteContent);

                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return View();
            }
        }



        public async Task<ActionResult> Edit(int id)
        {
            Model.Inventario item;

            var cliente = new HttpClient();
            var query = new Dictionary<string, string>()
            {
                ["id"] = id.ToString()
            };

            var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/ObtenerItemPorId", query);

            var respuesta = await cliente.GetAsync(uri);
            string respuestaDelApi = await respuesta.Content.ReadAsStringAsync();

            item = JsonConvert.DeserializeObject<PuestoDeVentas.Model.Inventario>(respuestaDelApi);

           
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Model.Inventario item)
        {
            try
            {
                
                    string nombreDeUsuario = HttpContext.Session.GetString("Username");
                    item.ModificadoPor = nombreDeUsuario;

                var cliente = new HttpClient();
                string json = JsonConvert.SerializeObject(item);

                var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                var byteContent = new ByteArrayContent(buffer);

                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var respuesta = await cliente.PutAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/EditeElItem", byteContent);

                return RedirectToAction(nameof(Index));


            }
            catch
            {
                return View(item);
            }
        }

    }
}
