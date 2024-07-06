using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using PuestoDeVentas.Model;
using System;
using System.Net.Http.Headers;

namespace PuestoDeVentas.UI.Controllers
{
    public class AjusteDeInventarioController : Controller
    {
        private readonly BL.IAdministradorDeInventarios ElAdministrador;


        public AjusteDeInventarioController(PuestoDeVentas.BL.IAdministradorDeInventarios administrador)
        {
            ElAdministrador = administrador;
        }

        [Authorize]
        
        public  async Task <ActionResult> Index(String nombre)
        {


            List<Model.Inventario> lista;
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


        public async Task<ActionResult> Details(int id)
        {

            Model.AjusteDeInventarios ajuste;
            var cliente = new HttpClient();

            var query = new Dictionary<string, string>()
            {

                ["id"] = id.ToString(),
            };

            var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeAjusteDeInventarios/ObtenerAjustePorId", query);

            var response = await cliente.GetAsync(uri);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ajuste = JsonConvert.DeserializeObject<Model.AjusteDeInventarios>(apiResponse);
            return View(ajuste);
        }

        [Authorize]

        public async Task<ActionResult> Create(int id)
        {

            Model.Inventario inventario;
            Model.AjusteDeInventarios ajuste;


            var clientehttp = new HttpClient();

            var query = new Dictionary<string, string>()
            {

                ["id"] = id.ToString()
            };

            var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeInventarios/ObtenerItemPorId", query);

            var respuesta = await clientehttp.GetAsync(uri);
            string respuestaDelApi = await respuesta.Content.ReadAsStringAsync();

            inventario = JsonConvert.DeserializeObject<Model.Inventario>(respuestaDelApi);

            ajuste = new Model.AjusteDeInventarios();
            ajuste.CantidadActual = inventario.CantidadDelItem;
            ajuste.Id_Inventario = inventario.Id;

            return View(ajuste);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Model.AjusteDeInventarios item)
        {
            var cliente = new HttpClient();
            bool sePuedeAjustar = ElAdministrador.SePuedeAjustar(item);


            try
            {

                if (ElAdministrador.SePuedeAjustar(item))
                {
                    string nombreDeUsuario = HttpContext.Session.GetString("Username");
                    item.UserId = nombreDeUsuario;
                    string json = JsonConvert.SerializeObject(item);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(json);
                    var byteContent = new ByteArrayContent(buffer);

                    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json"); 

                    await cliente.PostAsync("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeAjusteDeInventarios/AgregueUnAjuste", byteContent);


                }
                else
                {
                  
                    TempData["ErrorMessage"] = "No hay suficiente inventario";
                    return View();
                }


                return RedirectToAction(nameof(Index));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;

                return View();
            }



        }

        [Authorize]
        public async Task<ActionResult> HistorialDeAjustes(int id)
        {

            var cliente = new HttpClient();
            List<Model.AjusteDeInventarios> historial;


            var query = new Dictionary<string, string>()
            {

                ["id"] = id.ToString(),
            };

            var uri = QueryHelpers.AddQueryString("https://puestodeventassi20240705212012.azurewebsites.net/api/ServicioDeAjusteDeInventarios/HistorialDeAjustes", query);

            var response = await cliente.GetAsync(uri);
            string apiResponse = await response.Content.ReadAsStringAsync();
            historial = JsonConvert.DeserializeObject<List<Model.AjusteDeInventarios>>(apiResponse);
            return View(historial);

        }


    }
}
