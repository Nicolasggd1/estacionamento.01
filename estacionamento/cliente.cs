using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;

namespace estacionamento
{
    internal class cliente
    {
        private string nome;
        private string cpf;
        private int idade;
        private string email;
        private string telefone;
        private DateTime horaEntrada;

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public string Cpf
        { 
            get { return cpf; }
            set { cpf = value; }
        }
        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }
        public DateTime HoraEntrada
        {
            get { return horaEntrada; }
            set { horaEntrada = value; }

        }

        public bool cadastrarclientes()
        {
            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string cadastrar = "insert into clientes (Nome,Cpf,  Email, Telefone,HoraEntrada) values (@Nome,@Cpf,@email,@telefone,@HoraEntrada);";
                    MySqlCommand comando = new MySqlCommand(cadastrar, conexaoBanco);
                    comando.Parameters.AddWithValue("@Nome", Nome);
                    comando.Parameters.AddWithValue("@Cpf", Cpf);
                   
                    comando.Parameters.AddWithValue("@Email", Email);
                    comando.Parameters.AddWithValue("@Telefone", Telefone);
                    comando.Parameters.AddWithValue("@HoraEntrada", HoraEntrada);

                    int resultado = comando.ExecuteNonQuery();
                    return resultado > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar cliente" + ex.Message);
                return false;
            }
        }
        public bool atualizarCliente(string cpfAntigo)
        {
            try
            {
                using (MySqlConnection conexaoBanco = new conexaoBD().conectar())
                {
                    string atualizar = @"UPDATE clientes 
                                SET Nome = @Nome, Cpf = @Cpf, Email = @Email, Telefone = @Telefone, HoraEntrada = @HoraEntrada
                                WHERE Cpf = @CpfAntigo";

                    MySqlCommand comando = new MySqlCommand(atualizar, conexaoBanco);
                    comando.Parameters.AddWithValue("@Nome", Nome);
                    comando.Parameters.AddWithValue("@Cpf", Cpf);
                    comando.Parameters.AddWithValue("@Email", Email);
                    comando.Parameters.AddWithValue("@Telefone", Telefone);
                    comando.Parameters.AddWithValue("@HoraEntrada", HoraEntrada);
                    comando.Parameters.AddWithValue("@CpfAntigo", cpfAntigo);

                    int resultado = comando.ExecuteNonQuery();
                    return resultado > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar cliente: " + ex.Message);
                return false;
            }
        }



    }
}
