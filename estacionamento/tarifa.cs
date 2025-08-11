using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace estacionamento
{
    public partial class tarifa : Form
    {
        public tarifa()
        {
            InitializeComponent();
        }
        public DateTimePicker DtpEntrada => dtpEntrada;
        


        private void btnCalcular_Click(object sender, EventArgs e)
        {
            DateTime entrada = dtpEntrada.Value;
            DateTime saida = dtpSaida.Value;

            if (saida <= entrada)
            {
                MessageBox.Show("A hora de saída deve ser maior que a de entrada.");
                return;
            }


            TimeSpan tempo = saida - entrada;
            double minutos = tempo.TotalMinutes;


            double valorPorMinuto = 0.10;
            double total = minutos * valorPorMinuto;


            lblResultado.Text = "R$" + total.ToString("F2");
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            vagas.Show();
            this.Close();
        }

        private void tarifa_Load(object sender, EventArgs e)
        {

        }
    }
}
