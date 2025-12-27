
using SistemaDocumentos.Factory;

var doc = new DocumentoFactory().CriarDocDocx();
doc.criar();
doc.ExibirDocumento();
doc = new DocumentoFactory().CriarDocPdf();
doc.criar();
doc.ExibirDocumento();
doc = new DocumentoFactory().CriarDocXml();
doc.ExibirDocumento();
doc.criar();
