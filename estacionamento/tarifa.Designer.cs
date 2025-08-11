namespace estacionamento
{
    partial class tarifa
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
            btnCalcular = new Button();
            dtpSaida = new DateTimePicker();
            dtpEntrada = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblResultado = new Label();
            btnVoltar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(421, 336);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(69, 24);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // dtpSaida
            // 
            dtpSaida.CustomFormat = "dd/MM/yyyy      HH:mm";
            dtpSaida.Font = new Font("Segoe UI", 12F);
            dtpSaida.Format = DateTimePickerFormat.Custom;
            dtpSaida.Location = new Point(353, 222);
            dtpSaida.Name = "dtpSaida";
            dtpSaida.ShowUpDown = true;
            dtpSaida.Size = new Size(200, 29);
            dtpSaida.TabIndex = 1;
            // 
            // dtpEntrada
            // 
            dtpEntrada.CustomFormat = "dd/MM/yyyy      HH:mm";
            dtpEntrada.Font = new Font("Segoe UI", 12F);
            dtpEntrada.Format = DateTimePickerFormat.Custom;
            dtpEntrada.Location = new Point(353, 169);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.ShowUpDown = true;
            dtpEntrada.Size = new Size(200, 29);
            dtpEntrada.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(194, 169);
            label1.Name = "label1";
            label1.Size = new Size(123, 21);
            label1.TabIndex = 3;
            label1.Text = "Horário entrada:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(194, 228);
            label2.Name = "label2";
            label2.Size = new Size(106, 21);
            label2.TabIndex = 4;
            label2.Text = "Horário saida:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(367, 41);
            label3.Name = "label3";
            label3.Size = new Size(143, 30);
            label3.TabIndex = 5;
            label3.Text = "Calcular Tarifa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(194, 283);
            label4.Name = "label4";
            label4.Size = new Size(140, 21);
            label4.TabIndex = 6;
            label4.Text = "Valor total a pagar:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 12F);
            lblResultado.ForeColor = SystemColors.ButtonHighlight;
            lblResultado.Location = new Point(353, 283);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(18, 21);
            lblResultado.TabIndex = 7;
            lblResultado.Text = "a";
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(698, 406);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 8;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Captura_de_tela_2025_07_10_105954;
            pictureBox1.Location = new Point(649, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // tarifa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnVoltar);
            Controls.Add(lblResultado);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpEntrada);
            Controls.Add(dtpSaida);
            Controls.Add(btnCalcular);
            Name = "tarifa";
            Text = "tarifa";
            Load += tarifa_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalcular;
        private DateTimePicker dtpSaida;
        private DateTimePicker dtpEntrada;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblResultado;
        private Button btnVoltar;
        private PictureBox pictureBox1;
    }
}