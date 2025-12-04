using System;
using System.Text.RegularExpressions;

namespace BC.Pagamentos
{
    public class DadosCartao
    {
        public string NumeroMascarado { get; private set; }
        public string NomeTitular { get; private set; }
        public int MesValidade { get; private set; }
        public int AnoValidade { get; private set; }

        private DadosCartao() 
        {
            NumeroMascarado = string.Empty;
            NomeTitular = string.Empty;
        }

        public DadosCartao(string numeroCartao, string nomeTitular, int mesValidade, int anoValidade)
        {
            if (string.IsNullOrWhiteSpace(numeroCartao))
                throw new ArgumentException("Número do cartão é obrigatório.", nameof(numeroCartao));

            if (string.IsNullOrWhiteSpace(nomeTitular))
                throw new ArgumentException("Nome do titular é obrigatório.", nameof(nomeTitular));

            if (!ValidarNumeroCartao(numeroCartao))
                throw new ArgumentException("Número do cartão inválido.", nameof(numeroCartao));

            if (mesValidade < 1 || mesValidade > 12)
                throw new ArgumentException("Mês de validade deve estar entre 1 e 12.", nameof(mesValidade));

            if (anoValidade < DateTime.Now.Year)
                throw new ArgumentException("Ano de validade não pode ser anterior ao ano atual.", nameof(anoValidade));

            NumeroMascarado = MascararNumeroCartao(numeroCartao);
            NomeTitular = nomeTitular.Trim().ToUpperInvariant();
            MesValidade = mesValidade;
            AnoValidade = anoValidade;
        }

        private bool ValidarNumeroCartao(string numero)
        {
            var numeroLimpo = Regex.Replace(numero, @"\s|-", "");
            return numeroLimpo.Length >= 13 && numeroLimpo.Length <= 19 && Regex.IsMatch(numeroLimpo, @"^\d+$");
        }

        private string MascararNumeroCartao(string numero)
        {
            var numeroLimpo = Regex.Replace(numero, @"\s|-", "");
            if (numeroLimpo.Length < 4) return "****";
            
            return $"**** **** **** {numeroLimpo.Substring(numeroLimpo.Length - 4)}";
        }

        public bool EstaVencido()
        {
            var agora = DateTime.Now;
            if (AnoValidade < agora.Year) return true;
            if (AnoValidade == agora.Year && MesValidade < agora.Month) return true;
            return false;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not DadosCartao outro) return false;
            
            return NumeroMascarado == outro.NumeroMascarado &&
                   NomeTitular == outro.NomeTitular &&
                   MesValidade == outro.MesValidade &&
                   AnoValidade == outro.AnoValidade;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(NumeroMascarado, NomeTitular, MesValidade, AnoValidade);
        }
    }
}
