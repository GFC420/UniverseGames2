using System;
using System.Windows.Forms;

namespace UniverseGames.UI
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void carregarUserControl(UserControl uc)
        {
            // Usando o nome do painel central que está no seu Designer
            guna2CustomGradientPanel1.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            guna2CustomGradientPanel1.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnJogos_Click(object sender, EventArgs e)
        {
            carregarUserControl(new UcJogo());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            carregarUserControl(new UcUsuarios());
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            carregarUserControl(new UcProdutos());
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // Verifique se este método existe dentro da classe frmPrincipal
        public void AbrirNovoJogo()
        {
            carregarUserControl(new UcJogo());
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            // Tela inicial padrão
            carregarUserControl(new UcProdutos());
        }
    }
}