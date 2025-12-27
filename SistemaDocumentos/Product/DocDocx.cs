using SistemaDocumentos.Enum;

namespace SistemaDocumentos.Product
{
    public class DocDocx : Documento
    {
        public DocDocx()
        {
            TipoDocumento = EDocumento.Docx;
        }
        public override void criar()
        {
            Console.WriteLine("Documento DOCX criado");
        }
    }
}
