using SistemaDocumentos.Product;

namespace SistemaDocumentos.Factory
{
    public abstract class DocumentoCreator
    {
        public abstract Documento CriarDocDocx();
        public abstract Documento CriarDocPdf();
        public abstract Documento CriarDocXml();

    }
}
