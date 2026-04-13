using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VNFPSOptimizer
{
    public class Servicos
    {
        private static Panel contentPanel;
        private static FlowLayoutPanel servicosContainer;
        private static Dictionary<string, ToggleSwitch> toggles = new Dictionary<string, ToggleSwitch>();
        private static Dictionary<string, ServiceController> servicosMap = new Dictionary<string, ServiceController>();
        private static ComboBox cmbFiltro;
        private static Label lblTotal;
        private static Panel progressPanel;
        
        // Listas de serviços (bem menores e mais organizadas)
        private static HashSet<string> protegidos = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "AudioSrv", "Dhcp", "Dnscache", "Netman", "PlugPlay", "Power", 
            "RpcSs", "EventLog", "Winmgmt", "Rockstar", "GTA", "FiveM"
        };
        
        private static HashSet<string> altoConsumo = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Chrome", "Firefox", "Edge", "Discord", "Spotify", "Teams", 
            "Steam", "Epic", "Adobe", "OneDrive", "Print Spooler"
        };

        public static void Carregar(Panel panel)
        {
            contentPanel = panel;
            panel.Controls.Clear();
            
            // Painel principal
            var mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 18, 22), Padding = new Padding(15) };
            
            // Título
            var titulo = new Label { Text = "📊 SERVIÇOS DO SISTEMA", Font = new Font("Segoe UI", 22, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 255, 180), AutoSize = true };
            titulo.Location = new Point((panel.Width - titulo.Width) / 2, 10);
            
            // Subtítulo
            var subtitulo = new Label { Text = "Gerencie serviços que consomem recursos do sistema", 
                Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(150, 150, 170), AutoSize = true };
            subtitulo.Location = new Point((panel.Width - subtitulo.Width) / 2, 50);
            
            // Linha
            var linha = new Panel { BackColor = Color.FromArgb(0, 255, 180), Height = 2, Width = panel.Width - 30, Location = new Point(15, 80) };
            
            // Filtro
            cmbFiltro = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9), 
                BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(220, 28) };
            cmbFiltro.Items.AddRange(new[] { "📋 TODOS", "⚡ OTIMIZÁVEIS", "🔒 PROTEGIDOS" });
            cmbFiltro.SelectedIndex = 0;
            cmbFiltro.SelectedIndexChanged += (s, e) => AplicarFiltro();
            
            // Total de serviços
            lblTotal = new Label { Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(0, 255, 180), 
                Size = new Size(300, 28), TextAlign = ContentAlignment.MiddleRight };
            
            // Barra de ferramentas
            var toolBar = new Panel { BackColor = Color.FromArgb(30, 30, 38), Height = 45, Width = panel.Width - 30, Location = new Point(10, 90) };
            toolBar.Controls.Add(cmbFiltro);
            toolBar.Controls.Add(lblTotal);
            cmbFiltro.Location = new Point(10, 8);
            lblTotal.Location = new Point(toolBar.Width - 310, 8);
            
            // Botões
            var btnModoJogo = CriarBotao("🎮 MODO JOGO", Color.FromArgb(0, 150, 100), 140);
            var btnOtimizar = CriarBotao("⚡ OTIMIZAR", Color.FromArgb(220, 100, 60), 120);
            var btnRestaurar = CriarBotao("🔄 RESTAURAR", Color.FromArgb(50, 100, 180), 120);
            
            btnModoJogo.Click += async (s, e) => await AcaoEmMassa(true, "modo jogo");
            btnOtimizar.Click += async (s, e) => await AcaoEmMassa(true, "otimizar");
            btnRestaurar.Click += async (s, e) => await AcaoEmMassa(false, "restaurar");
            
            var botoesPanel = new Panel { BackColor = Color.FromArgb(35, 35, 43), Height = 55, Width = panel.Width - 30, Location = new Point(10, 145) };
            botoesPanel.Controls.Add(btnModoJogo);
            botoesPanel.Controls.Add(btnOtimizar);
            botoesPanel.Controls.Add(btnRestaurar);
            btnModoJogo.Location = new Point(10, 8);
            btnOtimizar.Location = new Point(160, 8);
            btnRestaurar.Location = new Point(290, 8);
            
            // Progresso
            progressPanel = new Panel { BackColor = Color.FromArgb(25, 25, 30), Height = 35, Width = panel.Width - 30, Location = new Point(10, 210), Visible = false };
            var progressBar = new ProgressBar { Style = ProgressBarStyle.Marquee, Size = new Size(progressPanel.Width - 120, 23), Location = new Point(10, 6) };
            progressPanel.Controls.Add(progressBar);
            
            // Container dos serviços
            servicosContainer = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, 
                BackColor = Color.FromArgb(25, 25, 30), Location = new Point(10, 255), Size = new Size(panel.Width - 30, panel.Height - 285) };
            
            // Adicionar tudo
            mainPanel.Controls.AddRange(new Control[] { titulo, subtitulo, linha, toolBar, botoesPanel, progressPanel, servicosContainer });
            panel.Controls.Add(mainPanel);
            
            // Eventos de resize
            panel.Resize += (s, e) => {
                titulo.Location = new Point((panel.Width - titulo.Width) / 2, 10);
                subtitulo.Location = new Point((panel.Width - subtitulo.Width) / 2, 50);
                linha.Width = panel.Width - 30;
                toolBar.Width = panel.Width - 30;
                botoesPanel.Width = panel.Width - 30;
                progressPanel.Width = panel.Width - 30;
                servicosContainer.Width = panel.Width - 30;
                servicosContainer.Height = panel.Height - 285;
                lblTotal.Location = new Point(toolBar.Width - 310, 8);
            };
            
            CarregarServicos();
        }
        
        private static Button CriarBotao(string texto, Color cor, int largura)
        {
            return new Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = cor,
                ForeColor = Color.White,
                Size = new Size(largura, 40),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
        }
        
        private static void CarregarServicos()
        {
            servicosContainer.Controls.Clear();
            toggles.Clear();
            servicosMap.Clear();
            
            var servicos = ServiceController.GetServices().OrderBy(s => s.DisplayName);
            int ativos = 0, total = 0;
            
            foreach (var servico in servicos)
            {
                bool isProtegido = protegidos.Any(p => servico.DisplayName.Contains(p) || servico.ServiceName.Contains(p));
                bool isAltoConsumo = !isProtegido && altoConsumo.Any(c => servico.DisplayName.Contains(c));
                
                AdicionarItem(servico, isProtegido, isAltoConsumo);
                servicosMap[servico.ServiceName] = servico;
                if (servico.Status == ServiceControllerStatus.Running) ativos++;
                total++;
            }
            
            lblTotal.Text = $"📊 TOTAL: {total} | 🟢 ATIVOS: {ativos}";
            AplicarFiltro();
        }
        
        private static void AdicionarItem(ServiceController servico, bool isProtegido, bool isAltoConsumo)
        {
            var item = new Panel { BackColor = Color.FromArgb(40, 40, 48), Size = new Size(servicosContainer.Width - 25, 50), Margin = new Padding(5) };
            bool isRunning = servico.Status == ServiceControllerStatus.Running;
            
            string icone = isProtegido ? "🔒" : (isAltoConsumo ? "⚠️" : "📦");
            var lblNome = new Label { Text = $"{icone} {servico.DisplayName}", Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                ForeColor = Color.White, Size = new Size(400, 40), Location = new Point(10, 5), TextAlign = ContentAlignment.MiddleLeft };
            
            var lblStatus = new Label { Text = isRunning ? "● ATIVADO" : "○ DESATIVADO", Font = new Font("Segoe UI", 9, FontStyle.Bold), 
                ForeColor = isRunning ? Color.FromArgb(0, 255, 150) : Color.FromArgb(255, 100, 100), Size = new Size(100, 40), Location = new Point(420, 5) };
            
            var toggle = new ToggleSwitch { IsChecked = isRunning, Location = new Point(650, 10), Size = new Size(55, 28) };
            toggle.CheckedChanged += async (s, e) => await AlterarServico(servico, toggle, lblStatus);
            
            if (isProtegido || !servico.CanStop) toggle.Enabled = false;
            
            item.Controls.AddRange(new Control[] { lblNome, lblStatus, toggle });
            item.Tag = $"{isProtegido}|{isAltoConsumo}";
            servicosContainer.Controls.Add(item);
            toggles[servico.ServiceName] = toggle;
        }
        
        private static async Task AlterarServico(ServiceController servico, ToggleSwitch toggle, Label lblStatus)
        {
            try
            {
                if (toggle.IsChecked && servico.Status == ServiceControllerStatus.Stopped)
                {
                    servico.Start();
                    servico.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                }
                else if (!toggle.IsChecked && servico.Status == ServiceControllerStatus.Running)
                {
                    servico.Stop();
                    servico.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                }
                
                servico.Refresh();
                bool agoraRunning = servico.Status == ServiceControllerStatus.Running;
                lblStatus.Text = agoraRunning ? "● ATIVADO" : "○ DESATIVADO";
                lblStatus.ForeColor = agoraRunning ? Color.FromArgb(0, 255, 150) : Color.FromArgb(255, 100, 100);
            }
            catch { toggle.IsChecked = !toggle.IsChecked; }
        }
        
        private static async Task AcaoEmMassa(bool desativar, string tipo)
        {
            if (MessageBox.Show($"Deseja {tipo} os serviços de alto consumo?", "Confirmar", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            
            progressPanel.Visible = true;
            int alterados = 0;
            
            await Task.Run(() => {
                foreach (var item in servicosMap)
                {
                    var servico = item.Value;
                    bool isAlto = altoConsumo.Any(c => servico.DisplayName.Contains(c));
                    bool isProtegido = protegidos.Any(p => servico.DisplayName.Contains(p));
                    
                    if (!isProtegido && isAlto && servico.CanStop)
                    {
                        try
                        {
                            if (desativar && servico.Status == ServiceControllerStatus.Running)
                                { servico.Stop(); servico.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(3)); alterados++; }
                            else if (!desativar && servico.Status == ServiceControllerStatus.Stopped)
                                { servico.Start(); servico.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(3)); alterados++; }
                            
                            if (toggles.ContainsKey(item.Key))
                                toggles[item.Key].IsChecked = servico.Status == ServiceControllerStatus.Running;
                        }
                        catch { }
                    }
                }
            });
            
            progressPanel.Visible = false;
            MessageBox.Show($"✅ {alterados} serviços {(desativar ? "desativados" : "ativados")} com sucesso!", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CarregarServicos();
        }
        
        private static void AplicarFiltro()
        {
            string filtro = cmbFiltro.SelectedItem?.ToString() ?? "📋 TODOS";
            foreach (Control item in servicosContainer.Controls)
            {
                var tags = item.Tag?.ToString()?.Split('|');
                if (tags?.Length == 2)
                {
                    bool isProtegido = bool.Parse(tags[0]);
                    item.Visible = filtro == "📋 TODOS" || (filtro == "⚡ OTIMIZÁVEIS" && !isProtegido) || (filtro == "🔒 PROTEGIDOS" && isProtegido);
                }
            }
        }
    }
}// Adicione NO FINAL do arquivo Servicos.cs, depois do último "}"

public class ToggleSwitch : Control
{
    private bool _isChecked = false;
    public event EventHandler CheckedChanged;

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked != value)
            {
                _isChecked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public Color CheckedColor { get; set; } = Color.FromArgb(0, 180, 100);
    public Color UncheckedColor { get; set; } = Color.FromArgb(100, 100, 120);
    public Color ThumbColor { get; set; } = Color.White;

    public ToggleSwitch()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        Size = new Size(50, 26);
        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        
        int height = Height - 2;
        int width = Width - 2;
        int thumbSize = height - 4;
        
        Color backColor = IsChecked ? CheckedColor : UncheckedColor;
        
        using (var brush = new SolidBrush(backColor))
        {
            g.FillEllipse(brush, 1, 1, width, height);
        }
        
        int thumbX = IsChecked ? width - thumbSize - 2 : 3;
        using (var thumbBrush = new SolidBrush(ThumbColor))
        {
            g.FillEllipse(thumbBrush, thumbX, 1, thumbSize, thumbSize);
        }
    }
    
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (Enabled)
            IsChecked = !IsChecked;
    }
}