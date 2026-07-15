namespace vendas
{
    partial class frmlogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUsuário = new Label();
            button1 = new Button();
            txbusuario = new TextBox();
            txbSenha = new TextBox();
            txtsenha = new Label();
            linkLabel1 = new LinkLabel();
            SuspendLayout();
            // 
            // txtUsuário
            // 
            txtUsuário.AutoSize = true;
            txtUsuário.BackColor = SystemColors.ActiveCaptionText;
            txtUsuário.ForeColor = SystemColors.ButtonHighlight;
            txtUsuário.Location = new Point(349, 273);
            txtUsuário.Name = "txtUsuário";
            txtUsuário.Size = new Size(50, 15);
            txtUsuário.TabIndex = 0;
            txtUsuário.Text = "Usuário:";
            // 
            // button1
            // 
            button1.Location = new Point(360, 384);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Entrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txbusuario
            // 
            txbusuario.Location = new Point(349, 291);
            txbusuario.Name = "txbusuario";
            txbusuario.Size = new Size(100, 23);
            txbusuario.TabIndex = 2;
            // 
            // txbSenha
            // 
            txbSenha.Location = new Point(349, 342);
            txbSenha.Name = "txbSenha";
            txbSenha.Size = new Size(100, 23);
            txbSenha.TabIndex = 4;
            // 
            // txtsenha
            // 
            txtsenha.AutoSize = true;
            txtsenha.BackColor = SystemColors.ActiveCaptionText;
            txtsenha.ForeColor = SystemColors.ButtonHighlight;
            txtsenha.Location = new Point(349, 324);
            txtsenha.Name = "txtsenha";
            txtsenha.Size = new Size(42, 15);
            txtsenha.TabIndex = 3;
            txtsenha.Text = "Senha:";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = SystemColors.ActiveCaptionText;
            linkLabel1.LinkColor = Color.Purple;
            linkLabel1.Location = new Point(321, 426);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(159, 15);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Não tem conta? Cadastre-se!";
            // 
            // frmlogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.I_Will_Design_A_Unique_Modern_Minimalist_Logo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(linkLabel1);
            Controls.Add(txbSenha);
            Controls.Add(txtsenha);
            Controls.Add(txbusuario);
            Controls.Add(button1);
            Controls.Add(txtUsuário);
            Name = "frmlogin";
            Text = "frmlogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtUsuário;
        private Button button1;
        private TextBox txbusuario;
        private TextBox txbSenha;
        private Label txtsenha;
        private LinkLabel linkLabel1;
    }
}