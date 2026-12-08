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
                page.MarginHorizontal(25);
                page.MarginVertical(25);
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

                    stack.Item().Component(new ReciboPagador(bol, logo));
                    stack.Item().PaddingVertical(20).AlignRight().Text("Corte aqui", BoletoPdfConstants.LabelStyle);
                    stack.Item().ExtendHorizontal().BorderHorizontal(BoletoPdfConstants.BorderSize);
                    stack.Item().Height(20).ExtendHorizontal();
                    stack.Item().Component(new ConteudoBoleto(bol, logo));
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
