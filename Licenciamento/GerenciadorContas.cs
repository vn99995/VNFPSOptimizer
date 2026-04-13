using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace VNFPSOptimizer.Licenciamento
{
    public static class GerenciadorContas
    {
        private static string CaminhoArquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "contas.json");
        private static List<Conta> contas = new List<Conta>();

        static GerenciadorContas()
        {
            CarregarContas();
        }

        private static void CarregarContas()
        {
            try
            {
                if (File.Exists(CaminhoArquivo))
                {
                    string json = File.ReadAllText(CaminhoArquivo);
                    contas = JsonSerializer.Deserialize<List<Conta>>(json) ?? new List<Conta>();
                }
                else
                {
                    string pasta = Path.GetDirectoryName(CaminhoArquivo);
                    if (!Directory.Exists(pasta))
                        Directory.CreateDirectory(pasta);
                    SalvarContas();
                }
            }
            catch
            {
                contas = new List<Conta>();
            }
        }

        private static void SalvarContas()
        {
            try
            {
                string json = JsonSerializer.Serialize(contas, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoArquivo, json);
            }
            catch { }
        }

        public static bool CriarConta(string usuario, string senha, string hardwareId)
        {
            usuario = usuario.ToLower().Trim();

            if (contas.Any(c => c.Usuario == usuario))
                return false;

            var novaConta = new Conta(usuario, senha, hardwareId);
            contas.Add(novaConta);
            SalvarContas();
            return true;
        }

        public static Conta BuscarConta(string usuario, string senha)
        {
            usuario = usuario.ToLower().Trim();
            return contas.FirstOrDefault(c => c.Usuario == usuario && c.Senha == senha);
        }

        public static bool VerificarHardware(string usuario, string hardwareId)
        {
            usuario = usuario.ToLower().Trim();
            var conta = contas.FirstOrDefault(c => c.Usuario == usuario);
            if (conta == null) return false;
            
            return conta.HardwareId == hardwareId;
        }
    }
}