using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace estacionamento
{
    public partial class Vagas : Form





    {
        private DateTime horaEntradaSelecionada;

        public Vagas()
        {
            InitializeComponent();



        }




        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            CadastrCLiente cadastrarCliente = new CadastrCLiente();
            cadastrarCliente.Show();
            this.Hide();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {

        }

        private void btnTarifa_Click(object sender, EventArgs e)
        {
            tarifa formTarifa = new tarifa();

            if (horaEntradaSelecionada > formTarifa.DtpEntrada.MinDate &&
                horaEntradaSelecionada < formTarifa.DtpEntrada.MaxDate)
            {
                formTarifa.DtpEntrada.Value = horaEntradaSelecionada;
            }
            else
            {
                formTarifa.DtpEntrada.Value = DateTime.Now;
            }

            formTarifa.Show();
            this.Hide();
        }



        private void Vagas_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string query = @"
                SELECT 
                    c.Nome AS NomeCliente,
                    v.Modelo AS ModeloVeiculo,
                    v.Placa,
                    v.Vagas,
                    c.HoraEntrada
                FROM clientes c
                JOIN veiculos v 
                    ON v.ClienteID = c.ClienteID
                WHERE v.VeiculosID = (
                    SELECT MAX(v2.VeiculosID) 
                    FROM veiculos v2 
                    WHERE v2.ClienteID = c.ClienteID
                )";

                    MySqlCommand comando = new MySqlCommand(query, conexaoBanco);
                    MySqlDataReader leitor = comando.ExecuteReader();

                    dgvVagas.Columns.Clear();
                    dgvVagas.Rows.Clear();

                    dgvVagas.ReadOnly = true;
                    dgvVagas.AllowUserToAddRows = false;
                    dgvVagas.AllowUserToDeleteRows = false;
                    dgvVagas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvVagas.MultiSelect = false;


                    dgvVagas.Columns.Add("NomeCliente", "Nome do Cliente");
                    dgvVagas.Columns.Add("ModeloVeiculo", "Veículo");
                    dgvVagas.Columns.Add("Placa", "Placa");
                    dgvVagas.Columns.Add("Vaga", "Vagas");
                    dgvVagas.Columns.Add("HoraEntrada", "Hora de Entrada");





                    while (leitor.Read())
                    {
                        string nome = leitor.GetString("NomeCliente");
                        string modelo = leitor.GetString("ModeloVeiculo");
                        string placa = leitor.GetString("Placa");
                        string vagas = leitor.GetString("Vagas");

                        DateTime horaEntrada = leitor.GetDateTime("HoraEntrada");



                        dgvVagas.Rows.Add(nome, modelo, placa, vagas, horaEntrada.ToString("dd/MM/yyyy HH:mm"));



                    }

                    dgvVagas.ClearSelection();

                    leitor.Close();




                }

                dgvVagas.SelectionChanged += dgvVagas_SelectionChanged;
                dgvVagas.CellClick += dgvVagas_CellClick;

                dgvVagas.CellDoubleClick += dgvVagas_CellDoubleClick;


            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }





        }
        private void dgvVagas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVagas.SelectedRows.Count > 0)
            {
                var linha = dgvVagas.SelectedRows[0];
                string horaEntradaStr = linha.Cells["HoraEntrada"].Value.ToString();

                if (DateTime.TryParse(horaEntradaStr, out DateTime horaEntrada))
                {
                    horaEntradaSelecionada = horaEntrada;
                }
            }
        }

        private void dgvVagas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string coluna = dgvVagas.Columns[e.ColumnIndex].Name;

                if (coluna == "btnExcluir") // Nome da coluna do botão
                {
                    string placa = dgvVagas.Rows[e.RowIndex].Cells["Placa"].Value.ToString();
                    ExcluirClienteEVeiculo(placa);
                    dgvVagas.Rows.RemoveAt(e.RowIndex);
                }
                else if (coluna == "btnEditar") // Nome da coluna do botão
                {
                    string nome = dgvVagas.Rows[e.RowIndex].Cells["NomeCliente"].Value.ToString();
                    string placa = dgvVagas.Rows[e.RowIndex].Cells["Placa"].Value.ToString();

                    EditarCliente(nome, placa);
                }
            }
        }

        private void ExcluirClienteEVeiculo(string placa)
        {
            try
            {
                using (MySqlConnection conexao = new conexaoBD().conectar())
                {
                    string buscarCliente = "SELECT ClienteID FROM veiculos WHERE Placa = @placa";
                    MySqlCommand cmdBuscar = new MySqlCommand(buscarCliente, conexao);
                    cmdBuscar.Parameters.AddWithValue("@placa", placa);
                    object resultado = cmdBuscar.ExecuteScalar();

                    if (resultado != null)
                    {
                        int clienteId = Convert.ToInt32(resultado);

                        string excluirVeiculo = "DELETE FROM veiculos WHERE Placa = @placa";
                        MySqlCommand cmdVeiculo = new MySqlCommand(excluirVeiculo, conexao);
                        cmdVeiculo.Parameters.AddWithValue("@placa", placa);
                        cmdVeiculo.ExecuteNonQuery();

                        string verificarOutros = "SELECT COUNT(*) FROM veiculos WHERE ClienteID = @clienteId";
                        MySqlCommand cmdVerifica = new MySqlCommand(verificarOutros, conexao);
                        cmdVerifica.Parameters.AddWithValue("@clienteId", clienteId);
                        int count = Convert.ToInt32(cmdVerifica.ExecuteScalar());

                        if (count == 0)
                        {
                            string excluirCliente = "DELETE FROM clientes WHERE ClienteID = @clienteId";
                            MySqlCommand cmdCliente = new MySqlCommand(excluirCliente, conexao);
                            cmdCliente.Parameters.AddWithValue("@clienteId", clienteId);
                            cmdCliente.ExecuteNonQuery();
                        }

                        MessageBox.Show("Cliente e veículo excluídos com sucesso!");
                    }
                    else
                    {
                        MessageBox.Show("Veículo/cliente não encontrado.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }



        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvVagas.SelectedRows.Count > 0)
            {
                var linha = dgvVagas.SelectedRows[0];
                string placa = linha.Cells["Placa"].Value.ToString();

                if (MessageBox.Show("Deseja excluir este cliente e o veículo?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    ExcluirClienteEVeiculo(placa);
                    dgvVagas.Rows.Remove(linha);
                }
            }
            else
            {
                MessageBox.Show("Selecione uma linha para excluir.");
            }
        }

        private void EditarCliente(string nome, string placa)
        {
            try
            {
                using (MySqlConnection conexao = new conexaoBD().conectar())
                {
                    string query = @"
                SELECT c.ClienteID, c.Nome, c.Cpf, c.Telefone, c.HoraEntrada, c.Email
                FROM clientes c
                JOIN veiculos v ON v.ClienteID = c.ClienteID
                WHERE c.Nome = @nome AND v.Placa = @placa";

                    MySqlCommand comando = new MySqlCommand(query, conexao);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@placa", placa);

                    using (MySqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            int idCliente = leitor.GetInt32("ClienteID");
                            string nomeCliente = leitor.GetString("Nome");
                            string cpf = leitor["Cpf"].ToString();
                            string telefone = leitor["Telefone"].ToString();
                            DateTime horaEntrada = leitor.GetDateTime("HoraEntrada");
                            string email = leitor["Email"].ToString();

                            // ✅ Chamando o construtor com os 6 parâmetros corretamente
                            CadastrCLiente formEditar = new CadastrCLiente(nomeCliente, cpf, telefone, horaEntrada, email, idCliente);
                            formEditar.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Cliente não encontrado com os dados fornecidos.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar cliente: " + ex.Message);
            }
        }


        private void btnEditar1_Click(object sender, EventArgs e)
        {
            if (dgvVagas.SelectedRows.Count > 0)
            {
                var linha = dgvVagas.SelectedRows[0];
                string nome = linha.Cells["NomeCliente"].Value.ToString();
                string placa = linha.Cells["Placa"].Value.ToString();

                EditarCliente(nome, placa); // já está implementado no seu código
            }
            else
            {
                MessageBox.Show("Selecione uma linha para editar.");
            }
        }

        private void dgvVagas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvVagas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVagas.Rows[e.RowIndex];
                string nome = row.Cells["NomeCliente"].Value.ToString();
                string modelo = row.Cells["ModeloVeiculo"].Value.ToString();
                string placa = row.Cells["Placa"].Value.ToString();
                string vaga = row.Cells["Vaga"].Value.ToString();
                string horaEntradaStr = row.Cells["HoraEntrada"].Value.ToString();

                // Buscar os dados restantes no banco (CPF, telefone, email)
                using (MySqlConnection conexao = new conexaoBD().conectar())
                {
                    string query = @"
                SELECT c.Cpf, c.Telefone, c.Email
                FROM clientes c
                JOIN veiculos v ON v.ClienteID = c.ClienteID
                WHERE c.Nome = @nome AND v.Placa = @placa";

                    MySqlCommand cmd = new MySqlCommand(query, conexao);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@placa", placa);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string cpf = reader["Cpf"].ToString();
                            string telefone = reader["Telefone"].ToString();
                            string email = reader["Email"].ToString();
                            DateTime horaEntrada = DateTime.Parse(horaEntradaStr);

                            Dados telaDados = new Dados(nome, cpf, telefone, email, modelo, placa, vaga, horaEntrada);
                            telaDados.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Não foi possível encontrar os dados completos do cliente.");
                        }
                    }
                }
            }
        }
    }
}
       
    
