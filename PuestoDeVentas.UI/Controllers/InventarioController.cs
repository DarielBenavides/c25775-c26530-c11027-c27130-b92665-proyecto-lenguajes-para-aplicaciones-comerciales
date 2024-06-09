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
        public ActionResult Index(string nombre)
        {
            List<Model.Inventario> lista;
            lista = ElAdministrador.ObtengaElInventario();

            if (nombre is null)
                return View(lista);
            else
            {
                List<Model.Inventario> listaFiltrado;
                listaFiltrado = lista.Where(x => x.elNombreDelItem.Contains(nombre)).ToList();
                return View(listaFiltrado);
            }
           
        }

        // GET: InventarioController/Details/5
        public ActionResult Details(int id)
        {
            var item = ElAdministrador.ObtenerItemPorId(id);
            var historial = ElAdministrador.ObtengaElHistorialDeUnLibro(id);

            var viewModel = new DetalleDeInventario
            {
                Item = item,
                Historico = historial
            };

            return View(viewModel);
        }

        // GET: InventarioController/Create
        public ActionResult Create()
        {

            return View();
        }

        // POST: InventarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.Inventario item)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                item.ModificadoPor = nombreDeUsuario;
                
                ElAdministrador.Agregue(item);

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
