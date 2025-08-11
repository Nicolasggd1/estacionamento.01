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

    public partial class Dados : Form
    {
        public Dados(string nome, string cpf, string telefone, string email, string modelo, string placa, string vaga, DateTime horaEntrada)
        {
            InitializeComponent();

            // Aqui você exibe os dados nos controles da tela
            lblNome.Text = nome;
            lblCpf.Text = cpf;
            lblTelefone.Text = telefone;
            lblEmail.Text = email;
            lblModelo.Text = modelo;
            lblPlaca.Text = placa;
            lblVaga.Text = vaga;
            lblHoraEntrada.Text = horaEntrada.ToString("dd/MM/yyyy HH:mm");
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            vagas.Show();
            this.Close();
        }
}

       
    
}
