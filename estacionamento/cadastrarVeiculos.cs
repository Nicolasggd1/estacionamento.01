using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using estacionamento;

namespace estacionamento
{
    class cadastrarVeiculos
    {
        private int idVeiculo;
        private int idCliente;
        private string vagas;
        private string modelo;
        private string cor;
        private string placa;
        private string proprietario;
        private string responsavel;

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public string Cor
        {
            get { return cor; }
            set { cor = value; }
        }
        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }

       
        
        public string Responsavel
        {
            get { return responsavel; }
            set { responsavel = value; }
        }

        public int IdVeiculo
        {
            get { return idVeiculo; }
            set { idVeiculo = value; }
        }

        public int IdCliente
        {
            get { return idCliente; }
            set { idCliente = value; }
        }
        public string Vagas
        {
            get { return vagas; }
            set { vagas = value; }
        }

        public bool Veiculos()
        {
            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string cadastrar = "INSERT INTO veiculos (Vagas, Modelo, Cor, Placa, Responsavel, ClienteID) VALUES (@Vagas, @Modelo, @Cor, @Placa, @Responsavel, @ClienteID);";

                    MySqlCommand comando = new MySqlCommand(cadastrar, conexaoBanco);
                    comando.Parameters.AddWithValue("@Modelo", Modelo);
                    comando.Parameters.AddWithValue("@Cor", Cor);
                    comando.Parameters.AddWithValue("@ClienteID", idCliente);
                    comando.Parameters.AddWithValue("@Vagas", Vagas);


                    comando.Parameters.AddWithValue("@Placa", Placa);
                  
                    comando.Parameters.AddWithValue("@Responsavel", Responsavel );

                    int resultado = comando.ExecuteNonQuery();
                    return resultado > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar veiculo" + ex.Message);
                return false;
            }

        }
    }
}
