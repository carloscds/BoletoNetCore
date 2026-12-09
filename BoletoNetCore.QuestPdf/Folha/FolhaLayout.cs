using System;
using System.Globalization;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace BoletoNetCore.QuestPdf
{
    internal static class FolhaLayout
    {
        public const float ColunaValores = 157;
        public static TextStyle Rotulo => BoletoPdfConstants.LabelStyle;
        public static TextStyle Valor => BoletoPdfConstants.NormalFieldStyle;
        public static TextStyle Destaque => BoletoPdfConstants.BoldFieldStyle;
        public static TextStyle Texto => BoletoPdfConstants.NormalFieldStyle;
        public static TextStyle Titulo => BoletoPdfConstants.SubTitleStyle;
        public static TextStyle LinhaDigitavel => TextStyle.Default.FontType("Arial").Size(10.5f).Bold();
        public static TextStyle CodigoBanco => BoletoPdfConstants.CodBancoStyle;

        public static void Campo(IContainer container, string rotulo, string valor, bool alinharDireita = false, bool negrito = false)
        {
            container.MinHeight(18).PaddingHorizontal(2).PaddingBottom(1).Stack(stack =>
            {
                stack.Item().Text(rotulo, Rotulo);

                if (alinharDireita)
                    stack.Item().AlignRight().Text(string.IsNullOrEmpty(valor) ? " " : valor, negrito ? Destaque : Valor);
                else
                    stack.Item().Text(string.IsNullOrEmpty(valor) ? " " : valor, negrito ? Destaque : Valor);
            });
        }

        public static void Linhas(IContainer container, string texto)
        {
            var linhas = (texto ?? "").Replace("\r", "").Trim('\n').Split('\n');

            container.PaddingTop(3).PaddingBottom(4).Stack(stack =>
            {
                stack.Spacing(1.5f);

                foreach (var linha in linhas)
                    if (string.IsNullOrWhiteSpace(linha))
                        stack.Item().Height(6);
                    else
                        stack.Item().Text(linha, Valor);
            });
        }

        public static string Moeda(decimal valor) => valor.ToString("R$ #,##0.00", CultureInfo.GetCultureInfo("pt-BR"));

        public static string[] Pagador(Boleto boleto)
        {
            var pagador = boleto.Pagador;
            var endereco = pagador.Endereco;
            var documento = string.IsNullOrEmpty(pagador.CPFCNPJ) ? "" : $" {(pagador.CPFCNPJ.IsCnpj() ? "CNPJ" : "CPF")}: {pagador.CPFCNPJ.MascararCpfCnpj()}";
            var logradouro = string.Join(", ", new[] { endereco.LogradouroEndereco, endereco.LogradouroNumero, endereco.LogradouroComplemento }.Where(t => !string.IsNullOrWhiteSpace(t)));
            var cidade = string.Join(" - ", new[] { endereco.Bairro, string.IsNullOrWhiteSpace(endereco.Cidade) ? "" : $"{endereco.Cidade}/{endereco.UF}", string.IsNullOrWhiteSpace(endereco.CEP) ? "" : $"CEP: {endereco.CEP.FormatarCep()}" }.Where(t => !string.IsNullOrWhiteSpace(t)));

            return new[] { $"{pagador.Nome}{documento}", logradouro, cidade };
        }

        public static void Cabecalho(IContainer container, Boleto boleto, byte[] logo)
        {
            container.BorderBottom(BoletoPdfConstants.BorderSize).Row(row =>
            {
                row.ConstantColumn(112).PaddingBottom(2).Height(20).AlignLeft().AlignBottom().Image(logo, ImageScaling.FitArea);
                row.ConstantColumn(56).PaddingTop(4).BorderLeft(1).BorderRight(1).AlignBottom().AlignCenter().Text($"{boleto.Banco.Codigo:000}-{boleto.Banco.Digito}", CodigoBanco);
                row.RelativeColumn().AlignRight().AlignBottom().Text(boleto.CodigoBarra.LinhaDigitavel, LinhaDigitavel);
            });
        }

        public static void LinhaPontilhada(IContainer container)
        {
            container.Height(1).Canvas((canvas, size) =>
            {
                using (var efeito = SKPathEffect.CreateDash(new[] { 3f, 2f }, 0))
                using (var pincel = new SKPaint { Color = SKColors.Black, StrokeWidth = 0.6f, PathEffect = efeito })
                    canvas.DrawLine(0, 0.5f, size.Width, 0.5f, pincel);
            });
        }

        public static void Corte(IContainer container)
        {
            container.Stack(stack =>
            {
                stack.Item().AlignRight().Text("Corte na linha pontilhada", Rotulo);
                stack.Item().Element(LinhaPontilhada);
            });
        }
    }
}
