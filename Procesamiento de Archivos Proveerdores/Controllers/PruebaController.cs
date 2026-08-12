using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Procesamiento_de_Archivos_Proveedores.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PruebaController : ControllerBase
    {
        private readonly IExtractor_factura _extractor;

        public PruebaController(IExtractor_factura extractor)
        {
            _extractor = extractor;
        }

        [HttpGet]
        public IActionResult Prueba()
        {
            string texto = "Factura de prueba";

            var factura = _extractor.Extraer(texto);

            return Ok(factura);
        }
    }
}