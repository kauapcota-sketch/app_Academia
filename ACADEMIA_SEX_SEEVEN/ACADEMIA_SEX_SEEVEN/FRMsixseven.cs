namespace ACADEMIA_SEX_SEEVEN
{
    public partial class FRMsixseven : Form
    {
        public FRMsixseven()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void entrar_Click(object sender, EventArgs e)
        {
            form_2 FM = new form_2();
            FM.Show();
        }
    }
    private void btn_entrar_Click(object sender, EventArgs e)
        {
            String usuario = "Kaua";
            String senha = "123";

            if (txUsuario.Text == usuario && txSenha.Text == senha)
            {
                MessageBox.Show("Logado com suscesso!");
                form_2 FM = new form_2();
                FM.ShowDialog();
            }
            else
            {
                MessageBox.Show("Loguin cancelado");
            }
        }
