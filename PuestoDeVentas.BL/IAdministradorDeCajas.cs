using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public interface IAdministradorDeCajas
    {
        void AbreLaCaja(Model.AperturasCaja caja);
        Model.AperturasCaja ObtenerCajaPorId(int id);
        void CerrarCaja(Model.AperturasCaja caja);
        List<Model.AperturasCaja> ObtengaLaListaDeCajasAbiertas(string username);
        bool ElUsuarioTieneUnaCajaAbierta(string userId);
    }
}
