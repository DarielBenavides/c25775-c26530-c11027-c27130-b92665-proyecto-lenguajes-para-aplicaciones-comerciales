using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.BL;
using PuestoDeVentas.Model;

namespace PuestoDeVentas.UI.Controllers
{
    public class VentasController : Controller
    {
        private readonly IAdministradorDeVentas _administradorDeVentas;

        public VentasController(IAdministradorDeVentas administradorDeVentas)
        {
            _administradorDeVentas = administradorDeVentas;
        }

        [HttpPost]
        public IActionResult RegistrarVenta(string nombreCliente, List<Tuple<int, int>> items)
        {
            try
            {
                int usuarioId = _administradorDeVentas.ObtenerUsuarioLogueado();
                int aperturaCajaId = _administradorDeVentas.ObtenerAperturaCaja();

                _administradorDeVentas.RegistrarVenta(nombreCliente, usuarioId, aperturaCajaId, items);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return View("Error", new { message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult EliminarItemDeVenta(int ventaId, int inventarioId)
        {
            try
            {
                _administradorDeVentas.EliminarItemDeVenta(ventaId, inventarioId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return View("Error", new { message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult AplicarDescuento(int ventaId, int porcentajeDescuento)
        {
            try
            {
                _administradorDeVentas.AplicarDescuento(ventaId, porcentajeDescuento);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return View("Error", new { message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult TerminarVenta(int ventaId, TipoPago tipoPago)
        {
            try
            {
                _administradorDeVentas.TerminarVenta(ventaId, tipoPago);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return View("Error", new { message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string nombreCliente, List<Tuple<int, int>> items)
        {
            try
            {
                int usuarioId = _administradorDeVentas.ObtenerUsuarioLogueado(); 
                int aperturaCajaId = _administradorDeVentas.ObtenerAperturaCaja(); 

                _administradorDeVentas.RegistrarVenta(nombreCliente, usuarioId, aperturaCajaId, items);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return View();
            }
        }

    }
}
