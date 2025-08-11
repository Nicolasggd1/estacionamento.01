using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace estacionamento
{
    public partial class CadastrCLiente : Form
    {
        string conexao = "server=localhost;user id=root;password=;database=estacionamentoDB";
        private bool modoEdicao = false;
        private string cpfOriginal;
        private int clienteId;


        public CadastrCLiente()
        {
            InitializeComponent();
            modoEdicao = false;
        }


        public CadastrCLiente(string nome, string cpf, string telefone, DateTime horaEntrada, string email, int idCliente)
        {
            InitializeComponent();

            txtNome.Text = nome;
            txtCpf.Text = cpf;
            txtTelefone.Text = telefone;
            dtpHorario.Value = horaEntrada;
            txtEmail.Text = email;

            cpfOriginal = cpf;
            modoEdicao = true;
            clienteId = idCliente;

            btnCadastrar.Text = "Salvar Alterações";
        }




        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text) ||
                string.IsNullOrWhiteSpace(txtCpf.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
               
            }
            if (!ValidarEmail(txtEmail.Text))
            {
                MessageBox.Show("Email inválido!", "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCpf(txtCpf.Text))
            {
                MessageBox.Show("CPF inválido!", "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarTelefone(txtTelefone.Text))
            {
                MessageBox.Show("Telefone inválido! Insira com DDD, exemplo: (11)91234-5678", "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                cliente cliente = new cliente();
                cliente.Nome = txtNome.Text;
                cliente.Cpf = txtCpf.Text;
                cliente.Telefone = txtTelefone.Text;
                cliente.HoraEntrada = dtpHorario.Value;
                cliente.Email = txtEmail.Text;

                if (modoEdicao)
                {
                    if (cliente.atualizarCliente(cpfOriginal))
                    {
                        MessageBox.Show("Cliente atualizado com sucesso!");
                        veiculos veiculoForm = new veiculos(clienteId, true); // modo edição
                        veiculoForm.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao atualizar o cliente.");
                    }
                }
                else
                {
                    if (cliente.cadastrarclientes())
                    {
                        MessageBox.Show("Cliente cadastrado com sucesso!");

                        using (MySqlConnection conexao = new conexaoBD().conectar())
                        {
                            string query = "SELECT ClienteID FROM clientes WHERE Cpf = @Cpf";
                            MySqlCommand cmd = new MySqlCommand(query, conexao);
                            cmd.Parameters.AddWithValue("@Cpf", cliente.Cpf);

                            var result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                int idCliente = Convert.ToInt32(result);
                                veiculos veiculoForm = new veiculos(idCliente); // modo cadastro
                                veiculoForm.Show();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Erro ao localizar o cliente recém-cadastrado.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar o cliente.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool ValidarCpf(string cpf)
        {
            cpf = cpf.Replace(".", "").Replace("-", "").Trim();
            if (cpf.Length != 11 || cpf.All(c => c == cpf[0])) return false;

            int[] mult1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] mult2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * mult1[i];

            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;
            tempCpf += resto;

            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * mult2[i];

            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            return cpf.EndsWith(resto.ToString());
        }

        private bool ValidarTelefone(string telefone)
        {
            string apenasNumeros = new string(telefone.Where(char.IsDigit).ToArray());
            return apenasNumeros.Length >= 10 && apenasNumeros.Length <= 11;
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void CadastrCLiente_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void CadastrCLiente_Load(object sender, EventArgs e)
        {

        }

        private void CadastrCLiente_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
             Vagas vagas= new Vagas();
            vagas.Show();
            this.Close();
        }
    }
}


