namespace estacionamento
{
    partial class selecionarcs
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
            btnCarro = new Button();
            btnMoto = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnVoltar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnCarro
            // 
            btnCarro.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCarro.Location = new Point(193, 306);
            btnCarro.Name = "btnCarro";
            btnCarro.Size = new Size(143, 37);
            btnCarro.TabIndex = 0;
            btnCarro.Text = "Carros ";
            btnCarro.UseVisualStyleBackColor = true;
            // 
            // btnMoto
            // 
            btnMoto.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMoto.Location = new Point(467, 306);
            btnMoto.Name = "btnMoto";
            btnMoto.Size = new Size(143, 37);
            btnMoto.TabIndex = 1;
            btnMoto.Text = "Moto";
            btnMoto.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.download;
            pictureBox1.Location = new Point(439, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(201, 202);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.download__1_;
            pictureBox2.Location = new Point(161, 69);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(201, 202);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(688, 402);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 4;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // selecionarcs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(btnMoto);
            Controls.Add(btnCarro);
            Name = "selecionarcs";
            Text = "selecionarcs";
            Load += selecionarcs_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCarro;
        private Button btnMoto;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnVoltar;
    }
}