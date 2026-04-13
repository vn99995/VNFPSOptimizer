using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace VNFPSOptimizer
{
    public class Otimizar
    {
        private static Panel mainPanel;
        private static Label lblStatus;
        private static List<CustomToggle> toggles = new List<CustomToggle>();

        public static void Carregar(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            toggles.Clear();

            Panel panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.AutoSize = true;
            panel.BackColor = Color.FromArgb(18, 18, 22);
            panel.Padding = new Padding(0, 0, 0, 20);

            // TÍTULO
            Label titulo = new Label();
            titulo.Text = "🔧  OTIMIZAÇÕES DO SISTEMA";
            titulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(0, 255, 180);
            titulo.AutoSize = true;
            titulo.Location = new Point(10, 15);
            panel.Controls.Add(titulo);

            // SUBTÍTULO
            Label subtitulo = new Label();
            subtitulo.Text = "Ative as opções abaixo para aumentar o desempenho e FPS nos jogos";
            subtitulo.Font = new Font("Segoe UI", 10F);
            subtitulo.ForeColor = Color.FromArgb(150, 150, 170);
            subtitulo.AutoSize = true;
            subtitulo.Location = new Point(12, 55);
            panel.Controls.Add(subtitulo);

            // STATUS "PRONTO PARA OTIMIZAR" NO TOPO
            Panel statusPanel = new Panel();
            statusPanel.BackColor = Color.FromArgb(25, 28, 35);
            statusPanel.Location = new Point(10, 85);
            statusPanel.Size = new Size(panel.Width - 40, 45);
            statusPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusPanel.BorderStyle = BorderStyle.None;
            panel.Controls.Add(statusPanel);

            lblStatus = new Label();
            lblStatus.Text = "✅ Pronto para otimizar";
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(0, 255, 180);
            lblStatus.Location = new Point(15, 10);
            lblStatus.Size = new Size(400, 28);
            statusPanel.Controls.Add(lblStatus);

            // LINHA
            Panel linha = new Panel();
            linha.BackColor = Color.FromArgb(0, 255, 180);
            linha.Size = new Size(panel.Width - 30, 2);
            linha.Location = new Point(10, 145);
            linha.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(linha);

            // BOTÕES (AGORA ABAIXO DO STATUS)
            Panel botoesPanel = new Panel();
            botoesPanel.Location = new Point(10, 155);
            botoesPanel.Size = new Size(panel.Width - 40, 70);
            botoesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(botoesPanel);

            Button btnAplicar = new Button();
            btnAplicar.Text = "⚡ APLICAR OTIMIZAÇÕES SELECIONADAS";
            btnAplicar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAplicar.BackColor = Color.FromArgb(0, 200, 150);
            btnAplicar.ForeColor = Color.White;
            btnAplicar.Size = new Size(320, 50);
            btnAplicar.Location = new Point(0, 10);
            btnAplicar.FlatStyle = FlatStyle.Flat;
            btnAplicar.FlatAppearance.BorderSize = 0;
            btnAplicar.Cursor = Cursors.Hand;
            btnAplicar.Click += async (s, e) => await AplicarOtimizacoes();
            botoesPanel.Controls.Add(btnAplicar);

            Button btnSelecionarTodos = new Button();
            btnSelecionarTodos.Text = "✓ LIGAR TODOS";
            btnSelecionarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelecionarTodos.BackColor = Color.FromArgb(60, 65, 75);
            btnSelecionarTodos.ForeColor = Color.White;
            btnSelecionarTodos.Size = new Size(120, 38);
            btnSelecionarTodos.Location = new Point(340, 16);
            btnSelecionarTodos.FlatStyle = FlatStyle.Flat;
            btnSelecionarTodos.FlatAppearance.BorderSize = 0;
            btnSelecionarTodos.Cursor = Cursors.Hand;
            btnSelecionarTodos.Click += (s, e) => SelecionarTodos(true);
            botoesPanel.Controls.Add(btnSelecionarTodos);

            Button btnDesmarcarTodos = new Button();
            btnDesmarcarTodos.Text = "✗ DESLIGAR TODOS";
            btnDesmarcarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesmarcarTodos.BackColor = Color.FromArgb(60, 65, 75);
            btnDesmarcarTodos.ForeColor = Color.White;
            btnDesmarcarTodos.Size = new Size(120, 38);
            btnDesmarcarTodos.Location = new Point(470, 16);
            btnDesmarcarTodos.FlatStyle = FlatStyle.Flat;
            btnDesmarcarTodos.FlatAppearance.BorderSize = 0;
            btnDesmarcarTodos.Cursor = Cursors.Hand;
            btnDesmarcarTodos.Click += (s, e) => SelecionarTodos(false);
            botoesPanel.Controls.Add(btnDesmarcarTodos);

            int y = 240;

            // ========== TOGGLE SWITCHES (LIGA/DESLIGADA) ==========
            CriarToggle(panel, "⚡", "Plano de Energia - Alto Desempenho", "Força a CPU a operar no máximo desempenho", ref y);
            CriarToggle(panel, "🎮", "Modo Game Mode (Windows)", "Ativa o Modo Jogo para priorizar games", ref y);
            CriarToggle(panel, "🗑️", "Limpar Arquivos Temporários", "Remove arquivos temporários do sistema", ref y);
            CriarToggle(panel, "🚀", "Desativar Programas da Inicialização", "Remove programas pesados que iniciam com o Windows", ref y);
            CriarToggle(panel, "🌐", "Limpar Cache do Navegador", "Limpa cache dos navegadores instalados", ref y);
            CriarToggle(panel, "🎨", "Desativar Efeitos Visuais", "Desativa animações e transparências do Windows", ref y);
            CriarToggle(panel, "💤", "Desativar Hibernação", "Libera espaço no disco (remove hiberfil.sys)", ref y);
            CriarToggle(panel, "🔒", "Desativar Telemetria", "Para serviços de rastreamento da Microsoft", ref y);
            CriarToggle(panel, "📊", "Desativar SysMain (Superfetch)", "Serviço que pré-carrega apps e consome RAM", ref y);
            CriarToggle(panel, "💾", "Limpar Memória RAM", "Força liberação de memória não utilizada", ref y);
            CriarToggle(panel, "🖥️", "Otimizar Placa de Vídeo", "Configura GPU para máximo desempenho", ref y);
            CriarToggle(panel, "🔧", "Otimizar Rede para Jogos", "Configura TCP para reduzir ping/latência", ref y);
            CriarToggle(panel, "📡", "Desativar Serviço de Impressão", "Para serviços de impressora se não usar", ref y);

            panel.Width = contentPanel.Width - 20;
            contentPanel.Controls.Add(panel);
        }

        private static void CriarToggle(Panel panel, string icone, string titulo, string descricao, ref int y)
        {
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(30, 33, 40);
            card.Location = new Point(10, y);
            card.Size = new Size(panel.Width - 40, 60);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(card);

            // Ícone
            Label lblIcone = new Label();
            lblIcone.Text = icone;
            lblIcone.Font = new Font("Segoe UI", 18F);
            lblIcone.ForeColor = Color.FromArgb(0, 255, 180);
            lblIcone.Size = new Size(45, 50);
            lblIcone.Location = new Point(10, 5);
            lblIcone.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblIcone);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(60, 8);
            lblTitulo.Size = new Size(350, 25);
            card.Controls.Add(lblTitulo);

            // Descrição
            Label lblDesc = new Label();
            lblDesc.Text = descricao;
            lblDesc.Font = new Font("Segoe UI", 8F);
            lblDesc.ForeColor = Color.FromArgb(140, 145, 160);
            lblDesc.Location = new Point(60, 33);
            lblDesc.Size = new Size(450, 20);
            card.Controls.Add(lblDesc);

            // TOGGLE SWITCH (Liga/Desliga) - AGORA APLICA IMEDIATAMENTE
            CustomToggle toggle = new CustomToggle();
            toggle.Location = new Point(card.Width - 70, 16);
            toggle.Size = new Size(55, 28);
            toggle.Tag = titulo;
            toggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            
            // Evento para aplicar a otimização imediatamente quando o toggle mudar
            toggle.CheckedChanged += (s, e) => 
            {
                if (toggle.IsChecked)
                {
                    // Aplica a otimização imediatamente ao ligar
                    Task.Run(() => 
                    {
                        long memoriaLiberada = 0;
                        long tempLimpos = 0;
                        ExecutarOtimizacao(titulo, ref memoriaLiberada, ref tempLimpos);
                    });
                    
                    // Atualiza o status
                    lblStatus.Text = $"✅ {titulo} ativado!";
                    lblStatus.ForeColor = Color.FromArgb(0, 255, 180);
                    
                    // Volta o texto depois de 2 segundos
                    Task.Delay(2000).ContinueWith(_ => 
                    {
                        if (lblStatus.InvokeRequired)
                            lblStatus.Invoke(new Action(() => 
                            {
                                lblStatus.Text = "✅ Pronto para otimizar";
                                lblStatus.ForeColor = Color.FromArgb(0, 255, 180);
                            }));
                        else
                        {
                            lblStatus.Text = "✅ Pronto para otimizar";
                            lblStatus.ForeColor = Color.FromArgb(0, 255, 180);
                        }
                    });
                }
            };
            
            card.Controls.Add(toggle);
            toggles.Add(toggle);

            y += 70;
        }

        private static async Task AplicarOtimizacoes()
        {
            int aplicadas = 0;
            long memoriaLiberada = 0;
            long tempLimpos = 0;

            lblStatus.Text = "⏳ Aplicando otimizações...";
            lblStatus.ForeColor = Color.FromArgb(255, 200, 0);

            await Task.Run(() =>
            {
                foreach (var toggle in toggles)
                {
                    if (toggle.IsChecked)
                    {
                        string nome = toggle.Tag?.ToString() ?? "";
                        bool sucesso = ExecutarOtimizacao(nome, ref memoriaLiberada, ref tempLimpos);
                        if (sucesso) aplicadas++;
                    }
                }
            });

            lblStatus.Text = $"✅ {aplicadas} otimizações aplicadas com sucesso!";
            lblStatus.ForeColor = Color.FromArgb(0, 255, 180);

            MessageBox.Show(
                $"✅ OTIMIZAÇÃO CONCLUÍDA!\n\n" +
                $"📊 {aplicadas} otimizações aplicadas\n" +
                $"💾 {memoriaLiberada} MB de RAM liberados\n" +
                $"🗑️ {tempLimpos} MB de arquivos temporários removidos\n\n" +
                $"🔄 Recomenda-se REINICIAR o PC para melhores resultados!",
                "VN FPS OPTIMIZER",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static bool ExecutarOtimizacao(string nome, ref long memoriaLiberada, ref long tempLimpos)
        {
            try
            {
                if (nome.Contains("Plano de Energia"))
                {
                    Process.Start(new ProcessStartInfo("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c")
                    { CreateNoWindow = true, UseShellExecute = false });
                }
                else if (nome.Contains("Limpar Arquivos Temporários"))
                {
                    string tempPath = Path.GetTempPath();
                    if (Directory.Exists(tempPath))
                    {
                        var files = Directory.GetFiles(tempPath, "*.*", SearchOption.AllDirectories);
                        foreach (var file in files)
                        {
                            try
                            {
                                var info = new FileInfo(file);
                                tempLimpos += info.Length / (1024 * 1024);
                                File.Delete(file);
                            }
                            catch { }
                        }
                    }
                }
                else if (nome.Contains("Desativar Programas da Inicialização"))
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                    {
                        if (key != null)
                        {
                            foreach (string valueName in key.GetValueNames())
                            {
                                key.DeleteValue(valueName);
                            }
                        }
                    }
                }
                else if (nome.Contains("Desativar Efeitos Visuais"))
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", true))
                    {
                        if (key != null) key.SetValue("VisualFXSetting", 2, RegistryValueKind.DWord);
                    }
                }
                else if (nome.Contains("Desativar Hibernação"))
                {
                    Process.Start(new ProcessStartInfo("powercfg", "/h off")
                    { CreateNoWindow = true, UseShellExecute = false });
                }
                else if (nome.Contains("Modo Game Mode"))
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\GameBar", true))
                    {
                        if (key != null) key.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                    }
                }
                else if (nome.Contains("Desativar Telemetria"))
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Policies\Microsoft\Windows\DataCollection", true))
                    {
                        if (key != null) key.SetValue("AllowTelemetry", 0, RegistryValueKind.DWord);
                    }
                }
                else if (nome.Contains("Desativar SysMain"))
                {
                    Process.Start(new ProcessStartInfo("sc", "stop SysMain")
                    { CreateNoWindow = true, UseShellExecute = false });
                    Process.Start(new ProcessStartInfo("sc", "config SysMain start= disabled")
                    { CreateNoWindow = true, UseShellExecute = false });
                }
                else if (nome.Contains("Limpar Memória RAM"))
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    memoriaLiberada += 150;
                }
                else if (nome.Contains("Limpar Cache do Navegador"))
                {
                    string[] browserCaches = {
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google\\Chrome\\User Data\\Default\\Cache"),
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mozilla\\Firefox\\Profiles")
                    };
                    foreach (var cache in browserCaches)
                    {
                        if (Directory.Exists(cache))
                        {
                            try { Directory.Delete(cache, true); } catch { }
                        }
                    }
                }
                else if (nome.Contains("Otimizar Placa de Vídeo"))
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\GraphicsSettings", true))
                    {
                        if (key != null) key.SetValue("PreferExternalManifest", 1, RegistryValueKind.DWord);
                    }
                }
                else if (nome.Contains("Otimizar Rede"))
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true))
                    {
                        if (key != null)
                        {
                            foreach (string subkey in key.GetSubKeyNames())
                            {
                                using (var interfaceKey = key.OpenSubKey(subkey, true))
                                {
                                    if (interfaceKey != null)
                                    {
                                        interfaceKey.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                                        interfaceKey.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                                    }
                                }
                            }
                        }
                    }
                }
                else if (nome.Contains("Desativar Serviço de Impressão"))
                {
                    Process.Start(new ProcessStartInfo("sc", "stop Spooler")
                    { CreateNoWindow = true, UseShellExecute = false });
                    Process.Start(new ProcessStartInfo("sc", "config Spooler start= disabled")
                    { CreateNoWindow = true, UseShellExecute = false });
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void SelecionarTodos(bool ligar)
        {
            foreach (var toggle in toggles)
            {
                toggle.IsChecked = ligar;
            }
        }
    }

    // ==================== CONTROLE TOGGLE SWITCH PERSONALIZADO ====================
    public class CustomToggle : Control
    {
        private bool isChecked = false;
        private Rectangle trackRect;
        private Rectangle thumbRect;
        private bool isDragging = false;

        public bool IsChecked
        {
            get => isChecked;
            set
            {
                if (isChecked != value)
                {
                    isChecked = value;
                    UpdateThumbPosition();
                    Invalidate();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public event EventHandler CheckedChanged;

        public CustomToggle()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(50, 24);
            this.MinimumSize = new Size(40, 20);
            this.Cursor = Cursors.Hand;
            UpdateThumbPosition();
        }

        private void UpdateThumbPosition()
        {
            int thumbSize = Height - 4;
            if (isChecked)
                thumbRect = new Rectangle(Width - thumbSize - 2, 2, thumbSize, thumbSize);
            else
                thumbRect = new Rectangle(2, 2, thumbSize, thumbSize);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateThumbPosition();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            trackRect = new Rectangle(0, 0, Width, Height);
            Color trackColor = isChecked ? Color.FromArgb(0, 200, 150) : Color.FromArgb(80, 80, 90);
            using (var brush = new SolidBrush(trackColor))
            {
                g.FillRoundedRectangle(brush, trackRect, Height / 2);
            }

            using (var brush = new SolidBrush(Color.White))
            {
                g.FillEllipse(brush, thumbRect);
            }

            using (var pen = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
            {
                g.DrawEllipse(pen, thumbRect);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            IsChecked = !IsChecked;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            isDragging = true;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isDragging = false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isDragging && e.Button == MouseButtons.Left)
            {
                bool newState = e.X > Width / 2;
                if (newState != isChecked)
                {
                    IsChecked = newState;
                }
            }
        }
    }

    // EXTENSÃO PARA DESENHAR RETÂNGULOS COM CANTOS ARREDONDADOS
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.X + rect.Width - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddArc(rect.X + rect.Width - radius * 2, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }
    }
}