using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace VNFPSOptimizer.Licenciamento
{
    public static class DiscordNotificador
    {
        private static readonly string WebhookUrl = "https://discord.com/api/webhooks/1491578931852218528/7UgNtFlsCyikYz4gL2izResGvKHnDKG4Ig9xplzsCCyqLEOK5Lu7npBoov_KDwPpKoLD";

        public static async Task EnviarNovoCadastro(string usuario, string hardwareId, string nomeComputador, string ip)
        {
            try
            {
                var mensagem = new
                {
                    embeds = new[]
                    {
                        new
                        {
                            title = "🆕 NOVO CADASTRO AGUARDANDO APROVAÇÃO!",
                            color = 0xFFA500,
                            fields = new[]
                            {
                                new { name = "👤 Usuário", value = usuario, inline = true },
                                new { name = "🖥️ HWID", value = hardwareId, inline = true },
                                new { name = "💻 Computador", value = nomeComputador, inline = true },
                                new { name = "📍 IP", value = ip, inline = true },
                                new { name = "📅 Data", value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), inline = true }
                            },
                            footer = new { text = "VN FPS OPTIMIZER" }
                        }
                    }
                };

                using (var client = new HttpClient())
                {
                    var json = JsonSerializer.Serialize(mensagem);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    await client.PostAsync(WebhookUrl, content);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao enviar Discord: {ex.Message}");
            }
        }

        public static async Task EnviarLoginAprovado(string usuario)
        {
            try
            {
                var mensagem = new
                {
                    content = $"✅ **USUÁRIO APROVADO LOGOU!**\n👤 Usuário: {usuario}\n📅 Horário: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"
                };

                using (var client = new HttpClient())
                {
                    var json = JsonSerializer.Serialize(mensagem);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    await client.PostAsync(WebhookUrl, content);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao enviar Discord: {ex.Message}");
            }
        }
    }
}