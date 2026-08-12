using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IFactura
    {
        string Serie { get; }
        string Folio { get; }
        string Cliente { get; }
        DateTime? Fecha_factura { get; }
        string UUID { get; }
        string Referencia { get; }
        string Importador { get; }
        int Estado { get; }
        int Aduana { get; }
        int Patente { get; }
        string RFC { get; }

        public string? Pedimento { get; set; }
        public string? Contenedor { get; set; }
        public (string, string)? GuiasMH { get; set; }
    }



}
