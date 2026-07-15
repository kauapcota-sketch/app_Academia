namespace vendas
{
    partial class fmrCadastro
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
            dataGridView1 = new DataGridView();
            gbcadastro = new GroupBox();
            txtEndereço = new TextBox();
            label2 = new Label();
            txtsenha = new TextBox();
            lbsenha = new Label();
            txtUsuario = new TextBox();
            lbUsuario = new Label();
            cdEntrar = new Button();
            cdSair = new Button();
            cdAtualizar = new Button();
            gbID = new GroupBox();
            cbSalvar = new CheckBox();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            gbcadastro.SuspendLayout();
            gbID.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(488, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(289, 412);
            dataGridView1.TabIndex = 0;
            // 
            // gbcadastro
            // 
            gbcadastro.Controls.Add(txtEndereço);
            gbcadastro.Controls.Add(label2);
            gbcadastro.Controls.Add(txtsenha);
            gbcadastro.Controls.Add(lbsenha);
            gbcadastro.Controls.Add(txtUsuario);
            gbcadastro.Controls.Add(lbUsuario);
            gbcadastro.Location = new Point(35, 26);
            gbcadastro.Name = "gbcadastro";
            gbcadastro.Size = new Size(400, 222);
            gbcadastro.TabIndex = 1;
            gbcadastro.TabStop = false;
            gbcadastro.Text = "cadastro";
            // 
            // txtEndereço
            // 
            txtEndereço.Location = new Point(15, 167);
            txtEndereço.Name = "txtEndereço";
            txtEndereço.Size = new Size(369, 23);
            txtEndereço.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 149);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 5;
            label2.Text = "Endereço";
            // 
            // txtsenha
            // 
            txtsenha.Location = new Point(15, 109);
            txtsenha.Name = "txtsenha";
            txtsenha.Size = new Size(369, 23);
            txtsenha.TabIndex = 4;
            // 
            // lbsenha
            // 
            lbsenha.AutoSize = true;
            lbsenha.Location = new Point(11, 91);
            lbsenha.Name = "lbsenha";
            lbsenha.Size = new Size(39, 15);
            lbsenha.TabIndex = 3;
            lbsenha.Text = "Senha";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(15, 48);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(369, 23);
            txtUsuario.TabIndex = 2;
            // 
            // lbUsuario
            // 
            lbUsuario.AutoSize = true;
            lbUsuario.Location = new Point(15, 30);
            lbUsuario.Name = "lbUsuario";
            lbUsuario.Size = new Size(87, 15);
            lbUsuario.TabIndex = 0;
            lbUsuario.Text = "Gmail/Número";
            // 
            // cdEntrar
            // 
            cdEntrar.BackColor = Color.Transparent;
            cdEntrar.BackgroundImage = Properties.Resources._5b29ef79922410b6979b00b924bf14b0;
            cdEntrar.BackgroundImageLayout = ImageLayout.Zoom;
            cdEntrar.Location = new Point(35, 269);
            cdEntrar.Name = "cdEntrar";
            cdEntrar.Size = new Size(106, 98);
            cdEntrar.TabIndex = 2;
            cdEntrar.UseVisualStyleBackColor = false;
            // 
            // cdSair
            // 
            cdSair.BackgroundImage = Properties.Resources._62ab5b67fac86b3596d8673a56dd8c64;
            cdSair.BackgroundImageLayout = ImageLayout.Zoom;
            cdSair.Location = new Point(175, 269);
            cdSair.Name = "cdSair";
            cdSair.Size = new Size(106, 98);
            cdSair.TabIndex = 3;
            cdSair.UseVisualStyleBackColor = true;
            // 
            // cdAtualizar
            // 
            cdAtualizar.BackColor = Color.FromArgb(192, 255, 255);
            cdAtualizar.BackgroundImage = Properties.Resources.b917353ad9053bf7fa58ab1a44bc180e;
            cdAtualizar.BackgroundImageLayout = ImageLayout.Zoom;
            cdAtualizar.Location = new Point(319, 269);
            cdAtualizar.Name = "cdAtualizar";
            cdAtualizar.Size = new Size(106, 98);
            cdAtualizar.TabIndex = 4;
            cdAtualizar.UseVisualStyleBackColor = false;
            // 
            // gbID
            // 
            gbID.Controls.Add(cbSalvar);
            gbID.Controls.Add(checkBox1);
            gbID.Location = new Point(39, 377);
            gbID.Name = "gbID";
            gbID.Size = new Size(396, 61);
            gbID.TabIndex = 5;
            gbID.TabStop = false;
            gbID.Text = "ID";
            // 
            // cbSalvar
            // 
            cbSalvar.AutoSize = true;
            cbSalvar.Location = new Point(16, 23);
            cbSalvar.Name = "cbSalvar";
            cbSalvar.Size = new Size(57, 19);
            cbSalvar.TabIndex = 0;
            cbSalvar.Text = "Salvar";
            cbSalvar.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(293, 23);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(57, 19);
            checkBox1.TabIndex = 1;
            checkBox1.Text = "Salvar";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // fmrCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(811, 455);
            Controls.Add(gbID);
            Controls.Add(cdAtualizar);
            Controls.Add(cdSair);
            Controls.Add(cdEntrar);
            Controls.Add(gbcadastro);
            Controls.Add(dataGridView1);
            Name = "fmrCadastro";
            Text = "fmrCadastro";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            gbcadastro.ResumeLayout(false);
            gbcadastro.PerformLayout();
            gbID.ResumeLayout(false);
            gbID.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox gbcadastro;
        private Button cdEntrar;
        private Button cdSair;
        private Button cdAtualizar;
        private GroupBox gbID;
        private Label lbUsuario;
        private TextBox txtUsuario;
        private CheckBox checkBox1;
        private CheckBox cbSalvar;
        private TextBox txtsenha;
        private Label lbsenha;
        private TextBox txtEndereço;
        private Label label2;
    }
}