namespace estacionamento
{
    partial class CadastrCLiente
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtNome = new TextBox();
            txtCpf = new TextBox();
            txtEmail = new TextBox();
            txtTelefone = new TextBox();
            btnCadastrar = new Button();
            dtpHorario = new DateTimePicker();
            btnVoltar = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(28, 41);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(11, 86);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 1;
            label2.Text = "Horario de entrada:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(45, 124);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 2;
            label3.Text = "CPF:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(33, 166);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 4;
            label5.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(11, 213);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 5;
            label6.Text = "Telefone:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(93, 38);
            txtNome.Margin = new Padding(2);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(106, 23);
            txtNome.TabIndex = 7;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(93, 124);
            txtCpf.Margin = new Padding(2);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(106, 23);
            txtCpf.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(93, 162);
            txtEmail.Margin = new Padding(2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(106, 23);
            txtEmail.TabIndex = 11;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(93, 210);
            txtTelefone.Margin = new Padding(2);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(106, 23);
            txtTelefone.TabIndex = 12;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(418, 166);
            btnCadastrar.Margin = new Padding(2);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(78, 20);
            btnCadastrar.TabIndex = 14;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // dtpHorario
            // 
            dtpHorario.Location = new Point(203, 83);
            dtpHorario.Margin = new Padding(2);
            dtpHorario.Name = "dtpHorario";
            dtpHorario.Size = new Size(250, 23);
            dtpHorario.TabIndex = 15;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(418, 223);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 16;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Captura_de_tela_2025_07_10_105954;
            pictureBox2.Location = new Point(496, -4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // CadastrCLiente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(646, 346);
            Controls.Add(pictureBox2);
            Controls.Add(btnVoltar);
            Controls.Add(dtpHorario);
            Controls.Add(btnCadastrar);
            Controls.Add(txtTelefone);
            Controls.Add(txtEmail);
            Controls.Add(txtCpf);
            Controls.Add(txtNome);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "CadastrCLiente";
            Text = " ";
            FormClosing += CadastrCLiente_FormClosing;
            FormClosed += CadastrCLiente_FormClosed;
            Load += CadastrCLiente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNome;
        private TextBox txtHorarioEntrada;
        private TextBox txtCpf;
        private TextBox txtEmail;
        private TextBox txtTelefone;
        private TextBox txtVeiculo;
        private Button btnCadastrar;
        private DateTimePicker dtpHorario;
        private Button btnVoltar;
        private PictureBox pictureBox2;
    }
}