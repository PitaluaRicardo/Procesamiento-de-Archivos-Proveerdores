namespace EL.Modelos
{
    public class Resultado_procesamientoEL
    {
        public bool Exito { get; set; }

        public string Nom_doc { get; set; } = string.Empty;

        public string? Mensaje { get; set; }

        public string? Cod_err { get; set; }
    }
}
