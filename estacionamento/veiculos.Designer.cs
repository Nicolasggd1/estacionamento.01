namespace estacionamento
{
    partial class veiculos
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtModelo = new TextBox();
            txtCor = new TextBox();
            txtPlaca = new TextBox();
            txtResponsavel = new TextBox();
            btnCadastrar = new Button();
            btnVoltar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            cmbClienteID = new Guna.UI2.WinForms.Guna2ComboBox();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            cmbVagas = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(12, 45);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(100, 23);
            txtModelo.TabIndex = 0;
            // 
            // txtCor
            // 
            txtCor.Location = new Point(12, 82);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(100, 23);
            txtCor.TabIndex = 1;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(12, 127);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(100, 23);
            txtPlaca.TabIndex = 2;
            // 
            // txtResponsavel
            // 
            txtResponsavel.Location = new Point(12, 166);
            txtResponsavel.Name = "txtResponsavel";
            txtResponsavel.Size = new Size(100, 23);
            txtResponsavel.TabIndex = 4;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(357, 385);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 5;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(357, 415);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 6;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(139, 53);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 7;
            label1.Text = "Modelo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(139, 90);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 8;
            label2.Text = "Cor";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(139, 135);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 9;
            label3.Text = "Placa";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(139, 174);
            label5.Name = "label5";
            label5.Size = new Size(131, 15);
            label5.TabIndex = 11;
            label5.Text = "Responsavel pela busca";
            // 
            // cmbClienteID
            // 
            cmbClienteID.BackColor = Color.Transparent;
            cmbClienteID.CustomizableEdges = customizableEdges1;
            cmbClienteID.DrawMode = DrawMode.OwnerDrawFixed;
            cmbClienteID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClienteID.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbClienteID.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbClienteID.Font = new Font("Segoe UI", 10F);
            cmbClienteID.ForeColor = Color.FromArgb(68, 88, 112);
            cmbClienteID.ItemHeight = 30;
            cmbClienteID.Location = new Point(263, 45);
            cmbClienteID.Name = "cmbClienteID";
            cmbClienteID.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbClienteID.Size = new Size(380, 36);
            cmbClienteID.TabIndex = 12;
            cmbClienteID.SelectedIndexChanged += guna2ComboBox1_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Captura_de_tela_2025_07_10_105954;
            pictureBox1.Location = new Point(649, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(165, 220);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 20;
            label4.Text = "Vaga";
            // 
            // cmbVagas
            // 
            cmbVagas.FormattingEnabled = true;
            cmbVagas.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            cmbVagas.Location = new Point(12, 220);
            cmbVagas.Name = "cmbVagas";
            cmbVagas.Size = new Size(121, 23);
            cmbVagas.TabIndex = 22;
            cmbVagas.SelectedIndexChanged += cmbVagas_SelectedIndexChanged;
            // 
            // veiculos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbVagas);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(cmbClienteID);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnVoltar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtResponsavel);
            Controls.Add(txtPlaca);
            Controls.Add(txtCor);
            Controls.Add(txtModelo);
            ForeColor = SystemColors.ControlText;
            Name = "veiculos";
            Text = "veiculos";
            FormClosed += veiculos_FormClosed;
            Load += veiculos_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtModelo;
        private TextBox txtCor;
        private TextBox txtPlaca;
        private TextBox txtResponsavel;
        private Button btnCadastrar;
        private Button btnVoltar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClienteID;
        private PictureBox pictureBox1;
        private Label label4;
        private ComboBox cmbVagas;
    }
}