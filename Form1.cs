using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Http;
using System.Threading.Tasks;

namespace VNFPSOptimizer
{
    public partial class Form1 : Form
    {
        private Panel menuPanel;
        private Panel contentPanel;
        private Button? activeButton;
        private System.Windows.Forms.Timer atualizacaoTimer;

        // ==================== CONTROLE DE VERSÃO ====================
        private static readonly string VersaoAtual = "1.0.0";
        private static readonly string UrlVersao = "https://pastebin.com/raw/n8GWK0Gc";
        // ============================================================

        public Form1()
        {
            InitializeComponent();
            ConfigurarLayout();
            CarregarHardware();
            SetCustomIcon();

            atualizacaoTimer = new System.Windows.Forms.Timer();
            atualizacaoTimer.Interval = 3000;
            atualizacaoTimer.Tick += (s, e) => VerificarEAtualizar();
            atualizacaoTimer.Start();

            // Verifica atualização ao abrir
            Task.Run(async () => await VerificarAtualizacao());
        }

        // ==================== VERIFICAÇÃO DE ATUALIZAÇÃO ====================
        private async Task VerificarAtualizacao()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    string versaoOnline = await client.GetStringAsync(UrlVersao);
                    versaoOnline = versaoOnline.Trim();

                    if (versaoOnline != VersaoAtual)
                    {
                        DialogResult result = MessageBox.Show(
                            $"📢 **NOVA VERSÃO DISPONÍVEL!**\n\n" +
                            $"Sua versão: {VersaoAtual}\n" +
                            $"Nova versão: {versaoOnline}\n\n" +
                            $"Deseja baixar a atualização agora?",
                            "Atualização Disponível",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            MessageBox.Show(
                                "Em breve o download automático estará disponível.\n\n" +
                                "Por enquanto, baixe manualmente no nosso Discord.",
                                "Informação",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao verificar versão: {ex.Message}");
            }
        }
        // ==================================================================

        // ==================== MÉTODO DO ÍCONE PERSONALIZADO ====================
        private void SetCustomIcon()
        {
            // Criar um ícone 32x32 com estilo GAMER / FPS
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                // Fundo do ícone (gradiente circular)
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 32, 32),
                    Color.FromArgb(0, 200, 150),
                    Color.FromArgb(0, 100, 200),
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(brush, 2, 2, 28, 28);
                }

                // ESCUDO (proteção)
                Point[] shieldPoints = {
                    new Point(16, 5),   // topo
                    new Point(26, 9),   // direita topo
                    new Point(26, 18),  // direita meio
                    new Point(16, 27),  // base
                    new Point(6, 18),   // esquerda meio
                    new Point(6, 9)     // esquerda topo
                };
                g.FillPolygon(Brushes.White, shieldPoints);
                g.DrawPolygon(new Pen(Color.FromArgb(0, 150, 120), 1.5f), shieldPoints);

                // RAIO (velocidade/FPS) dentro do escudo
                Point[] raioPoints = {
                    new Point(19, 10),  // ponta direita cima
                    new Point(12, 17),  // ponta esquerda meio
                    new Point(16, 17),  // centro
                    new Point(13, 24),  // ponta baixo
                    new Point(21, 16),  // ponta direita
                    new Point(17, 16)   // centro ajuste
                };
                g.FillPolygon(new SolidBrush(Color.FromArgb(0, 200, 150)), raioPoints);

                // Contorno do raio
                g.DrawPolygon(new Pen(Color.FromArgb(0, 100, 80), 1f), raioPoints);

                // Detalhe: dois pontos pequenos (olhos do escudo)
                g.FillEllipse(Brushes.White, 11, 12, 2, 2);
                g.FillEllipse(Brushes.White, 19, 12, 2, 2);
            }

            // Aplicar o ícone ao Form
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            // Opcional: mudar também o título da janela
            this.Text = "⚡ VN FPS OPTIMIZER - v2.0";
        }
        // =======================================================================

        private void ConfigurarLayout()
        {
            this.Text = "VN FPS OPTIMIZER";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 700);
            this.Size = new Size(1150, 800);
            this.BackColor = Color.FromArgb(15, 15, 18);

            // 1. MENU LATERAL
            menuPanel = new Panel();
            menuPanel.BackColor = Color.FromArgb(22, 22, 26);
            menuPanel.Width = 240;
            menuPanel.Dock = DockStyle.Left;
            this.Controls.Add(menuPanel);

            // 2. PAINEL DE CONTEÚDO (RESOLVE O CORTE)
            contentPanel = new Panel();
            contentPanel.BackColor = Color.FromArgb(18, 18, 22);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            this.Controls.Add(contentPanel);

            // --- ORDEM DOS ELEMENTOS NO MENU (O último no código fica no topo da tela) ---

            // 5. OTIMIZAÇÕES (Fica por último na tela)
            CriarBotaoMenu("🔧   OTIMIZAÇÕES");

            // 4. PROCESSOS
            CriarBotaoMenu("📋   PROCESSOS");

            // 3. SERVIÇOS
            CriarBotaoMenu("⚙️   SERVIÇOS");

            // 2. HARDWARE (Fica logo abaixo da logo)
            CriarBotaoMenu("🖥️   HARDWARE");

            // 1. VN OPTIMIZER (LOGOTIPO - TOPO ABSOLUTO)
            Label logo = new Label();
            logo.Text = "⚡ VN OPTIMIZER";
            logo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            logo.ForeColor = Color.FromArgb(0, 255, 150);
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.Dock = DockStyle.Top;
            logo.Height = 100;
            menuPanel.Controls.Add(logo);

            contentPanel.BringToFront();
        }

        private void CriarBotaoMenu(string texto)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.ForeColor = Color.FromArgb(180, 180, 190);
            btn.BackColor = Color.Transparent;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 50);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 32, 38);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Dock = DockStyle.Top;
            btn.Height = 55;
            btn.Padding = new Padding(25, 0, 0, 0);
            btn.Cursor = Cursors.Hand;

            btn.Paint += (s, e) => {
                if (btn == activeButton)
                {
                    Pen p = new Pen(Color.FromArgb(0, 255, 150), 6);
                    e.Graphics.DrawLine(p, 3, 12, 3, btn.Height - 12);
                }
            };

            btn.Click += (s, e) => {
                if (activeButton != null)
                {
                    activeButton.BackColor = Color.Transparent;
                    activeButton.ForeColor = Color.FromArgb(180, 180, 190);
                }
                activeButton = btn;
                activeButton.BackColor = Color.FromArgb(35, 35, 45);
                activeButton.ForeColor = Color.FromArgb(0, 255, 150);
                menuPanel.Refresh();

                if (texto.Contains("HARDWARE")) CarregarHardware();
                else if (texto.Contains("OTIMIZAÇÕES")) CarregarOtimizar();
                else if (texto.Contains("PROCESSOS")) CarregarProcessos();
                else if (texto.Contains("SERVIÇOS")) CarregarServicos();
            };

            menuPanel.Controls.Add(btn);

            if (texto.Contains("HARDWARE"))
            {
                activeButton = btn;
                activeButton.BackColor = Color.FromArgb(35, 35, 45);
                activeButton.ForeColor = Color.FromArgb(0, 255, 150);
            }
        }

        private void CarregarHardware() => Hardware.Carregar(contentPanel);
        private void CarregarOtimizar() => Otimizar.Carregar(contentPanel);
        private void CarregarProcessos() => Processos.Carregar(contentPanel);
        private void CarregarServicos() => Servicos.Carregar(contentPanel);

        private void VerificarEAtualizar()
        {
            try { Hardware.AtualizarSilencioso(); } catch { }
        }
    }
}