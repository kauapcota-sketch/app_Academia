using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vendas
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = "Kaua";
            string senha = "123";

            if (txbusuario.Text == usuario && txbSenha.Text == senha)
            {
                this.Visible = false;
                MessageBox.Show("Logado com sucesso");
                frmTelaInicial paginaInicial = new frmTelaInicial();
                paginaInicial.ShowDialog();
            }

            else
            {
                MessageBox.Show("Usuário ou senha incorretos. Tente novamente");
            }

        }
    }
}
