using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace PuestoDeVentas.UI.Controllers
{
    public class AjusteDeInventarioController : Controller
    {//
        private readonly BL.IAdministradorDeInventarios ElAdministrador;


        public AjusteDeInventarioController(PuestoDeVentas.BL.IAdministradorDeInventarios administrador)
        {
            ElAdministrador = administrador;
        }


        // GET: AjusteDeInventarioController
        public ActionResult Index(String nombre)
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
//
        // GET: AjusteDeInventarioController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AjusteDeInventarioController/Create
        public ActionResult Create(int id)
        {
            Model.Inventario inventario = ElAdministrador.ObtenerItemPorId(id);
            Model.AjusteDeInventarios ajuste= new Model.AjusteDeInventarios();
            
            ajuste.laCantidadActual = inventario.laCantidadDelItem;
            ajuste.Id_Inventario = inventario.Id;

            return View(ajuste);
        }

        // POST: AjusteDeInventarioController/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.AjusteDeInventarios item)
        {
            try
            {
                if (ElAdministrador.SePuedeAjustar(item))
                {
                    string nombreDeUsuario = HttpContext.Session.GetString("Username");
                    item.UserId = nombreDeUsuario;


                    ElAdministrador.AgregueUnAjuste(item);

                    return RedirectToAction(nameof(Index));

                }
                else
                {
                  
                    TempData["ErrorMessage"] = "No hay suficiente inventario";
                }
                return RedirectToAction(nameof(Create));

            }
            catch (Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;

                return View();
            }
        }

        // GET: AjusteDeInventarioController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AjusteDeInventarioController/Edit/5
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

        // GET: AjusteDeInventarioController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AjusteDeInventarioController/Delete/5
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
