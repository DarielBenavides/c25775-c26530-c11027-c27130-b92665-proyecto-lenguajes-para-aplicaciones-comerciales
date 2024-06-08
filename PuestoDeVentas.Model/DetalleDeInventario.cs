namespace PuestoDeVentas.Model
{
    public class DetalleDeInventario
    {
        public Inventario Item { get; set; }
        public List<Model.HistoricoInventario> Historico { get; set; }
    }
}
