using MySql.Data.MySqlClient;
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
    public partial class veiculos : Form
    {

        private bool modoEdicao = false;
        private int idVeiculo;

        public veiculos()
        {
            InitializeComponent();
           
        }

       
        
           
           
        

        private void FormVeiculo_Load(object sender, EventArgs e)
        {
            
        }

        

        public veiculos(int idCliente, bool editar = false)
        {
            InitializeComponent();
            modoEdicao = editar;

            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string queryClientes = "SELECT ClienteID, Nome, Cpf FROM clientes";
                    MySqlCommand comandoClientes = new MySqlCommand(queryClientes, conexaoBanco);
                    MySqlDataReader leitorClientes = comandoClientes.ExecuteReader();

                    while (leitorClientes.Read())
                    {
                        int id = leitorClientes.GetInt32("ClienteID");
                        string nome = leitorClientes.GetString("Nome");
                        string cpf = leitorClientes["Cpf"].ToString();

                        string item = $"{id} - {nome} - {cpf}";
                        cmbClienteID.Items.Add(item);

                        if (id == idCliente)
                        {
                            cmbClienteID.SelectedItem = item;
                        }
                    }

                    leitorClientes.Close();

                    // Se for modo edição, carrega o último veículo
                    if (modoEdicao)
                    {
                        string queryVeiculo = @"
                    SELECT VeiculosID, Modelo, Cor, Placa, Responsavel
                    FROM veiculos
                    WHERE ClienteID = @ClienteID
                    ORDER BY VeiculosID DESC
                    LIMIT 1";

                        MySqlCommand comandoVeiculo = new MySqlCommand(queryVeiculo, conexaoBanco);
                        comandoVeiculo.Parameters.AddWithValue("@ClienteID", idCliente);

                        MySqlDataReader leitorVeiculo = comandoVeiculo.ExecuteReader();

                        if (leitorVeiculo.Read())
                        {
                            idVeiculo = Convert.ToInt32(leitorVeiculo["VeiculosID"]);
                            txtModelo.Text = leitorVeiculo["Modelo"].ToString();
                            txtCor.Text = leitorVeiculo["Cor"].ToString();
                            txtPlaca.Text = leitorVeiculo["Placa"].ToString();
                            txtResponsavel.Text = leitorVeiculo["Responsavel"].ToString();

                            btnCadastrar.Text = "Salvar Alterações";
                        }

                        leitorVeiculo.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }
        }




        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtCor.Text) ||
                 string.IsNullOrWhiteSpace(cmbVagas.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtResponsavel.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbClienteID.SelectedItem == null)
            {
                MessageBox.Show("Selecione um Cliente!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string itemSelecionado = cmbClienteID.SelectedItem.ToString();
                int clienteID = int.Parse(itemSelecionado.Split('-')[0].Trim());

                if (modoEdicao)
                {
                    // Atualizar
                    using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                    {
                        string query = @"UPDATE veiculos 
                                 SET Modelo = @Modelo, Cor = @Cor, Placa = @Placa, Responsavel = @Responsavel, Vagas = @Vagas
                                 WHERE VeiculosID = @VeiculosID";

                        MySqlCommand comando = new MySqlCommand(query, conexaoBanco);
                        comando.Parameters.AddWithValue("@Modelo", txtModelo.Text);
                        comando.Parameters.AddWithValue("@Cor", txtCor.Text);
                        comando.Parameters.AddWithValue("@Vagas", cmbVagas.Text);
                        comando.Parameters.AddWithValue("@Placa", txtPlaca.Text);
                        comando.Parameters.AddWithValue("@Responsavel", txtResponsavel.Text);
                        comando.Parameters.AddWithValue("@VeiculosID", idVeiculo);

                        int resultado = comando.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            MessageBox.Show("Veículo atualizado com sucesso!");
                            new Vagas().Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Erro ao atualizar veículo.");
                        }
                    }
                }
                else
                {
                    // Inserir novo
                    cadastrarVeiculos veiculo = new cadastrarVeiculos();
                    veiculo.Modelo = txtModelo.Text;
                    veiculo.Cor = txtCor.Text;
                    veiculo.Placa = txtPlaca.Text;
                    veiculo.Vagas = cmbVagas.Text;
                    veiculo.Responsavel = txtResponsavel.Text;
                    veiculo.IdCliente = clienteID;

                    if (veiculo.Veiculos())
                    {
                        MessageBox.Show("Veículo cadastrado com sucesso!");
                        new Vagas().Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar o veículo.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       



        private void btnVoltar_Click(object sender, EventArgs e)
        {
            CadastrCLiente CadastrCLiente = new CadastrCLiente();
            CadastrCLiente.Show();
            this.Close();
        }

        private void veiculos_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string query = "SELECT ClienteID, Nome, Cpf FROM clientes";
                    MySqlCommand comando = new MySqlCommand(query, conexaoBanco);
                    MySqlDataReader leitor = comando.ExecuteReader();

                    while (leitor.Read())
                    {
                        int id = leitor.GetInt32("ClienteID");
                        string nome = leitor.GetString("Nome");
                        string cpf = leitor["Cpf"].ToString();

                        cmbClienteID.Items.Add($"{id} - {nome} - {cpf}");
                    }

                    leitor.Close();
                }
                CarregarVagasDisponiveis();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar IDs de clientes: " + ex.Message);
            }
        }
        private void CarregarVagasDisponiveis()
        {
            try
            {
                // Todas as vagas de 1 a 10
                List<string> todasVagas = Enumerable.Range(1, 10).Select(i => i.ToString()).ToList();

                using (MySqlConnection conexao = new conexaoBD().conectar())
                {
                    string query = "SELECT Vagas FROM veiculos";
                    MySqlCommand cmd = new MySqlCommand(query, conexao);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string vagaOcupada = reader.GetString("Vagas");
                        todasVagas.Remove(vagaOcupada); // Remove a vaga ocupada
                    }

                    reader.Close();
                }

                // Limpa e adiciona apenas as vagas disponíveis no ComboBox
                cmbVagas.Items.Clear();
                cmbVagas.Items.AddRange(todasVagas.ToArray());

                if (cmbVagas.Items.Count > 0)
                {
                    cmbVagas.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Todas as vagas estão ocupadas!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar vagas disponíveis: " + ex.Message);
            }
        }



        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void veiculos_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void cmbVagas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
