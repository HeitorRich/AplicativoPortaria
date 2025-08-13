using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste;

namespace AplicativoPortaria
{
    public partial class Adicionar : Form
    {
        private conectarBd data = new conectarBd();
        private Principal _formPrincipal;
        private string _usuario;
        private DataGridView _dgv;
        private SqlConnection Conexao;
        public Adicionar(Principal form_principal, string usuario, DataGridView dgv)
        {
            InitializeComponent();
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            this.txtEntrada.Format = DateTimePickerFormat.Custom;
            this.txtEntrada.ShowUpDown = true;
            this.txtEntrada.CustomFormat = "HH:mm";
            //this.txtSaida.Format = DateTimePickerFormat.Custom;
            //this.txtSaida.ShowUpDown = true;
            //this.txtSaida.CustomFormat = "HH:mm";
            this.txtData.Format = DateTimePickerFormat.Short;
            _formPrincipal = form_principal;
            _usuario = usuario;
            _dgv = dgv;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = button1;

        }
        private bool ValidarCampos()
        {
            // Motorista: Letras, underline e espaço — até 40 caracteres
            Regex motoristaRegex = new Regex(@"^[A-ZÀ-Üa-zà-ü_ ]{1,20}$");

            // Empresa: Letras, espaço e underline — até 40 caracteres
            Regex empresaRegex = new Regex(@"^[A-ZÀ-Üa-zà-ü0-9 .,\-()_]{1,20}$");

            // Veículo: Letras e números — até 20 caracteres
            Regex veiculoRegex = new Regex(@"^[A-ZÀ-Üa-zà-ü0-9\- ]{1,20}$");

            // Placa: Padrão brasileiro (ex: ABC1D23), até 10 caracteres
            Regex placaRegex = new Regex(@"^([A-Za-z]{3}(-)?[0-9]{4}|[A-Za-z]{3}[0-9][A-Za-z0-9][0-9]{2})$");


            // RG: Apenas números — até 15 dígitos
            Regex rgRegex = new Regex(@"^\d{4,15}$");


            // Setor: Apenas letras e espaços, sem números — até 20 caracteres

            Regex setorRegex = new Regex(@"^[A-ZÀ-Üa-zà-ü0-9 .,\-()_]{1,20}$");


            if (string.IsNullOrWhiteSpace(this.txtNome.Text) || !motoristaRegex.IsMatch(this.txtNome.Text))
            {
                MessageBox.Show("Nome do motorista inválido");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(this.txtPlaca.Text) || !placaRegex.IsMatch(this.txtPlaca.Text))
            {
                MessageBox.Show("Placa do veículo inválida");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(this.txtCpf.Text) || !rgRegex.IsMatch(this.txtCpf.Text))
            {
                MessageBox.Show("RG/CPF inválido");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(this.txtSetor.Text) || !setorRegex.IsMatch(this.txtSetor.Text))
            {
                MessageBox.Show("Setor inválido");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(this.txtEmpresa.Text) || !empresaRegex.IsMatch(this.txtEmpresa.Text))
            {
                MessageBox.Show("Empresa inválida");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(this.txtVeiculo.Text) || !veiculoRegex.IsMatch(this.txtVeiculo.Text))
            {
                MessageBox.Show("Veículo inválido");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    string data_source = data.conectar();

                    using (SqlConnection conexao = new SqlConnection(data_source))
                    {
                        string sql = @"INSERT INTO caminhao 
                            (dia, empresa, entrada, motorista, placa, rg, saida, setor, veiculo, porteiro, status)
                            VALUES (@dia, @empresa, @entrada, @motorista, @placa, @rg, @saida, @setor, @veiculo, @porteiro, 1);";

                        using (SqlCommand comando = new SqlCommand(sql, conexao))
                        {
                            comando.Parameters.AddWithValue("@dia", txtData.Value);
                            comando.Parameters.AddWithValue("@empresa", txtEmpresa.Text.Trim().Replace(" ", "_").ToUpper());
                            comando.Parameters.AddWithValue("@entrada", txtEntrada.Text);
                            comando.Parameters.AddWithValue("@motorista", txtNome.Text.Trim().Replace(" ", "_").ToUpper());
                            comando.Parameters.AddWithValue("@placa", txtPlaca.Text.Trim().Replace("-", "").ToUpper());
                            comando.Parameters.AddWithValue("@rg", txtCpf.Text.Replace(".", "").Replace("-", "").Replace("/", "").Trim());
                            comando.Parameters.AddWithValue("@saida", "Em aberto");
                            comando.Parameters.AddWithValue("@setor", txtSetor.Text.Trim().Replace(" ", "_").ToUpper());
                            comando.Parameters.AddWithValue("@veiculo", txtVeiculo.Text.Trim().Replace(" ", "_").ToUpper());
                            comando.Parameters.AddWithValue("@porteiro", _usuario);

                            conexao.Open();
                            comando.ExecuteNonQuery();
                        }
                    }

                    _formPrincipal.AtualizarDgv(_dgv, "caminhao");
                    MessageBox.Show("Registro inserido!");

                    // Limpa os campos
                    txtNome.Clear();
                    txtPlaca.Clear();
                    txtCpf.Clear();
                    txtEmpresa.Clear();
                    txtVeiculo.Clear();
                    txtSetor.Clear();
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
