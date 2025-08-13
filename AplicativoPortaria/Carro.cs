using ExcelDataReader;
using ExcelDataReader;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Teste;

namespace AplicativoPortaria
{
    public partial class Carro : Form
    {
        private conectarBd data = new conectarBd();
        private Principal _formPrincipal;
        private string _usuario;
        private DataGridView _dgv;
        private SqlConnection Conexao;
        public Carro(Principal form_principal, string usuario, DataGridView dgv)
        {
            InitializeComponent();
            _dgv = dgv;
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            _formPrincipal = form_principal;
            _usuario = usuario;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = button1;

        }

        public static string ObterDiaDaSemanaTraduzido(DateTime data)
        {
            Dictionary<DayOfWeek, string> diasDaSemana = new Dictionary<DayOfWeek, string>()
        {
            { DayOfWeek.Sunday, "Domingo" },
            { DayOfWeek.Monday, "Segunda-feira" },
            { DayOfWeek.Tuesday, "Terça-feira" },
            { DayOfWeek.Wednesday, "Quarta-feira" },
            { DayOfWeek.Thursday, "Quinta-feira" },
            { DayOfWeek.Friday, "Sexta-feira" },
            { DayOfWeek.Saturday, "Sábado" }
        };

            return diasDaSemana[data.DayOfWeek];
        }

        string nome;
        string modelo;
        string placa;
        string cor;

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtCracha.Text))
            {
                MessageBox.Show("Insira um crachá");
                return;
            }

            int numeroInteiro;

            if (!int.TryParse(txtCracha.Text, out numeroInteiro))
            {
                MessageBox.Show("Digite um número válido");
                return;
            }
            try
            {
                //string filepath = @"\\192.168.0.240\Public$\DepPessoal\33. Controle Estacionamento\Planilha_2.csv";
                string filepath = @"C:\Users\TI\Desktop\teste_carro.csv";
                List<string> linhas = new List<string>();

                //string[] linhas = File.ReadAllLines(filepath);


                using (FileStream fs = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (StreamReader sr = new StreamReader(fs))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        linhas.Add(linha);
                    }
                }


                int numLinhas = linhas.Count;
                int numColunas = linhas[0].Split(';').Length;
                string[,] matriz = new string[numLinhas,numColunas];

                for (int i = 0; i < numLinhas; i++)
                {
                    string[] colunas = linhas[i].Split(';');

                    for (int j = 0; j < numColunas; j++)
                    {
                        matriz[i, j] = colunas[j];
                        if (matriz[i, 0] == txtCracha.Text | "00"+matriz[i, 0] == txtCracha.Text | "0" + matriz[i, 0] == txtCracha.Text)
                        {
                            nome = matriz[i, 1];
                            modelo = matriz[i, 2];
                            placa = matriz[i, 3];
                            cor = matriz[i, 4];
                        }
                    }
                }

                if (!String.IsNullOrEmpty(nome))
                {
                    string data_source = data.conectar();
                    string semana = ObterDiaDaSemanaTraduzido(DateTime.Now) + $" {DateTime.Now.ToString("dd/MM/yyyy")}";
                    using (SqlConnection conexao = new SqlConnection(data_source))
                    {
                        string sql = @"INSERT INTO Colaborador 
                        (cracha, nome, modelo, placa, cor, semana, porteiro, insert_data)
                        VALUES (@cracha, @nome, @modelo, @placa, @cor, @semana, @porteiro, @data);";

                        using (SqlCommand comando = new SqlCommand(sql, conexao))
                        {
                            comando.Parameters.AddWithValue("@cracha", Convert.ToInt32(txtCracha.Text));
                            comando.Parameters.AddWithValue("@nome", nome);
                            comando.Parameters.AddWithValue("@modelo", modelo);
                            comando.Parameters.AddWithValue("@placa", placa);
                            comando.Parameters.AddWithValue("@cor", cor);
                            comando.Parameters.AddWithValue("@semana", semana);
                            comando.Parameters.AddWithValue("@data", DateTime.Now);
                            comando.Parameters.AddWithValue("@porteiro", _usuario);

                            conexao.Open();
                            comando.ExecuteNonQuery();
                          
                        }
                    }

                    _formPrincipal.AtualizarDgv(_dgv, "colaborador");
                    MessageBox.Show("Registro inserido!");
                    nome = "";
                    modelo = "";
                    placa = "";
                    cor = "";
                    // Limpa os campos
                    txtCracha.Clear();
                }
                else
                {
                    MessageBox.Show("Crachá não encontrado!");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Conexao != null)
                {
                    Conexao.Close();
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCLBUTTONDOWN = 0xA1;
            const int HTCAPTION = 0x2;

            if (m.Msg == WM_NCLBUTTONDOWN && m.WParam.ToInt32() == HTCAPTION)
            {
                return; // Bloqueia o clique na barra de título
            }
            base.WndProc(ref m);
        }


    }
}
