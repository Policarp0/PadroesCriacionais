using SistemaDocumentos.Product;

namespace SistemaDocumentos.Factory
{
    public class DocumentoFactory : DocumentoCreator
    {
        public override Documento CriarDocDocx()
        {
            return new DocDocx();
        }
        public override Documento CriarDocPdf()
        {
            return new DocPdf();
        } public override Documento CriarDocXml()
        {
            return new DocXml();
        }
    }
}
