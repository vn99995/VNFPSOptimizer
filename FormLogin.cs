using System;
using System.Drawing;
using System.Windows.Forms;
using VNFPSOptimizer.Licenciamento;
using System.Threading.Tasks;

namespace VNFPSOptimizer
{
    public partial class FormLogin : Form
    {
        private bool movendoJanela = false;
        private Point pontoInicial;

        // Referências aos controles que precisamos acessar
        private Panel pnlInferior;
        private Panel pnlInferiorCad;

        public FormLogin()
        {
            this.DoubleBuffered = true;
            ConfigurarJanela();
            CriarLayout();
        }

        private void ConfigurarJanela()
        {
            this.Text = "VN FPS OPTIMIZER";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(18, 18, 22);
            this.Size = new Size(480, 580);
            this.MinimumSize = new Size(450, 550);
        }

        private void MoverJanela_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                movendoJanela = true;
                pontoInicial = new Point(e.X, e.Y);
            }
        }

        private void MoverJanela_MouseMove(object sender, MouseEventArgs e)
        {
            if (movendoJanela)
            {
                Point novaPosicao = new Point(this.Left + (e.X - pontoInicial.X), this.Top + (e.Y - pontoInicial.Y));
                this.Location = novaPosicao;
            }
        }

        private void MoverJanela_MouseUp(object sender, MouseEventArgs e)
        {
            movendoJanela = false;
        }

        private void MinimizarJanela()
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void FecharJanela()
        {
            Application.Exit();
        }

        private void CriarLayout()
        {
            // ==========================================
            // PAINEL PRINCIPAL
            // ==========================================
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.FromArgb(28, 28, 35);
            this.Controls.Add(pnlPrincipal);

            // ==========================================
            // BARRA DE TÍTULO
            // ==========================================
            Panel pnlTitleBar = new Panel();
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Height = 40;
            pnlTitleBar.BackColor = Color.FromArgb(35, 35, 42);
            pnlTitleBar.MouseDown += MoverJanela_MouseDown;
            pnlTitleBar.MouseMove += MoverJanela_MouseMove;
            pnlTitleBar.MouseUp += MoverJanela_MouseUp;
            pnlPrincipal.Controls.Add(pnlTitleBar);

            // Título da janela
            Label lblTituloJanela = new Label();
            lblTituloJanela.Text = "VN FPS OPTIMIZER";
            lblTituloJanela.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloJanela.ForeColor = Color.FromArgb(200, 200, 200);
            lblTituloJanela.Location = new Point(15, 0);
            lblTituloJanela.Size = new Size(200, 40);
            lblTituloJanela.TextAlign = ContentAlignment.MiddleLeft;
            pnlTitleBar.Controls.Add(lblTituloJanela);

            // Botão Minimizar
            Button btnMinimizar = new Button();
            btnMinimizar.Text = "─";
            btnMinimizar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.BackColor = Color.Transparent;
            btnMinimizar.ForeColor = Color.FromArgb(180, 180, 180);
            btnMinimizar.Size = new Size(45, 40);
            btnMinimizar.Location = new Point(390, 0);
            btnMinimizar.Cursor = Cursors.Hand;
            btnMinimizar.Click += (s, e) => MinimizarJanela();
            btnMinimizar.MouseEnter += (s, e) => btnMinimizar.BackColor = Color.FromArgb(60, 60, 70);
            btnMinimizar.MouseLeave += (s, e) => btnMinimizar.BackColor = Color.Transparent;
            pnlTitleBar.Controls.Add(btnMinimizar);

            // Botão Fechar
            Button btnFechar = new Button();
            btnFechar.Text = "✕";
            btnFechar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.BackColor = Color.Transparent;
            btnFechar.ForeColor = Color.FromArgb(180, 180, 180);
            btnFechar.Size = new Size(45, 40);
            btnFechar.Location = new Point(435, 0);
            btnFechar.Cursor = Cursors.Hand;
            btnFechar.Click += (s, e) => FecharJanela();
            btnFechar.MouseEnter += (s, e) => btnFechar.BackColor = Color.FromArgb(200, 60, 60);
            btnFechar.MouseLeave += (s, e) => btnFechar.BackColor = Color.Transparent;
            pnlTitleBar.Controls.Add(btnFechar);

            // ==========================================
            // PAINEL DE CONTEÚDO
            // ==========================================
            Panel pnlConteudo = new Panel();
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.BackColor = Color.Transparent;
            pnlConteudo.Padding = new Padding(40, 20, 40, 30);
            pnlPrincipal.Controls.Add(pnlConteudo);

            // ==========================================
            // TELA DE LOGIN
            // ==========================================
            Panel pnlLoginContainer = new Panel();
            pnlLoginContainer.Dock = DockStyle.Fill;
            pnlLoginContainer.BackColor = Color.Transparent;
            pnlConteudo.Controls.Add(pnlLoginContainer);

            Panel pnlLogin = new Panel();
            pnlLogin.Size = new Size(360, 420);
            pnlLogin.BackColor = Color.Transparent;
            pnlLoginContainer.Controls.Add(pnlLogin);

            pnlLoginContainer.Resize += (s, e) =>
            {
                pnlLogin.Left = (pnlLoginContainer.Width - pnlLogin.Width) / 2;
                pnlLogin.Top = (pnlLoginContainer.Height - pnlLogin.Height) / 2;
            };

            TableLayoutPanel tlpLogin = new TableLayoutPanel();
            tlpLogin.Dock = DockStyle.Fill;
            tlpLogin.ColumnCount = 1;
            tlpLogin.RowCount = 10;
            tlpLogin.RowStyles.Clear();
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // Título
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));  // Subtítulo
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // Espaço
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Label Usuário
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Campo Usuário
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 15));  // Espaço
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Label Senha
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Campo Senha
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // Espaço
            tlpLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Restante
            pnlLogin.Controls.Add(tlpLogin);

            // Linha 0 - Título
            Label lblTituloLogin = new Label();
            lblTituloLogin.Text = "Bem-vindo de volta";
            lblTituloLogin.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTituloLogin.ForeColor = Color.White;
            lblTituloLogin.TextAlign = ContentAlignment.MiddleCenter;
            lblTituloLogin.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(lblTituloLogin, 0, 0);

            // Linha 1 - Subtítulo
            Label lblSubtituloLogin = new Label();
            lblSubtituloLogin.Text = "Faça login para continuar";
            lblSubtituloLogin.Font = new Font("Segoe UI", 11F);
            lblSubtituloLogin.ForeColor = Color.FromArgb(150, 150, 160);
            lblSubtituloLogin.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtituloLogin.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(lblSubtituloLogin, 0, 1);

            // Linha 3 - Label Usuário
            Label lblUsuario = new Label();
            lblUsuario.Text = "USUÁRIO";
            lblUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(180, 180, 190);
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;
            lblUsuario.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(lblUsuario, 0, 3);

            // Linha 4 - Campo Usuário
            TextBox txtUsuario = new TextBox();
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.BackColor = Color.FromArgb(40, 40, 48);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(txtUsuario, 0, 4);

            // Linha 6 - Label Senha
            Label lblSenha = new Label();
            lblSenha.Text = "SENHA";
            lblSenha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSenha.ForeColor = Color.FromArgb(180, 180, 190);
            lblSenha.TextAlign = ContentAlignment.MiddleCenter;
            lblSenha.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(lblSenha, 0, 6);

            // Linha 7 - Campo Senha
            TextBox txtSenha = new TextBox();
            txtSenha.Font = new Font("Segoe UI", 12F);
            txtSenha.BackColor = Color.FromArgb(40, 40, 48);
            txtSenha.ForeColor = Color.White;
            txtSenha.BorderStyle = BorderStyle.FixedSingle;
            txtSenha.PasswordChar = '●';
            txtSenha.Dock = DockStyle.Fill;
            tlpLogin.Controls.Add(txtSenha, 0, 7);

            // Linha 9 - Painel inferior
            pnlInferior = new Panel();
            pnlInferior.Dock = DockStyle.Fill;
            pnlInferior.BackColor = Color.Transparent;
            tlpLogin.Controls.Add(pnlInferior, 0, 9);

            Label lblStatusLogin = new Label();
            lblStatusLogin.Text = "";
            lblStatusLogin.Font = new Font("Segoe UI", 10F);
            lblStatusLogin.ForeColor = Color.FromArgb(255, 100, 100);
            lblStatusLogin.Dock = DockStyle.Bottom;
            lblStatusLogin.Height = 40;
            lblStatusLogin.TextAlign = ContentAlignment.MiddleCenter;
            pnlInferior.Controls.Add(lblStatusLogin);

            LinkLabel lnkCriarConta = new LinkLabel();
            lnkCriarConta.Text = "Não tem uma conta? Criar conta";
            lnkCriarConta.Font = new Font("Segoe UI", 11F);
            lnkCriarConta.LinkColor = Color.FromArgb(0, 180, 140);
            lnkCriarConta.Dock = DockStyle.Bottom;
            lnkCriarConta.Height = 35;
            lnkCriarConta.TextAlign = ContentAlignment.MiddleCenter;
            pnlInferior.Controls.Add(lnkCriarConta);

            Button btnEntrar = new Button();
            btnEntrar.Text = "ENTRAR";
            btnEntrar.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnEntrar.BackColor = Color.FromArgb(0, 180, 140);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Dock = DockStyle.Bottom;
            btnEntrar.Height = 50;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Cursor = Cursors.Hand;
            pnlInferior.Controls.Add(btnEntrar);

            Panel espacoBotao = new Panel();
            espacoBotao.Dock = DockStyle.Bottom;
            espacoBotao.Height = 15;
            pnlInferior.Controls.Add(espacoBotao);

            // ==========================================
            // TELA DE CADASTRO (mesmo padrão do login)
            // ==========================================
            Panel pnlCadastroContainer = new Panel();
            pnlCadastroContainer.Dock = DockStyle.Fill;
            pnlCadastroContainer.BackColor = Color.Transparent;
            pnlCadastroContainer.Visible = false;
            pnlConteudo.Controls.Add(pnlCadastroContainer);

            Panel pnlCadastro = new Panel();
            pnlCadastro.Size = new Size(360, 480);
            pnlCadastro.BackColor = Color.Transparent;
            pnlCadastroContainer.Controls.Add(pnlCadastro);

            pnlCadastroContainer.Resize += (s, e) =>
            {
                pnlCadastro.Left = (pnlCadastroContainer.Width - pnlCadastro.Width) / 2;
                pnlCadastro.Top = (pnlCadastroContainer.Height - pnlCadastro.Height) / 2;
            };

            TableLayoutPanel tlpCadastro = new TableLayoutPanel();
            tlpCadastro.Dock = DockStyle.Fill;
            tlpCadastro.ColumnCount = 1;
            tlpCadastro.RowCount = 12;
            tlpCadastro.RowStyles.Clear();
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Título
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));  // Subtítulo
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 15));  // Espaço
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Label Usuário
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Campo Usuário
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // Espaço
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Label Email
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Campo Email
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // Espaço
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Label Senha
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Campo Senha
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Restante
            pnlCadastro.Controls.Add(tlpCadastro);

            // Linha 0 - Título
            Label lblTituloCadastro = new Label();
            lblTituloCadastro.Text = "Criar conta";
            lblTituloCadastro.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTituloCadastro.ForeColor = Color.White;
            lblTituloCadastro.TextAlign = ContentAlignment.MiddleCenter;
            lblTituloCadastro.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(lblTituloCadastro, 0, 0);

            // Linha 1 - Subtítulo
            Label lblSubtituloCadastro = new Label();
            lblSubtituloCadastro.Text = "Preencha os dados para começar";
            lblSubtituloCadastro.Font = new Font("Segoe UI", 11F);
            lblSubtituloCadastro.ForeColor = Color.FromArgb(150, 150, 160);
            lblSubtituloCadastro.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtituloCadastro.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(lblSubtituloCadastro, 0, 1);

            // Linha 3 - Label Usuário
            Label lblUsuarioCad = new Label();
            lblUsuarioCad.Text = "USUÁRIO";
            lblUsuarioCad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsuarioCad.ForeColor = Color.FromArgb(180, 180, 190);
            lblUsuarioCad.TextAlign = ContentAlignment.MiddleCenter;
            lblUsuarioCad.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(lblUsuarioCad, 0, 3);

            // Linha 4 - Campo Usuário
            TextBox txtUsuarioCad = new TextBox();
            txtUsuarioCad.Font = new Font("Segoe UI", 12F);
            txtUsuarioCad.BackColor = Color.FromArgb(40, 40, 48);
            txtUsuarioCad.ForeColor = Color.White;
            txtUsuarioCad.BorderStyle = BorderStyle.FixedSingle;
            txtUsuarioCad.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(txtUsuarioCad, 0, 4);

            // Linha 6 - Label Email
            Label lblEmail = new Label();
            lblEmail.Text = "E-MAIL (OPCIONAL)";
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(180, 180, 190);
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            lblEmail.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(lblEmail, 0, 6);

            // Linha 7 - Campo Email
            TextBox txtEmail = new TextBox();
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.BackColor = Color.FromArgb(40, 40, 48);
            txtEmail.ForeColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(txtEmail, 0, 7);

            // Linha 9 - Label Senha
            Label lblSenhaCad = new Label();
            lblSenhaCad.Text = "SENHA";
            lblSenhaCad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSenhaCad.ForeColor = Color.FromArgb(180, 180, 190);
            lblSenhaCad.TextAlign = ContentAlignment.MiddleCenter;
            lblSenhaCad.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(lblSenhaCad, 0, 9);

            // Linha 10 - Campo Senha
            TextBox txtSenhaCad = new TextBox();
            txtSenhaCad.Font = new Font("Segoe UI", 12F);
            txtSenhaCad.BackColor = Color.FromArgb(40, 40, 48);
            txtSenhaCad.ForeColor = Color.White;
            txtSenhaCad.BorderStyle = BorderStyle.FixedSingle;
            txtSenhaCad.PasswordChar = '●';
            txtSenhaCad.Dock = DockStyle.Fill;
            tlpCadastro.Controls.Add(txtSenhaCad, 0, 10);

            // Linha 11 - Painel inferior
            pnlInferiorCad = new Panel();
            pnlInferiorCad.Dock = DockStyle.Fill;
            pnlInferiorCad.BackColor = Color.Transparent;
            tlpCadastro.Controls.Add(pnlInferiorCad, 0, 11);

            Label lblStatusCadastro = new Label();
            lblStatusCadastro.Text = "";
            lblStatusCadastro.Font = new Font("Segoe UI", 10F);
            lblStatusCadastro.ForeColor = Color.FromArgb(255, 100, 100);
            lblStatusCadastro.Dock = DockStyle.Bottom;
            lblStatusCadastro.Height = 40;
            lblStatusCadastro.TextAlign = ContentAlignment.MiddleCenter;
            pnlInferiorCad.Controls.Add(lblStatusCadastro);

            LinkLabel lnkVoltarLogin = new LinkLabel();
            lnkVoltarLogin.Text = "← Voltar para o login";
            lnkVoltarLogin.Font = new Font("Segoe UI", 11F);
            lnkVoltarLogin.LinkColor = Color.FromArgb(0, 180, 140);
            lnkVoltarLogin.Dock = DockStyle.Bottom;
            lnkVoltarLogin.Height = 35;
            lnkVoltarLogin.TextAlign = ContentAlignment.MiddleCenter;
            pnlInferiorCad.Controls.Add(lnkVoltarLogin);

            Button btnCriarConta = new Button();
            btnCriarConta.Text = "CRIAR CONTA";
            btnCriarConta.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCriarConta.BackColor = Color.FromArgb(0, 180, 140);
            btnCriarConta.ForeColor = Color.White;
            btnCriarConta.Dock = DockStyle.Bottom;
            btnCriarConta.Height = 50;
            btnCriarConta.FlatStyle = FlatStyle.Flat;
            btnCriarConta.Cursor = Cursors.Hand;
            pnlInferiorCad.Controls.Add(btnCriarConta);

            Panel espacoBotaoCad = new Panel();
            espacoBotaoCad.Dock = DockStyle.Bottom;
            espacoBotaoCad.Height = 15;
            pnlInferiorCad.Controls.Add(espacoBotaoCad);

            // ==========================================
            // EVENTOS
            // ==========================================
            
            // Login
            txtUsuario.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) Login(txtUsuario, txtSenha, lblStatusLogin, btnEntrar); };
            txtSenha.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) Login(txtUsuario, txtSenha, lblStatusLogin, btnEntrar); };
            btnEntrar.Click += (s, e) => Login(txtUsuario, txtSenha, lblStatusLogin, btnEntrar);

            // Cadastro
            txtUsuarioCad.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) Cadastro(txtUsuarioCad, txtEmail, txtSenhaCad, lblStatusCadastro, btnCriarConta); };
            txtSenhaCad.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) Cadastro(txtUsuarioCad, txtEmail, txtSenhaCad, lblStatusCadastro, btnCriarConta); };
            btnCriarConta.Click += (s, e) => Cadastro(txtUsuarioCad, txtEmail, txtSenhaCad, lblStatusCadastro, btnCriarConta);

            // Trocar telas
            lnkCriarConta.Click += (s, e) =>
            {
                pnlLoginContainer.Visible = false;
                pnlCadastroContainer.Visible = true;
                txtUsuarioCad.Clear();
                txtEmail.Clear();
                txtSenhaCad.Clear();
                lblStatusCadastro.Text = "";
                txtUsuarioCad.Focus();
            };

            lnkVoltarLogin.Click += (s, e) =>
            {
                pnlCadastroContainer.Visible = false;
                pnlLoginContainer.Visible = true;
                txtUsuario.Clear();
                txtSenha.Clear();
                lblStatusLogin.Text = "";
                txtUsuario.Focus();
            };
        }

        // ==========================================
        // FUNÇÃO DE LOGIN COM VERIFICAÇÃO
        // ==========================================
        private async void Login(TextBox txtUsuario, TextBox txtSenha, Label lblStatus, Button btnEntrar)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                lblStatus.Text = "❌ Preencha usuário e senha!";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            // Desabilitar botão durante verificação
            btnEntrar.Enabled = false;
            btnEntrar.Text = "VERIFICANDO...";
            lblStatus.Text = "🔄 Verificando conta...";
            lblStatus.ForeColor = Color.FromArgb(255, 200, 100);

            try
            {
                string hardwareId = Hardware.ObterHardwareId();
                
                // Buscar conta local
                var conta = GerenciadorContas.BuscarConta(usuario, senha);
                
                if (conta == null)
                {
                    lblStatus.Text = "❌ Usuário ou senha incorretos!";
                    lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                    btnEntrar.Enabled = true;
                    btnEntrar.Text = "ENTRAR";
                    return;
                }

                // Verificar se o hardware bate
                if (!GerenciadorContas.VerificarHardware(usuario, hardwareId))
                {
                    lblStatus.Text = "❌ Esta conta está vinculada a outro computador!";
                    lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                    btnEntrar.Enabled = true;
                    btnEntrar.Text = "ENTRAR";
                    return;
                }

                // Verificar se foi aprovado no Discord (GitHub Gist)
                lblStatus.Text = "🔄 Verificando aprovação no Discord...";
                bool aprovado = await VerificadorAprovacao.EstaAprovado(usuario);
                
                if (!aprovado)
                {
                    lblStatus.Text = "⏳ Conta aguardando aprovação no Discord!\nEntre em contato com o suporte.";
                    lblStatus.ForeColor = Color.FromArgb(255, 200, 100);
                    btnEntrar.Enabled = true;
                    btnEntrar.Text = "ENTRAR";
                    return;
                }

                // Tudo certo!
                lblStatus.Text = "✅ Login realizado com sucesso!";
                lblStatus.ForeColor = Color.FromArgb(0, 200, 150);
                
                // Notificar Discord que alguém aprovado logou
                await DiscordNotificador.EnviarLoginAprovado(usuario);
                
                await Task.Delay(500);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Erro: {ex.Message}";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                btnEntrar.Enabled = true;
                btnEntrar.Text = "ENTRAR";
            }
        }

        // ==========================================
        // FUNÇÃO DE CADASTRO COM NOTIFICAÇÃO
        // ==========================================
        private async void Cadastro(TextBox txtUsuario, TextBox txtEmail, TextBox txtSenha, Label lblStatus, Button btnCriarConta)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(usuario))
            {
                lblStatus.Text = "❌ Digite um usuário!";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            if (string.IsNullOrEmpty(senha))
            {
                lblStatus.Text = "❌ Digite uma senha!";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            if (senha.Length < 4)
            {
                lblStatus.Text = "❌ A senha deve ter no mínimo 4 caracteres!";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            // Desabilitar botão durante cadastro
            btnCriarConta.Enabled = false;
            btnCriarConta.Text = "CRIANDO...";
            lblStatus.Text = "🔄 Criando conta...";
            lblStatus.ForeColor = Color.FromArgb(255, 200, 100);

            try
            {
                string hardwareId = Hardware.ObterHardwareId();
                
                // Criar conta local
                bool criado = GerenciadorContas.CriarConta(usuario, senha, hardwareId);
                
                if (!criado)
                {
                    lblStatus.Text = "❌ Usuário já existe! Escolha outro.";
                    lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                    btnCriarConta.Enabled = true;
                    btnCriarConta.Text = "CRIAR CONTA";
                    return;
                }

                // Enviar notificação para o Discord
                lblStatus.Text = "📨 Enviando notificação para o Discord...";
                string nomePC = Environment.MachineName;
                string ip = "Não disponível";
                
                await DiscordNotificador.EnviarNovoCadastro(usuario, hardwareId, nomePC, ip);
                
                lblStatus.Text = "✅ Conta criada! Aguarde aprovação no Discord.\nVocê será notificado quando for aprovado.";
                lblStatus.ForeColor = Color.FromArgb(0, 200, 150);
                
                txtUsuario.Clear();
                txtEmail.Clear();
                txtSenha.Clear();
                
                btnCriarConta.Enabled = true;
                btnCriarConta.Text = "CRIAR CONTA";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Erro: {ex.Message}";
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                btnCriarConta.Enabled = true;
                btnCriarConta.Text = "CRIAR CONTA";
            }
        }
    }
}