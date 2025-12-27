using SistemaDocumentos.Enum;

namespace SistemaDocumentos.Product
{
    public abstract class Documento
    {
        protected string NomeDocumento { get; set; } = "Novo Documento";
        protected EDocumento TipoDocumento { get; set; } = 0;
        protected DateTime CriadoEm { get; private set; } = DateTime.Now;
        public abstract void criar();
        public void ExibirDocumento()
        {
            Console.WriteLine(
                $"Nome do Documento: {NomeDocumento}\n" +
                $"Tipo do Documento: {TipoDocumento}\n" +
                $"Criado em: {CriadoEm}");
        }
    
    }
}
