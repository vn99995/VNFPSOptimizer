using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace VNFPSOptimizer
{
    public class Hardware
    {
        // Campos de controle da interface com inicialização nula segura
        private static Panel? contentPanel;
        private static Label? lblProcessadorValor;
        private static Label? lblRamValor;
        private static Label? lblVideoValor;
        private static Label? lblSOValor;
        private static FlowLayoutPanel? discosContainer;

        // Campos de lógica
        private static string ultimoProcessador = "";
        private static string ultimaRam = "";
        private static string ultimoVideo = "";
        private static string ultimoSO = "";

        public static void Carregar(Panel panel)
        {
            contentPanel = panel;
            CarregarInterfaceHardware();
        }

        public static void AtualizarSilencioso()
        {
            // Verifica se a interface ainda existe antes de tentar atualizar
            if (lblProcessadorValor == null || lblProcessadorValor.IsDisposed) return;

            string novoProcessador = ObterNomeProcessador();
            string novaRam = ObterMemoriaRAM();
            string novoVideo = ObterPlacaVideo();
            string novoSO = ObterSO();

            // Atualiza os Labels com verificação de nulidade
            if (novoProcessador != ultimoProcessador) { lblProcessadorValor.Text = novoProcessador; ultimoProcessador = novoProcessador; }
            if (novaRam != ultimaRam) { if (lblRamValor != null) lblRamValor.Text = novaRam; ultimaRam = novaRam; }
            if (novoVideo != ultimoVideo) { if (lblVideoValor != null) lblVideoValor.Text = novoVideo; ultimoVideo = novoVideo; }
            if (novoSO != ultimoSO) { if (lblSOValor != null) lblSOValor.Text = novoSO; ultimoSO = novoSO; }

            AtualizarCardsDiscos();
        }

        private static void CarregarInterfaceHardware()
        {
            if (contentPanel == null) return;
            contentPanel.Controls.Clear();

            Panel mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 18, 22), Padding = new Padding(20) };
            
            // 👉 PAINEL PARA TÍTULO + BOTÃO NA MESMA LINHA
            Panel tituloPanel = new Panel();
            tituloPanel.Size = new Size(mainPanel.Width - 40, 50);
            tituloPanel.Location = new Point(15, 15);
            tituloPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.Controls.Add(tituloPanel);
            
            // TÍTULO (ESQUERDA)
            Label titulo = new Label 
            { 
                Text = "🖥️ HARDWARE - SISTEMA", 
                Font = new Font("Segoe UI", 22F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 255, 180), 
                AutoSize = true, 
                Location = new Point(0, 0) 
            };
            tituloPanel.Controls.Add(titulo);
            
            // 👉 BOTÃO DO DISCORD (DIREITA)
            Button btnDiscord = new Button();
            btnDiscord.Text = "💬 DISCORD";
            btnDiscord.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDiscord.ForeColor = Color.White;
            btnDiscord.BackColor = Color.FromArgb(88, 101, 242);
            btnDiscord.FlatStyle = FlatStyle.Flat;
            btnDiscord.FlatAppearance.BorderSize = 0;
            btnDiscord.Size = new Size(110, 35);
            btnDiscord.Location = new Point(tituloPanel.Width - 120, 8);
            btnDiscord.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDiscord.Cursor = Cursors.Hand;
            
            btnDiscord.MouseEnter += (s, e) => {
                btnDiscord.BackColor = Color.FromArgb(114, 137, 255);
            };
            btnDiscord.MouseLeave += (s, e) => {
                btnDiscord.BackColor = Color.FromArgb(88, 101, 242);
            };
            
            btnDiscord.Click += (s, e) => {
                try {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                        FileName = "https://discord.gg/qWTGSfe6",
                        UseShellExecute = true
                    });
                } catch { 
                    MessageBox.Show("Não foi possível abrir o link do Discord.", "Erro");
                }
            };
            tituloPanel.Controls.Add(btnDiscord);
            // 👈 FIM DO BOTÃO

            Label subtitulo = new Label 
            { 
                Text = "DETALHES TÉCNICOS E MONITORAMENTO DE RECURSOS", 
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(120, 120, 140), 
                AutoSize = true, 
                Location = new Point(18, 88) 
            };
            mainPanel.Controls.Add(subtitulo);

            Panel linhaSep = new Panel 
            { 
                BackColor = Color.FromArgb(40, 40, 50), 
                Size = new Size(mainPanel.Width - 40, 1), 
                Location = new Point(15, 85), 
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right 
            };
            mainPanel.Controls.Add(linhaSep);

            int currentY = 105;

            // CARDS UM EMBAIXO DO OUTRO (VERTICAL) COM CONTEÚDO CENTRALIZADO
            ultimoProcessador = ObterNomeProcessador();
            CriarCardInfoCentralizado(mainPanel, "PROCESSADOR", ultimoProcessador, ref currentY, "proc");
            
            ultimaRam = ObterMemoriaRAM();
            CriarCardInfoCentralizado(mainPanel, "MEMÓRIA RAM", ultimaRam, ref currentY, "ram");
            
            ultimoVideo = ObterPlacaVideo();
            CriarCardInfoCentralizado(mainPanel, "PLACA DE VÍDEO", ultimoVideo, ref currentY, "video");
            
            ultimoSO = ObterSO();
            CriarCardInfoCentralizado(mainPanel, "SISTEMA OPERACIONAL", ultimoSO, ref currentY, "so");

            Label lblDiscos = new Label 
            { 
                Text = "💾 UNIDADES DE ARMAZENAMENTO", 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 255, 180), 
                Location = new Point(15, currentY + 10), 
                AutoSize = true 
            };
            mainPanel.Controls.Add(lblDiscos);
            currentY += 40;

            discosContainer = new FlowLayoutPanel { 
                FlowDirection = FlowDirection.LeftToRight, 
                WrapContents = true, 
                BackColor = Color.Transparent, 
                Location = new Point(15, currentY), 
                Size = new Size(mainPanel.Width - 30, mainPanel.Height - currentY - 20), 
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                AutoScroll = true
            };
            mainPanel.Controls.Add(discosContainer);

            AtualizarCardsDiscos();
            contentPanel.Controls.Add(mainPanel);
            
            // 👉 EVENTO PARA MOVER O BOTÃO QUANDO A JANELA FOR REDIMENSIONADA
            mainPanel.Resize += (s, e) => {
                if (tituloPanel != null)
                {
                    tituloPanel.Width = mainPanel.Width - 40;
                    if (btnDiscord != null)
                        btnDiscord.Location = new Point(tituloPanel.Width - 120, 8);
                }
            };
        }

        private static void CriarCardInfoCentralizado(Panel parent, string titulo, string valor, ref int y, string tag)
        {
            int cardWidth = parent.Width - 45;
            int cardHeight = 70;
            
            Panel card = new Panel 
            { 
                BackColor = Color.FromArgb(28, 28, 35), 
                Location = new Point(15, y), 
                Size = new Size(cardWidth, cardHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            
            // Borda superior
            Panel borda = new Panel
            {
                BackColor = Color.FromArgb(0, 255, 180),
                Size = new Size(cardWidth, 2),
                Location = new Point(0, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            card.Controls.Add(borda);
            
            // Ícone
            string icone = tag switch
            {
                "proc" => "🖥️",
                "ram" => "💾",
                "video" => "🎮",
                "so" => "💿",
                _ => "📦"
            };
            
            Label lblIcone = new Label 
            { 
                Text = icone, 
                Font = new Font("Segoe UI", 22F), 
                ForeColor = Color.FromArgb(0, 255, 180), 
                Location = new Point(15, 12), 
                Size = new Size(50, 45), 
                TextAlign = ContentAlignment.MiddleCenter 
            };
            card.Controls.Add(lblIcone);

            Label lblT = new Label 
            { 
                Text = titulo, 
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(150, 150, 170), 
                Location = new Point(75, 12), 
                AutoSize = true 
            };
            card.Controls.Add(lblT);

            Label lblV = new Label 
            { 
                Text = valor, 
                Font = new Font("Segoe UI", 11F, FontStyle.Bold), 
                ForeColor = Color.White, 
                Location = new Point(75, 35), 
                Size = new Size(cardWidth - 90, 30),
                AutoEllipsis = true
            };
            card.Controls.Add(lblV);

            // Ajustar largura ao redimensionar
            parent.Resize += (s, e) => {
                if (card.Parent != null && card.Parent.Width > 0)
                {
                    card.Width = parent.Width - 45;
                    borda.Width = card.Width;
                    lblV.Width = card.Width - 90;
                }
            };

            if (tag == "proc") lblProcessadorValor = lblV;
            else if (tag == "ram") lblRamValor = lblV;
            else if (tag == "video") lblVideoValor = lblV;
            else if (tag == "so") lblSOValor = lblV;

            parent.Controls.Add(card);
            y += cardHeight + 10;
        }

        private static void AtualizarCardsDiscos()
        {
            if (discosContainer == null || discosContainer.IsDisposed) return;
            
            discosContainer.SuspendLayout();
            discosContainer.Controls.Clear();

            try {
                foreach (DriveInfo drive in DriveInfo.GetDrives()) {
                    if (drive.IsReady) {
                        discosContainer.Controls.Add(CriarDiscoEstiloWindows(drive));
                    }
                }
            } catch { }
            discosContainer.ResumeLayout();
        }

        private static Panel CriarDiscoEstiloWindows(DriveInfo drive)
        {
            Panel p = new Panel { Size = new Size(280, 85), BackColor = Color.FromArgb(32, 32, 40), Margin = new Padding(0, 0, 15, 15) };
            
            Label icon = new Label { Text = "💾", Font = new Font("Segoe UI", 22F), ForeColor = Color.FromArgb(0, 255, 180), Location = new Point(5, 12), Size = new Size(50, 60), TextAlign = ContentAlignment.MiddleCenter };
            p.Controls.Add(icon);

            string nomeLabel = string.IsNullOrEmpty(drive.VolumeLabel) ? "Disco Local" : drive.VolumeLabel;
            Label lblNome = new Label { Text = $"{nomeLabel} ({drive.Name.Replace("\\", "")})", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(58, 12), AutoSize = true };
            p.Controls.Add(lblNome);

            Label lblTipo = new Label { Text = drive.DriveType.ToString(), Font = new Font("Segoe UI", 7F), ForeColor = Color.FromArgb(120, 120, 140), Location = new Point(58, 30), AutoSize = true };
            p.Controls.Add(lblTipo);

            Panel barBackground = new Panel { BackColor = Color.FromArgb(60, 60, 70), Location = new Point(58, 48), Size = new Size(200, 10) };
            
            double total = drive.TotalSize;
            double livre = drive.AvailableFreeSpace;
            double usado = total - livre;
            double percentual = (usado / total);
            int larguraVerde = (int)(percentual * 200);
            if (larguraVerde < 0) larguraVerde = 0;
            if (larguraVerde > 200) larguraVerde = 200;

            Panel barUsage = new Panel { 
                BackColor = (percentual > 0.85) ? Color.FromArgb(231, 76, 60) : Color.FromArgb(0, 180, 120), 
                Size = new Size(larguraVerde, 10), 
                Location = new Point(0, 0) 
            };
            barBackground.Controls.Add(barUsage);
            p.Controls.Add(barBackground);

            Label lblInfo = new Label { Text = $"{FormatSize(livre)} livre de {FormatSize(total)} ({percentual:P0})", Font = new Font("Segoe UI", 7.5F), ForeColor = Color.FromArgb(160, 160, 170), Location = new Point(58, 62), AutoSize = true };
            p.Controls.Add(lblInfo);

            return p;
        }

        private static string FormatSize(double bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            int unitIndex = 0;
            while (bytes >= 1024 && unitIndex < units.Length - 1) {
                bytes /= 1024;
                unitIndex++;
            }
            return $"{bytes:F1} {units[unitIndex]}";
        }

        private static string ObterNomeProcessador()
        {
            try {
                using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor"))
                foreach (var obj in searcher.Get()) return obj["Name"]?.ToString()?.Trim() ?? "Não disponível";
            } catch { }
            return "Não disponível";
        }

        private static string ObterMemoriaRAM()
        {
            try {
                double totalBytes = 0;
                using (var searcher = new ManagementObjectSearcher("SELECT Capacity FROM Win32_PhysicalMemory"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        totalBytes += Convert.ToDouble(obj["Capacity"]);
                    }
                }

                double totalGB = totalBytes / (1024 * 1024 * 1024);
                
                // Disponível em tempo real
                var ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                float disponivelMB = ramCounter.NextValue();

                return $"{Math.Round(totalGB, 1)} GB Total • {disponivelMB:F0} MB Disponível";
            } catch { }
            return "Não disponível";
        }

        private static string ObterPlacaVideo()
        {
            try {
                using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
                foreach (var obj in searcher.Get()) {
                    string nome = obj["Name"]?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(nome) && !nome.Contains("Microsoft")) return nome;
                }
            } catch { }
            return "Não disponível";
        }

        private static string ObterSO()
        {
            try {
                using (var searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem"))
                foreach (var obj in searcher.Get()) return obj["Caption"]?.ToString() ?? "Windows";
            } catch { }
            return Environment.OSVersion.ToString();
        }

        // ==========================================
        // MÉTODOS PARA LICENCIAMENTO
        // ==========================================

        public static string ObterHardwareId()
        {
            try
            {
                string disco = ObterIdDisco();
                string cpu = ObterIdProcessador();
                string mb = ObterIdMotherboard();
                
                string rawId = $"{disco}|{cpu}|{mb}";
                
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawId));
                    return Convert.ToHexString(hashBytes);
                }
            }
            catch
            {
                return "ERRO_AO_OBTER_HWID";
            }
        }

        private static string ObterIdDisco()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE Index=0"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                        return obj["SerialNumber"]?.ToString().Trim() ?? "DISCO_DEFAULT";
                }
            }
            catch { }
            return "DISCO_ERRO";
        }

        private static string ObterIdProcessador()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                        return obj["ProcessorId"]?.ToString().Trim() ?? "CPU_DEFAULT";
                }
            }
            catch { }
            return "CPU_ERRO";
        }

        private static string ObterIdMotherboard()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                        return obj["SerialNumber"]?.ToString().Trim() ?? "MB_DEFAULT";
                }
            }
            catch { }
            return "MB_ERRO";
        }
    }
}