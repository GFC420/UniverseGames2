using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UniverseGames.UI.Models;
using UniverseGames.UI.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace UniverseGames.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private bool EmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // 1. Validação de formato de e-mail
            if (!EmailValido(txtEmail.Text))
            {
                MessageBox.Show("O formato do e-mail é inválido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validação simples de preenchimento (ajuste txtSenha para o nome do seu campo)
            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Por favor, informe a senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Lógica para trocar de tela
            try
            {
                // NOTA: Aqui você faria a verificação real no banco. 
                // Se o login for bem-sucedido:

                // Instancia o seu formulário principal
                frmPrincipal principal = new frmPrincipal();

                // Mostra o formulário principal
                principal.Show();

                // Esconde o formulário de login atual
                this.Hide();

                // Opcional: Se quiser que o app feche totalmente ao fechar o principal
                principal.FormClosed += (s, args) => this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao tentar conectar: {ex.Message}", "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}