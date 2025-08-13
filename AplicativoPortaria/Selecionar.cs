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

namespace AplicativoPortaria
{
    public partial class Selecionar : Form
    {
        private Principal _formPrincipal;
        private string _usuario;
        private DataGridView _dgv1;
        private DataGridView _dgv2;
        public Selecionar(Principal form_principal, string usuario, DataGridView dgv1, DataGridView dgv2)
        {
            InitializeComponent();
            _dgv1 = dgv1;
            _dgv2 = dgv2;
            _formPrincipal = form_principal;
            _usuario = usuario;
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = button1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide(); // Oculta o form Selecionar

            var form = new Adicionar(_formPrincipal, _usuario, _dgv1);

            // Garante que ele apareça acima do Principal
            form.Owner = _formPrincipal;
            form.StartPosition = FormStartPosition.CenterScreen;

            // Quando o "Adicionar" for fechado, também fecha o "Selecionar"
            form.FormClosed += (s, args) => this.Close();

            form.Show();           // Abre o formulário
            form.BringToFront();   // Garante que fique na frente
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Oculta o form Selecionar

            var form = new Carro(_formPrincipal, _usuario, _dgv2);

            // Garante que ele apareça acima do Principal
            form.Owner = _formPrincipal;
            form.StartPosition = FormStartPosition.CenterScreen;

            // Quando o "Adicionar" for fechado, também fecha o "Selecionar"
            form.FormClosed += (s, args) => this.Close();

            form.Show();           // Abre o formulário
            form.BringToFront();   // Garante que fique na frente
        }
    }
}
