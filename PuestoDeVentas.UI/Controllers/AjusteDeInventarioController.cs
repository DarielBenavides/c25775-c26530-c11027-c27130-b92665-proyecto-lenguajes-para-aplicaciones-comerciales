using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.Model;
using System;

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
        
        public ActionResult Index(String nombre)
        {
            List<Model.Inventario> lista = ElAdministrador.ObtengaElInventario();
            bool filtroRealizado = !string.IsNullOrEmpty(nombre);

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

        public ActionResult Details(int id)
        {
            Model.AjusteDeInventarios elAjuste = ElAdministrador.ObtenerAjustePorId(id);
            return View(elAjuste);
        }

        [Authorize]
        public ActionResult Create(int id)
        {
            Model.Inventario inventario = ElAdministrador.ObtenerItemPorId(id);
            Model.AjusteDeInventarios ajuste= new Model.AjusteDeInventarios();
            
            ajuste.CantidadActual = inventario.CantidadDelItem;
            ajuste.Id_Inventario = inventario.Id;

            return View(ajuste);
        }

        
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

        [Authorize]
        public ActionResult HistorialDeAjustes(int id)
        {
            List<Model.AjusteDeInventarios> historial = ElAdministrador.ObtengaElHistorialDeAjustes(id);

            return View(historial);
        }


    }
}
