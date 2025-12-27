using SistemaDocumentos.Enum;

namespace SistemaDocumentos.Product
{
    public class DocXml : Documento
    {
        public DocXml() 
        {
            TipoDocumento = EDocumento.Xml;
        }
        public override void criar()
        {
            Console.WriteLine("Documento XML criado");
        }
    }
}
