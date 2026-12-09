using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BoletoNetCore.QuestPdf
{
    internal class FichaCompensacao : IComponent
    {
        private Boleto boleto;
        private byte[] logo;

        public FichaCompensacao(Boleto boleto, byte[] logo)
        {
            this.boleto = boleto;
            this.logo = logo;
        }

        public void Compose(IContainer container)
        {
            var beneficiario = this.boleto.Banco.Beneficiario;
            var conta = beneficiario.ContaBancaria;
            var borda = BoletoPdfConstants.BorderSize;
            var avalista = this.boleto.Avalista?.Nome;
            var pagador = FolhaLayout.Pagador(this.boleto);

            container.Stack(stack =>
            {
                stack.Item().Element(c => FolhaLayout.Cabecalho(c, this.boleto, this.logo));

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Local de pagamento", conta.LocalPagamento));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "Vencimento", this.boleto.DataVencimento.ToDateStr(), true, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Beneficiário", beneficiario.Nome));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "Agência / Código do Beneficiário", beneficiario.CodigoFormatado, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.ConstantColumn(99).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Data do documento", this.boleto.DataEmissao.ToDateStr()));
                    row.ConstantColumn(144).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Nº documento", this.boleto.NumeroDocumento));
                    row.ConstantColumn(58).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Espécie doc.", $"{this.boleto.EspecieDocumento}"));
                    row.ConstantColumn(35).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Aceite", this.boleto.Aceite));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Data processamento", this.boleto.DataProcessamento.ToDateStr()));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "Carteira / Nosso número", this.boleto.NossoNumeroFormatado, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.ConstantColumn(99).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Uso do banco", ""));
                    row.ConstantColumn(74).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Carteira", conta.CarteiraPadrao));
                    row.ConstantColumn(51).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Espécie", this.boleto.EspecieMoeda));
                    row.ConstantColumn(99).BorderRight(borda).Element(c => FolhaLayout.Campo(c, "Quantidade", ""));
                    row.RelativeColumn().BorderRight(borda).Element(c => FolhaLayout.Campo(c, "(x) Valor", ""));
                    row.ConstantColumn(FolhaLayout.ColunaValores).Element(c => FolhaLayout.Campo(c, "(=) Valor documento", FolhaLayout.Moeda(this.boleto.ValorTitulo), true, true));
                });

                stack.Item().BorderBottom(borda).Row(row =>
                {
                    row.RelativeColumn().BorderRight(borda).PaddingHorizontal(2).PaddingBottom(2).Stack(instrucoes =>
                    {
                        instrucoes.Item().Text("Instruções (Texto de responsabilidade do beneficiário)", FolhaLayout.Rotulo);
                        instrucoes.Item().Element(c => FolhaLayout.Linhas(c, this.boleto.MensagemInstrucoesCaixaFormatado));
                    });

                    row.ConstantColumn(FolhaLayout.ColunaValores).Stack(valores =>
                    {
                        valores.Item().BorderBottom(borda).Height(19).Element(c => FolhaLayout.Campo(c, "(-) Desconto / Abatimentos", ""));
                        valores.Item().BorderBottom(borda).Height(19).Element(c => FolhaLayout.Campo(c, "(-) Outras deduções", ""));
                        valores.Item().BorderBottom(borda).Height(22).PaddingHorizontal(2).Stack(s =>
                        {
                            s.Item().Text("(+) Mora / Multa", FolhaLayout.Rotulo);
                            s.Item().Text("(+) Outros acréscimos", FolhaLayout.Rotulo);
                        });
                        valores.Item().Height(19).Element(c => FolhaLayout.Campo(c, "(=) Valor cobrado", ""));
                    });
                });

                stack.Item().BorderBottom(borda).PaddingHorizontal(2).Stack(dados =>
                {
                    dados.Spacing(1.5f);
                    dados.Item().PaddingBottom(1.5f).Text("Pagador", FolhaLayout.Rotulo);
                    dados.Item().Text(string.IsNullOrEmpty(pagador[0]) ? " " : pagador[0], FolhaLayout.Valor);
                    dados.Item().Text(string.IsNullOrEmpty(pagador[1]) ? " " : pagador[1], FolhaLayout.Valor);
                    dados.Item().Row(row =>
                    {
                        row.ConstantColumn(292).PaddingBottom(4).Text(string.IsNullOrEmpty(pagador[2]) ? " " : pagador[2], FolhaLayout.Valor);
                        row.RelativeColumn().BorderLeft(borda).PaddingLeft(2).AlignBottom().PaddingBottom(1).Text("Cód. baixa", FolhaLayout.Rotulo);
                    });
                });

                stack.Item().Row(row =>
                {
                    row.RelativeColumn().PaddingHorizontal(2).Text($"Beneficiário Final: {(string.IsNullOrWhiteSpace(avalista) ? "-" : avalista)}", FolhaLayout.Rotulo);
                    row.ConstantColumn(80).AlignRight().AlignBottom().Text("Autenticação mecânica - ", FolhaLayout.Rotulo);
                    row.ConstantColumn(95).AlignRight().Text("Ficha de Compensação", FolhaLayout.Titulo);
                });

                stack.Item().PaddingTop(2).AlignLeft().Width(292).Image(this.boleto.CodigoBarra.CodigoDeBarras.GerarCodBarrasInterleaved2of5(40), ImageScaling.FitWidth);

                stack.Item().PaddingTop(4).Element(FolhaLayout.Corte);
            });
        }
    }
}
