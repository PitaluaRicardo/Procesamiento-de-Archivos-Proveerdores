using EL.Modelos;

namespace EL.Interfaces
{
    public interface IProcesador_documentos
    {
        Task<Resultado_procesamientoEL> ProcesarAsync(
            Documento_entradaEL documento);
    }
}
