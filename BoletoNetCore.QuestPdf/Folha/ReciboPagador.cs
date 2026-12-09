using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BoletoNetCore.QuestPdf
{
    internal class ReciboPagador : IComponent
    {
        private Boleto boleto;
        private byte[] logo;

        public ReciboPagador(Boleto boleto, byte[] logo)
        {
            this.boleto = boleto;
            this.logo = logo;
        }

        public void Compose(IContainer container)
        {
            var beneficiario = this.boleto.Banco.Beneficiario;
            var borda = BoletoPdfConstants.BorderSize;

            container.Stack(stack =>
            {
                stack.Item().AlignRight().PaddingBottom(4).Text("Recibo do Pagador", FolhaLayout.Titulo);

                stack.Item().Element(c => FolhaLayout.Cabecalho(c, this.boleto, this.logo));

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Beneficiário", beneficiario.Nome));
                    row.ConstantColumn(115).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Agência / Código do Beneficiário", beneficiario.CodigoFormatado));
                    row.ConstantColumn(35).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Espécie", this.boleto.EspecieMoeda));
                    row.ConstantColumn(40).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Quantidade", ""));
                    row.ConstantColumn(117).Element(c => FolhaLayout.Campo(c, "Carteira / Nosso número", this.boleto.NossoNumeroFormatado, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.ConstantColumn(160).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Número do documento", this.boleto.NumeroDocumento));
                    row.ConstantColumn(122).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "CPF/CNPJ", beneficiario.CPFCNPJ));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Vencimento", this.boleto.DataVencimento.ToDateStr(), false, true));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "Valor documento", FolhaLayout.Moeda(this.boleto.ValorTitulo), true, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "(-) Desconto / Abatimentos", ""));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "(-) Outras deduções", ""));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "(+) Mora / Multa", ""));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "(+) Outros acréscimos", ""));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "(=) Valor cobrado", "", true));
                });

                stack.Item().BorderBottom(borda).PaddingHorizontal(2).PaddingBottom(4).Stack(pagador =>
                {
                    pagador.Spacing(1.5f);
                    pagador.Item().PaddingBottom(1.5f).Text("Pagador", FolhaLayout.Rotulo);
                    foreach (var linha in FolhaLayout.Pagador(this.boleto))
                        pagador.Item().Text(string.IsNullOrEmpty(linha) ? " " : linha, FolhaLayout.Valor);
                });

                stack.Item().MinHeight(80).PaddingHorizontal(2).Row(row =>
                {
                    row.RelativeColumn().Stack(instrucoes =>
                    {
                        instrucoes.Item().Text("Instruções", FolhaLayout.Rotulo);
                        instrucoes.Item().Element(c => FolhaLayout.Linhas(c, this.boleto.MensagemInstrucoesCaixaFormatado));
                    });
                    row.ConstantColumn(FolhaLayout.ColunaValores).AlignRight().Text("Autenticação mecânica", FolhaLayout.Rotulo);
                });

                stack.Item().PaddingTop(4).Element(FolhaLayout.Corte);
            });
        }
    }
}
