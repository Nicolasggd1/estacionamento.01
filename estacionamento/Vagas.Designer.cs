namespace estacionamento
{
    partial class Vagas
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
            btnAdicionar = new Button();
            cmbVagas = new ComboBox();
            btnTarifa = new Button();
            dgvVagas = new DataGridView();
            btnExcluir = new Button();
            label1 = new Label();
            btnEditar1 = new Button();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVagas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(22, 381);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(176, 30);
            btnAdicionar.TabIndex = 0;
            btnAdicionar.Text = "Adicionar veículo/cliente";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // cmbVagas
            // 
            cmbVagas.BackColor = SystemColors.InactiveCaptionText;
            cmbVagas.FormattingEnabled = true;
            cmbVagas.Location = new Point(48, 202);
            cmbVagas.Name = "cmbVagas";
            cmbVagas.Size = new Size(580, 23);
            cmbVagas.TabIndex = 1;
            cmbVagas.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnTarifa
            // 
            btnTarifa.Location = new Point(671, 381);
            btnTarifa.Name = "btnTarifa";
            btnTarifa.Size = new Size(93, 30);
            btnTarifa.TabIndex = 3;
            btnTarifa.Text = "Calcular Tarifa";
            btnTarifa.UseVisualStyleBackColor = true;
            btnTarifa.Click += btnTarifa_Click;
            // 
            // dgvVagas
            // 
            dgvVagas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVagas.BackgroundColor = SystemColors.ButtonHighlight;
            dgvVagas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVagas.Location = new Point(12, 105);
            dgvVagas.Name = "dgvVagas";
            dgvVagas.Size = new Size(776, 231);
            dgvVagas.TabIndex = 4;
            dgvVagas.CellContentClick += dgvVagas_CellContentClick;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = SystemColors.ActiveCaptionText;
            btnExcluir.ForeColor = SystemColors.ButtonHighlight;
            btnExcluir.ImageAlign = ContentAlignment.BottomRight;
            btnExcluir.Location = new Point(267, 381);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 30);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(193, 43);
            label1.Name = "label1";
            label1.Size = new Size(381, 37);
            label1.TabIndex = 6;
            label1.Text = "GERENCIAMENTO DE VAGAS";
            // 
            // btnEditar1
            // 
            btnEditar1.Location = new Point(437, 388);
            btnEditar1.Name = "btnEditar1";
            btnEditar1.Size = new Size(75, 23);
            btnEditar1.TabIndex = 8;
            btnEditar1.Text = "Editar";
            btnEditar1.UseVisualStyleBackColor = true;
            btnEditar1.Click += btnEditar1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Captura_de_tela_2025_07_10_105954;
            pictureBox2.Location = new Point(650, -1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 20;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(538, 416);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 21;
            label2.Text = "label2";
            // 
            // Vagas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(btnEditar1);
            Controls.Add(label1);
            Controls.Add(btnExcluir);
            Controls.Add(dgvVagas);
            Controls.Add(btnTarifa);
            Controls.Add(cmbVagas);
            Controls.Add(btnAdicionar);
            Name = "Vagas";
            Text = "Vagas";
            Load += Vagas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVagas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdicionar;
        private ComboBox cmbVagas;
        private Button btnTarifa;
        private DataGridView dgvVagas;
        private Button btnExcluir;
        private DataGridViewButtonColumn Column1;
        private Button btnEditar;
        private Label label1;
        private Button btnEditar1;
        private PictureBox pictureBox2;
        private Label label2;
    }
}