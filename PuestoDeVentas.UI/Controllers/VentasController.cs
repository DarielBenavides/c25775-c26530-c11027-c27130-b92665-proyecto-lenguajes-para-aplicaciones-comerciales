using Microsoft.AspNetCore.Authorization;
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
                Id_Venta = venta.IdVentas
            };

            return View(detalleVenta);
        }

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

                if (item.Cantidad > inventario.CantidadDelItem)
                {
                    TempData["ErrorMessage"] = "La cantidad solicitada excede el inventario disponible.";
                    return View(item);
                }

                
                item.Id = 0;
                item.Id_Venta = venta.IdVentas;
                item.Precio = inventario.Precio;
                item.Monto = item.Cantidad * item.Precio;

          
                inventario.CantidadDelItem -= item.Cantidad;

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
        public ActionResult Create()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.Ventas venta)
        {
            try
            {
                string nombreDeUsuario = HttpContext.Session.GetString("Username");
                int? idCaja = HttpContext.Session.GetInt32("IdCaja");

                if (!idCaja.HasValue)
                {
                    TempData["ErrorMessage"] = "No tiene una caja abierta.";
                    return View(venta);
                }

                ElAdministrador.RegistraVenta(venta, idCaja.Value);

                int nuevoIdVenta = venta.IdVentas;
                HttpContext.Session.SetInt32("NuevoIdVenta", nuevoIdVenta);

                if (ElAdministrador.ObtenLaCajaDelUsuarioPorIdCaja(idCaja.Value) != null)
                {
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction(nameof(Create));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(venta);
            }
        }

        public ActionResult Edit()
        {
                
            int id = (int)HttpContext.Session.GetInt32("NuevoIdVenta");
            Model.Ventas venta=  ElAdministrador.ObtenerVentaPorId(id);
            return View(venta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Model.Ventas venta)
        {
            try
            {
                int id = (int)HttpContext.Session.GetInt32("NuevoIdVenta");
                int idCaja = (int)HttpContext.Session.GetInt32("IdCaja");

                var cajaAModificar = ElAdministrador.ObtenLaCajaDelUsuarioPorIdCaja(idCaja);

                if (cajaAModificar == null)
                {
                    TempData["ErrorMessage"] = "La caja no existe o no está abierta.";
                    return View(venta);
                }
               

                ElAdministrador.TerminarVenta(venta, id);
                ElAdministrador.ActualizarCaja(cajaAModificar, id);

                return RedirectToAction(nameof(Create));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(venta);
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
                    inventario.CantidadDelItem += detalleVenta.Cantidad;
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
