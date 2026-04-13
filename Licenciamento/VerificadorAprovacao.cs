using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace VNFPSOptimizer.Licenciamento
{
    public static class VerificadorAprovacao
    {
        // Usando o Pastebin (link permanente que não muda!)
        private static readonly string GistUrl = "https://pastebin.com/raw/ZbTHpRQH";

        public static async Task<bool> EstaAprovado(string usuario)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    string conteudo = await client.GetStringAsync(GistUrl);
                    
                    var linhas = conteudo.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    
                    foreach (var linha in linhas)
                    {
                        if (linha.Trim().ToLower() == usuario.ToLower().Trim())
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao verificar aprovação: {ex.Message}");
            }
            
            return false;
        }
    }
}