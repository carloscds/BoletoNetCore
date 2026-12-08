using System;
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
            var pagador = this.boleto.Pagador;

            container.Stack(stack =>
            {
                stack.Item().BorderBottom(BoletoPdfConstants.BorderSize).Row(row =>
                {
                    row.ConstantColumn(75).Height(20).BorderRight(BoletoPdfConstants.BorderSize).AlignLeft().AlignBottom().Image(this.logo, ImageScaling.FitArea);
                    row.ConstantColumn(55).BorderRight(BoletoPdfConstants.BorderSize).AlignBottom().AlignCenter().Text($"{this.boleto.Banco.Codigo.ToString("000")}-{this.boleto.Banco.Digito}", BoletoPdfConstants.CodBancoStyle);
                    row.RelativeColumn().AlignRight().AlignBottom().Text("Recibo do Pagador", BoletoPdfConstants.TitleStyle);
                });

                stack.Item().BorderBottom(BoletoPdfConstants.BorderSize).Row(row =>
                {
                    row.RelativeColumn().BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Beneficiário", $"{beneficiario.Nome} - {(beneficiario.CPFCNPJ.IsCnpj() ? "CNPJ" : "CPF")}: {beneficiario.CPFCNPJ.MascararCpfCnpj()}", BoletoPdfConstants.NormalFieldStyle, false));
                    row.ConstantColumn(120).BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Agência / Código Beneficiário", beneficiario.CodigoFormatado, BoletoPdfConstants.NormalFieldStyle, true));
                    row.ConstantColumn(100).Element(c => Campo(c, "Vencimento", this.boleto.DataVencimento.ToDateStr(), BoletoPdfConstants.BoldFieldStyle, true));
                });

                stack.Item().BorderBottom(BoletoPdfConstants.BorderSize).Row(row =>
                {
                    row.RelativeColumn().BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Pagador", $"{pagador.Nome} - {(pagador.CPFCNPJ.IsCnpj() ? "CNPJ" : "CPF")}: {pagador.CPFCNPJ.MascararCpfCnpj()}", BoletoPdfConstants.NormalFieldStyle, false));
                    row.ConstantColumn(120).BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Nosso Número", this.boleto.NossoNumeroFormatado, BoletoPdfConstants.NormalFieldStyle, true));
                    row.ConstantColumn(100).Element(c => Campo(c, "(=) Valor do Documento", this.boleto.ValorTitulo.FormatarMoeda(), BoletoPdfConstants.BoldFieldStyle, true));
                });

                stack.Item().BorderBottom(BoletoPdfConstants.BorderSize).Row(row =>
                {
                    row.RelativeColumn().BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Data do Documento", this.boleto.DataEmissao.ToDateStr(), BoletoPdfConstants.NormalFieldStyle, false));
                    row.RelativeColumn().BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Número do Documento", this.boleto.NumeroDocumento, BoletoPdfConstants.NormalFieldStyle, false));
                    row.RelativeColumn(0.5f).BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Espécie Doc.", $"{this.boleto.EspecieDocumento}", BoletoPdfConstants.NormalFieldStyle, false));
                    row.RelativeColumn(0.5f).BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "Carteira", this.boleto.Banco.Beneficiario.ContaBancaria.CarteiraComVariacaoPadrao, BoletoPdfConstants.NormalFieldStyle, false));
                    row.ConstantColumn(120).BorderRight(BoletoPdfConstants.BorderSize).Element(c => Campo(c, "(-) Desconto / Abatimento", "", BoletoPdfConstants.NormalFieldStyle, true));
                    row.ConstantColumn(100).Element(c => Campo(c, "(=) Valor Cobrado", "", BoletoPdfConstants.NormalFieldStyle, true));
                });

                stack.Item().BorderBottom(BoletoPdfConstants.BorderSize).MinHeight(60).Element(c => Campo(c, "Instruções (Texto de responsabilidade do beneficiário)", this.boleto.MensagemInstrucoesCaixaFormatado, BoletoPdfConstants.NormalFieldStyle, false));

                stack.Item().AlignRight().Text("Autenticação Mecânica", BoletoPdfConstants.LabelStyle);
            });
        }

        private static void Campo(IContainer container, string rotulo, string valor, TextStyle estilo, bool alinharDireita)
        {
            container.PaddingHorizontal(2).Stack(stack =>
            {
                stack.Item().Text(rotulo, BoletoPdfConstants.LabelStyle);

                if (alinharDireita)
                    stack.Item().AlignRight().Text(valor ?? "", estilo);
                else
                    stack.Item().Text(valor ?? "", estilo);
            });
        }
    }
}
