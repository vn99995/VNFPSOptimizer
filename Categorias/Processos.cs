using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VNFPSOptimizer
{
    public class Processos
    {
        private static Panel contentPanel;
        private static FlowLayoutPanel processosContainer;
        private static Dictionary<string, Label> labelsMemoria = new Dictionary<string, Label>();
        
        private static bool atualizando = false;
        private static bool operando = false;
        private static ComboBox cmbFiltro;
        private static Label lblTotalProcessos;
        private static System.Windows.Forms.Timer timerTempoReal;

        private static int meuPid = Process.GetCurrentProcess().Id;
        
        // Referências para os controles do topo
        private static Label tituloPrincipal;
        private static Label subtitulo;
        private static Panel linhaSep;

        // MEGA LISTA DE ALVOS (PROCESSOS INÚTEIS PARA GAMEPLAY)
        private static readonly HashSet<string> processosAlvo = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "chrome", "msedge", "brave", "firefox", "opera", "browser", "vivaldi",
            "capcut", "adobe", "photoshop", "premiere", "aftereffects", "illustrator", "vegas", "audition",
            "discord", "whatsapp", "telegram", "teams", "slack", "zoom", "skype",
            "epicgameslauncher", "origin", "uplay", "battle.net", "galaxyclient", "ea", "webhelper",
            "obs64", "streamlabs", "twitch",
            "onedrive", "dropbox", "googledrive", "winword", "excel", "powerpnt", "outlook",
            "cortana", "searchhost", "phoneexperiencehost", "yourphone", "spotify", "deezer"
        };

        private static readonly string[] processosPrioridadeAlta = { "FiveM", "FiveM_GTAProcess", "FiveM_b2699_GTAProcess", "FiveM_b2802_GTAProcess", "FiveM_b2944_GTAProcess" };

        public static void Carregar(Panel panel)
        {
            contentPanel = panel;
            CarregarInterface();

            if (timerTempoReal != null) timerTempoReal.Stop();
            timerTempoReal = new System.Windows.Forms.Timer();
            timerTempoReal.Interval = 3000; 
            timerTempoReal.Tick += (s, e) => {
                AtualizarDados();
                OtimizarPrioridadesFiveM(); 
            };
            timerTempoReal.Start();
        }

        private static void CarregarInterface()
        {
            contentPanel.Controls.Clear();
            Panel mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 18, 22), Padding = new Padding(15) };

            // TÍTULO PRINCIPAL - CORRIGIDO
            tituloPrincipal = new Label 
            { 
                Text = "🎮 VN OPTIMIZER - PROCESSOS", 
                Font = new Font("Segoe UI", 24F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 255, 180), 
                AutoSize = true,
                Anchor = AnchorStyles.Top
            };
            mainPanel.Controls.Add(tituloPrincipal);

            // SUBTÍTULO - CORRIGIDO
            subtitulo = new Label 
            { 
                Text = "MONITORAMENTO EM TEMPO REAL • FOCO EM PERFORMANCE FIVEM", 
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(150, 150, 170), 
                AutoSize = true,
                Anchor = AnchorStyles.Top
            };
            mainPanel.Controls.Add(subtitulo);

            // LINHA SEPARADORA - CORRIGIDA
            linhaSep = new Panel 
            { 
                BackColor = Color.FromArgb(0, 255, 180), 
                Height = 2,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            mainPanel.Controls.Add(linhaSep);

            int currentY = 105;

            Panel topBar = new Panel { BackColor = Color.FromArgb(30, 30, 38), Location = new Point(10, currentY), Size = new Size(mainPanel.Width - 30, 40), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbFiltro = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, Location = new Point(10, 7), Size = new Size(220, 25) };
            cmbFiltro.Items.AddRange(new string[] { "📋 TODOS OS PROCESSOS", "⚡ RECOMENDADO FECHAR" });
            cmbFiltro.SelectedIndex = 0;
            cmbFiltro.SelectedIndexChanged += (s, e) => CarregarProcessosLista();
            topBar.Controls.Add(cmbFiltro);

            lblTotalProcessos = new Label { Text = "📊 RAM RECUPERÁVEL: 0 MB", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 255, 180), Size = new Size(300, 30), Location = new Point(topBar.Width - 310, 5), TextAlign = ContentAlignment.MiddleRight, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            topBar.Controls.Add(lblTotalProcessos);
            mainPanel.Controls.Add(topBar);

            currentY += 50;

            Panel botoesPanel = new Panel { BackColor = Color.FromArgb(35, 35, 43), Location = new Point(10, currentY), Size = new Size(mainPanel.Width - 30, 55), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Button btnLimpezaGeral = new Button { Text = "🚀 LIMPEZA AGRESSIVA (FPS++)", BackColor = Color.FromArgb(0, 150, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Size = new Size(250, 40), Location = new Point(10, 7), Cursor = Cursors.Hand };
            btnLimpezaGeral.FlatAppearance.BorderSize = 0;
            btnLimpezaGeral.Click += async (s, e) => {
                btnLimpezaGeral.Text = "OTIMIZANDO...";
                btnLimpezaGeral.Enabled = false;
                await ExecutarLimpezaGeral();
                OtimizarPrioridadesFiveM(); 
                btnLimpezaGeral.Text = "🚀 LIMPEZA AGRESSIVA (FPS++)";
                btnLimpezaGeral.Enabled = true;
            };
            botoesPanel.Controls.Add(btnLimpezaGeral);
            mainPanel.Controls.Add(botoesPanel);

            currentY += 65;

            processosContainer = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.FromArgb(25, 25, 30), Location = new Point(10, currentY), Size = new Size(mainPanel.Width - 30, mainPanel.Height - currentY - 20), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            mainPanel.Controls.Add(processosContainer);

            contentPanel.Controls.Add(mainPanel);
            
            // Evento de resize para centralizar os elementos do topo
            mainPanel.Resize += (s, e) => {
                CentralizarTopo(mainPanel);
            };
            
            // Forçar centralização inicial
            CentralizarTopo(mainPanel);
            
            CarregarProcessosLista();
        }
        
        private static void CentralizarTopo(Panel panel)
        {
            if (tituloPrincipal != null && panel != null)
            {
                int panelWidth = panel.ClientSize.Width;
                tituloPrincipal.Location = new Point(Math.Max(0, (panelWidth - tituloPrincipal.Width) / 2), 10);
                
                if (subtitulo != null)
                {
                    subtitulo.Location = new Point(Math.Max(0, (panelWidth - subtitulo.Width) / 2), 55);
                }
                
                if (linhaSep != null)
                {
                    linhaSep.Size = new Size(panelWidth - 30, 2);
                    linhaSep.Location = new Point(15, 85);
                }
            }
        }

        private static void OtimizarPrioridadesFiveM()
        {
            foreach (string nome in processosPrioridadeAlta)
            {
                Process[] encontrados = Process.GetProcessesByName(nome);
                foreach (Process p in encontrados)
                {
                    try { if (p.PriorityClass != ProcessPriorityClass.High) p.PriorityClass = ProcessPriorityClass.High; }
                    catch { }
                }
            }
        }

        private static void CarregarProcessosLista()
        {
            if (atualizando) return;
            atualizando = true;
            processosContainer.SuspendLayout();
            processosContainer.Controls.Clear();
            labelsMemoria.Clear();

            try
            {
                var todosProcessos = Process.GetProcesses().OrderByDescending(p => {
                    try { return p.WorkingSet64; } catch { return 0; }
                });

                bool apenasRecomendados = cmbFiltro.SelectedIndex == 1;

                foreach (var p in todosProcessos)
                {
                    try
                    {
                        if (p.Id == 0 || p.Id == meuPid) continue;
                        bool eRecomendado = processosAlvo.Any(alvo => p.ProcessName.IndexOf(alvo, StringComparison.OrdinalIgnoreCase) >= 0);
                        if (apenasRecomendados && !eRecomendado) continue;
                        AdicionarCardProcesso(p, eRecomendado);
                    }
                    catch { continue; }
                }
            }
            catch { }

            processosContainer.ResumeLayout();
            atualizando = false;
        }

        private static void AdicionarCardProcesso(Process p, bool recomendado)
        {
            Panel card = new Panel { BackColor = Color.FromArgb(40, 40, 48), Size = new Size(processosContainer.Width - 40, 55), Margin = new Padding(5) };
            int pidProc = p.Id;
            string nomeProc = p.ProcessName;

            Label lblNome = new Label { Text = (recomendado ? "⚠️ " : "📦 ") + nomeProc.ToUpper(), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true };
            card.Controls.Add(lblNome);

            Label lblStatus = new Label { Text = recomendado ? "PESADO / DESNECESSÁRIO" : "PROCESSO ATIVO", Font = new Font("Segoe UI", 7F), ForeColor = recomendado ? Color.FromArgb(255, 100, 100) : Color.Gray, Location = new Point(12, 30), AutoSize = true };
            card.Controls.Add(lblStatus);

            Label lblMem = new Label { Text = "--- MB", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 255, 150), Location = new Point(350, 15), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleRight };
            card.Controls.Add(lblMem);
            labelsMemoria[pidProc.ToString()] = lblMem;

            Button btnKill = new Button { Text = "ENCERRAR", BackColor = Color.FromArgb(80, 30, 30), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 30), Location = new Point(card.Width - 110, 12), Anchor = AnchorStyles.Right, Cursor = Cursors.Hand };
            btnKill.FlatAppearance.BorderSize = 0;
            btnKill.Click += (s, e) => {
                try { 
                    Process.GetProcessById(pidProc).Kill(); 
                    card.Dispose();
                } catch { MessageBox.Show("Execute como Administrador!"); }
            };
            card.Controls.Add(btnKill);
            processosContainer.Controls.Add(card);
        }

        private static void AtualizarDados()
        {
            if (contentPanel.InvokeRequired) { contentPanel.Invoke(new Action(AtualizarDados)); return; }

            long ramTotalRecuperavel = 0;
            foreach (var item in labelsMemoria.ToList())
            {
                try
                {
                    int pid = int.Parse(item.Key);
                    using (Process p = Process.GetProcessById(pid))
                    {
                        long mb = p.WorkingSet64 / 1024 / 1024;
                        item.Value.Text = mb + " MB";
                        if (processosAlvo.Any(alvo => p.ProcessName.IndexOf(alvo, StringComparison.OrdinalIgnoreCase) >= 0)) ramTotalRecuperavel += mb;
                    }
                }
                catch { item.Value.Text = "OFF"; }
            }
            lblTotalProcessos.Text = $"📊 RAM RECUPERÁVEL: {ramTotalRecuperavel} MB";
        }

        private static async Task ExecutarLimpezaGeral()
        {
            if (operando) return;
            operando = true;

            string[] protecao = { "steam", "socialclub", "rockstar", "FiveM", "GTA5", "VNFPSOptimizer" };
            int fechados = 0;

            await Task.Run(() => {
                foreach (var p in Process.GetProcesses())
                {
                    try
                    {
                        string nomeP = p.ProcessName;
                        bool eInutil = processosAlvo.Any(alvo => nomeP.IndexOf(alvo, StringComparison.OrdinalIgnoreCase) >= 0);
                        bool estaProtegido = protecao.Any(prot => nomeP.IndexOf(prot, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (eInutil && !estaProtegido)
                        {
                            p.Kill();
                            fechados++;
                        }
                    }
                    catch { }
                }
            });

            MessageBox.Show($"🚀 Limpeza Concluída!\n{fechados} processos encerrados com sucesso.", "VN Optimizer");
            operando = false;
            CarregarProcessosLista();
        }
    }
}