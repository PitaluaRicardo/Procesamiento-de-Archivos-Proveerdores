using BLL.Interfaces;
using EL.Modelos;

namespace BLL.Services.Extractores
{
    public class Extractor_factura : IExtractor_factura
    {
        public IFactura Extraer(string texto)
        {
            var factura = new FacturaEL();
            return factura;
        }
    }
}
