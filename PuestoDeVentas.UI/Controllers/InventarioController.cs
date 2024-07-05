using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PuestoDeVentas.Model;
using System;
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
                var respuesta = await httpClient.GetAsync("https://localhost:7019/api/ServicioDeInventarios/ObtengaElInventario");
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
        public ActionResult Details(int id)
        {
            var item = ElAdministrador.ObtenerItemPorId(id);
            var historial = ElAdministrador.ObtengaElHistorialDeUnItem(id);

            var viewModel = new DetalleDeInventario
            {
                Item = item,
                Historico = historial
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
        public ActionResult Create(Model.Inventario item)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                item.ModificadoPor = nombreDeUsuario;
                
                ElAdministrador.AgregueElItem(item);

                return RedirectToAction(nameof(Index));
            }
            catch(Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;

                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            Model.Inventario item;
            item = ElAdministrador.ObtenerItemPorId(id);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Model.Inventario item)
        {
            try
            {
                
                    string nombreDeUsuario = HttpContext.Session.GetString("Username");
                    item.ModificadoPor = nombreDeUsuario;
                    ElAdministrador.EditeElItem(item);
                    return RedirectToAction(nameof(Index));
             
            


            }
            catch
            {
                return View(item);
            }
        }

    }
}
