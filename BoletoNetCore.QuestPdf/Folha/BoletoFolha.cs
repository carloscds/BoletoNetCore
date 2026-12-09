using System.Reflection;
using Microsoft.Extensions.FileProviders;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BoletoNetCore.QuestPdf
{
    internal class BoletoFolha : IDocument
    {
        private Boletos listaBoletos;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.MarginHorizontal(19);
                page.MarginVertical(19);
                page.Content().Element(this.ComposeContent);
            });
        }

        private byte[] ObterLogoBanco(IBanco banco)
        {
            var embeddedProvider = new EmbeddedFileProvider(Assembly.GetExecutingAssembly());
            using (var reader = embeddedProvider.GetFileInfo($"logos/{banco.Codigo.ToString("000")}.bmp").CreateReadStream())
            {
                var logo = new byte[reader.Length];
                reader.Read(logo, 0, (int)reader.Length);
                return logo;
            }
        }

        private void ComposeContent(IContainer container)
        {
            container.Stack(stack =>
            {
                byte[] logo = null;
                int codBanco = 0;
                var primeiro = true;

                foreach (var bol in this.listaBoletos)
                {
                    if (logo == null || codBanco != bol.Banco.Codigo)
                    {
                        codBanco = bol.Banco.Codigo;
                        logo = this.ObterLogoBanco(bol.Banco);
                    }

                    if (!primeiro)
                        stack.Item().PageBreak();

                    primeiro = false;

                    stack.Item().AlignCenter().Text("Instruções de Impressão", FolhaLayout.Titulo);
                    stack.Item().AlignCenter().Text("Imprimir em impressora jato de tinta (ink jet) ou laser em qualidade normal. (Não use modo econômico).", FolhaLayout.Texto);
                    stack.Item().AlignCenter().Text("Utilize folha A4 (210 x 297 mm) ou Carta (216 x 279 mm) - Corte na linha indicada", FolhaLayout.Texto);
                    stack.Item().PaddingTop(20).PaddingBottom(8).Element(FolhaLayout.LinhaPontilhada);
                    stack.Item().Component(new ReciboPagador(bol, logo));
                    stack.Item().Height(20);
                    stack.Item().Component(new FichaCompensacao(bol, logo));
                }
            });
        }

        public DocumentMetadata GetMetadata()
        {
            return DocumentMetadata.Default;
        }

        public byte[] BoletoPdf(Boletos listaBoletos)
        {
            this.listaBoletos = listaBoletos;
            return this.GeneratePdf();
        }
    }
}
