using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.BL;
using PuestoDeVentas.Model;
using System.Collections.Generic;

namespace PuestoDeVentas.UI.Controllers
{
    public class VentasController : Controller
    {
        private readonly IAdministradorDeVentas ElAdministrador;
        private readonly IAdministradorDeInventarios ElAdministradorInventario;
        // GET: HistoricoVentasController
        public VentasController(PuestoDeVentas.BL.IAdministradorDeVentas administrador, PuestoDeVentas.BL.IAdministradorDeInventarios administradorInventario)
        {
            ElAdministrador = administrador;
            ElAdministradorInventario = administradorInventario;
        }
        public ActionResult Index()
        {
            List<Model.Inventario> lista = ElAdministradorInventario.ObtengaElInventario();

            return View(lista);
        }
        public ActionResult ListaVentas()
        {
            List<Model.Ventas> lista = ElAdministrador.ObtengaLaListaTotalDeVentas();

            return View(lista);
        }
        public ActionResult ListaItemAgregados()
        {
            int id = (int)HttpContext.Session.GetInt32("NuevoIdVenta");
            List<Model.DetallesVenta> lista = ElAdministrador.ObtenerListaDeItemDeUnaVenta(id);
            return View(lista);
        }
        // GET: VentasController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        public ActionResult Agregar(int id)
        {
            var inventario = ElAdministradorInventario.ObtenerItemPorId(id);
            var venta = ElAdministrador.ObtenerLaVenta((int)HttpContext.Session.GetInt32("NuevoIdVenta"));

            if (inventario == null || venta == null)
            {
                TempData["ErrorMessage"] = "Error al obtener los detalles de inventario o venta.";
                return RedirectToAction(nameof(Index));
            }

            var detalleVenta = new Model.DetallesVenta
            {
                Id_Inventario = inventario.Id,
                Id_Venta = venta.Id_Ventas
            };

            return View(detalleVenta);
        }

        // POST: VentasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Agregar(Model.DetallesVenta item)
        {
            try
            {
                var inventario = ElAdministradorInventario.ObtenerItemPorId(item.Id_Inventario);
                var venta = ElAdministrador.ObtenerLaVenta((int)HttpContext.Session.GetInt32("NuevoIdVenta"));

                if (inventario == null || venta == null)
                {
                    TempData["ErrorMessage"] = "Error al obtener los detalles de inventario o venta.";
                    return View(item);
                }

                if (item.Cantidad > inventario.laCantidadDelItem)
                {
                    TempData["ErrorMessage"] = "La cantidad solicitada excede el inventario disponible.";
                    return View(item);
                }

                
                item.Id = 0;
                item.Id_Venta = venta.Id_Ventas;
                item.Precio = inventario.Precio;
                item.Monto = item.Cantidad * item.Precio;

          
                inventario.laCantidadDelItem -= item.Cantidad;

                ElAdministrador.ApregarElItemAVenta(item);
                ElAdministradorInventario.ActualizarInventario(inventario);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(item);
            }
        }
        // GET: VentasController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: VentasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.Ventas venta)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                ElAdministrador.RegistraVenta(venta, nombreDeUsuario);
                int nuevoIdVenta = venta.Id_Ventas;
                HttpContext.Session.SetInt32("NuevoIdVenta", nuevoIdVenta);

             
                if (ElAdministrador.ObtenLaCajaDelUsuario(nombreDeUsuario) != null)
                {
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction(nameof(Create));
            }
            catch (Exception ex)
            {
                
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

        // GET: VentasController/Edit/5
        public ActionResult Edit()
        {
                
            int id = (int)HttpContext.Session.GetInt32("NuevoIdVenta");
            Model.Ventas venta=  ElAdministrador.ObtenerVentaPorId(id);
            return View(venta);
        }

        // POST: VentasController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Model.Ventas venta)
        {
            try
            {
                int id = (int)HttpContext.Session.GetInt32("NuevoIdVenta");
                ElAdministrador.TerminarVenta(venta,id);
                return RedirectToAction(nameof(Create));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            var detalleVenta = ElAdministrador.ObtenerDetalleVentaPorId(id);
            if (detalleVenta == null)
            {
                TempData["ErrorMessage"] = "No se pudo encontrar el ítem para eliminar.";
                return RedirectToAction(nameof(ListaItemAgregados));
            }

            return View(detalleVenta);
        }

        // POST: VentasController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var detalleVenta = ElAdministrador.ObtenerDetalleVentaPorId(id);
                if (detalleVenta == null)
                {
                    TempData["ErrorMessage"] = "No se pudo encontrar el ítem para eliminar.";
                    return RedirectToAction(nameof(ListaItemAgregados));
                }

                
                var inventario = ElAdministradorInventario.ObtenerItemPorId(detalleVenta.Id_Inventario);
                if (inventario != null)
                {
                    inventario.laCantidadDelItem += detalleVenta.Cantidad;
                    ElAdministradorInventario.ActualizarInventario(inventario);
                }

                ElAdministrador.EliminarItemDeVenta(id);

                return RedirectToAction(nameof(ListaItemAgregados));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(ListaItemAgregados));
            }
        }

    }
}
