using System;

namespace VNFPSOptimizer.Licenciamento
{
    public class Conta
    {
        public string Usuario { get; set; }
        public string Senha { get; set; }
        public string HardwareId { get; set; }
        public bool Aprovada { get; set; }
        public DateTime DataCriacao { get; set; }

        public Conta()
        {
            DataCriacao = DateTime.Now;
            Aprovada = false;
        }

        public Conta(string usuario, string senha, string hardwareId)
        {
            Usuario = usuario.ToLower().Trim();
            Senha = senha;
            HardwareId = hardwareId;
            DataCriacao = DateTime.Now;
            Aprovada = false;
        }
    }
}