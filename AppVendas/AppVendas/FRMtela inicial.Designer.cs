namespace AppVendas
{
    partial class tela_inicial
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
            LBLusuario = new Label();
            TXTusuario = new TextBox();
            LBLsenha = new Label();
            TXTsenha = new TextBox();
            BTNentrar = new Button();
            SuspendLayout();
            // 
            // LBLusuario
            // 
            LBLusuario.AutoSize = true;
            LBLusuario.BackColor = SystemColors.ActiveCaptionText;
            LBLusuario.ForeColor = SystemColors.ButtonHighlight;
            LBLusuario.Location = new Point(442, 274);
            LBLusuario.Name = "LBLusuario";
            LBLusuario.Size = new Size(50, 15);
            LBLusuario.TabIndex = 0;
            LBLusuario.Text = "Usuário:";
            LBLusuario.Click += this.LBLusuario_Click;
            // 
            // TXTusuario
            // 
            TXTusuario.Location = new Point(442, 292);
            TXTusuario.Name = "TXTusuario";
            TXTusuario.Size = new Size(100, 23);
            TXTusuario.TabIndex = 1;
            TXTusuario.TextChanged += this.TXTusuario_TextChanged;
            // 
            // LBLsenha
            // 
            LBLsenha.AutoSize = true;
            LBLsenha.BackColor = SystemColors.ActiveCaptionText;
            LBLsenha.ForeColor = SystemColors.ButtonHighlight;
            LBLsenha.Location = new Point(442, 318);
            LBLsenha.Name = "LBLsenha";
            LBLsenha.Size = new Size(42, 15);
            LBLsenha.TabIndex = 2;
            LBLsenha.Text = "Senha:";
            LBLsenha.Click += this.LBLsenha_Click;
            // 
            // TXTsenha
            // 
            TXTsenha.Location = new Point(442, 336);
            TXTsenha.Name = "TXTsenha";
            TXTsenha.Size = new Size(100, 23);
            TXTsenha.TabIndex = 3;
            TXTsenha.TextChanged += this.TXTsenha_TextChanged;
            // 
            // BTNentrar
            // 
            BTNentrar.BackColor = Color.DarkSlateBlue;
            BTNentrar.BackgroundImageLayout = ImageLayout.Zoom;
            BTNentrar.FlatStyle = FlatStyle.System;
            BTNentrar.Location = new Point(453, 379);
            BTNentrar.Name = "BTNentrar";
            BTNentrar.Size = new Size(75, 23);
            BTNentrar.TabIndex = 4;
            BTNentrar.Text = "Entrar!";
            BTNentrar.UseVisualStyleBackColor = false;
            BTNentrar.Click += this.BTNentrar_Click;
            // 
            // tela_inicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.I_Will_Design_A_Unique_Modern_Minimalist_Logo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(983, 461);
            Controls.Add(BTNentrar);
            Controls.Add(TXTsenha);
            Controls.Add(LBLsenha);
            Controls.Add(TXTusuario);
            Controls.Add(LBLusuario);
            Name = "tela_inicial";
            Text = "tela_inicial";
            Load += this.tela_inicial_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LBLusuario;
        private TextBox TXTusuario;
        private Label LBLsenha;
        private TextBox TXTsenha;
        private Button BTNentrar;
    }
}