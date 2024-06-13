using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        // GET: InventarioController

        [Authorize]
        public ActionResult Index(string nombre)
        {
            List<Model.Inventario> lista = ElAdministrador.ObtengaElInventario();
            bool filtroRealizado = !string.IsNullOrEmpty(nombre);

            if (filtroRealizado)
            {
                List<Model.Inventario> listaFiltrado = lista
                    .Where(x => x.elNombreDelItem.Contains(nombre, StringComparison.OrdinalIgnoreCase))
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

        // GET: InventarioController/Details/5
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

        // GET: InventarioController/Create
        [Authorize]
        public ActionResult Create()
        {

            return View();
        }

        // POST: InventarioController/Create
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

        // GET: InventarioController/Edit/5
        public ActionResult Edit(int id)
        {
            Model.Inventario item;
            item = ElAdministrador.ObtenerItemPorId(id);
            return View(item);
        }

        // POST: InventarioController/Edit/5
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

        // GET: InventarioController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InventarioController/Delete/5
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
