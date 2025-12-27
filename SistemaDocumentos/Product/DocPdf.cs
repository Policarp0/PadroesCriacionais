using SistemaDocumentos.Enum;

namespace SistemaDocumentos.Product
{
    public class DocPdf : Documento
    {
        public DocPdf() 
        {
            TipoDocumento = EDocumento.Pdf;
        }
        public override void criar()
        {
            Console.WriteLine("Documento PDF criado");
        }
    }
}
