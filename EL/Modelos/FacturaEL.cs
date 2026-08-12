using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EL.Modelos
{
    public class FacturaEL : IFactura
    {
        public string Serie { get; set; } = string.Empty;

        public string Folio { get; set; } = string.Empty;

        public string Cliente { get; set; } = string.Empty;

        public DateTime? Fecha_factura { get; set; }

        public string UUID { get; set; } = string.Empty;

        public string Referencia { get; set; } = string.Empty;

        public string Importador { get; set; } = string.Empty;

        public int Estado { get; set; }

        public int Aduana { get; set; }

        public int Patente { get; set; }

        public string RFC { get; set; } = string.Empty;

        public string? Pedimento { get; set; }
        public string? Contenedor { get; set; }
        public (string, string)? GuiasMH { get; set; }
    }
}
