using Google.Protobuf.WellKnownTypes;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace AplicativoPortaria
{
    public partial class Login : Form
    {
        public Login()
        {

            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            txtSenha.UseSystemPasswordChar = true;

            txtUsuario.Multiline = false;

            txtSenha.Multiline = false;
            this.AcceptButton = btnEntrar;

            this.MinimumSize = new Size(Width, Height);
            this.MaximumSize = this.MinimumSize;
        }
        private conectarBd data = new conectarBd();
        SqlConnection Conexao;
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string senha = txtSenha.Text;

            string data_source = data.conectar();
            Conexao = new SqlConnection(data_source);
            string sql = "SELECT COUNT(*) FROM porteiro WHERE usuario = @usuario AND senha = @senha";
            SqlCommand comando = new SqlCommand(sql, Conexao);
            comando.Parameters.AddWithValue("@usuario", usuario);
            comando.Parameters.AddWithValue("@senha", senha);
            Conexao.Open();
            int resultado = (int)comando.ExecuteScalar();


            if (usuario.IsNullOrEmpty() == false)
            {
                if (senha.IsNullOrEmpty() == true)
                {
                    MessageBox.Show("Insira uma senha.");
                    return;
                }

                if (resultado > 0)
                {
                    this.Hide();
                    var form2 = new Principal(usuario);
                    form2.Closed += (s, args) => this.Close();
                    form2.Show();
                }
                else
                {
                    MessageBox.Show("Ou o usuário ou a senha estão incorretos.");
                }
            }
            else
            {
                MessageBox.Show("Insira um usuário.");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
