using System;
using System.Collections.Generic;
using System.Text;

namespace EL.Modelos
{
    public class Documento_entradaEL
    {
        public byte[] Documento { get; set; } = Array.Empty<byte>();

        public string Nom_doc { get; set; } = string.Empty;

        public byte[] Xml { get; set; } = Array.Empty<byte>();

        public string Nom_xml { get; set; } = string.Empty;

        public string? Proveedor { get; set; }

        public string? Aduana { get; set; }
    }
}
