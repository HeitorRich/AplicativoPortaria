using AplicativoPortaria;
using AplicativoPortaria.Properties;
using ExcelDataReader;
using Google.Protobuf.WellKnownTypes;
using IWshRuntimeLibrary; // Requer COM: Windows Script Host Object Model
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Mysqlx.Session;
using Org.BouncyCastle.Cms;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net.Quic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.PropertyGridInternal;


namespace Teste
{
    public partial class Principal : Form
    {
        conectarBd data = new conectarBd();
        SqlConnection Conexao;
        bool alterar = false;
        //cira as variáveis locais, usuário, largura da tela e altura da tela (ex: 1920x1080)
        string usuario_local;
        int larguraTela;
        int alturaTela;
        private SqlDataAdapter adapterGlobal;
        private DataTable tabelaGlobal;
        private string nomeTabelaGlobal;
        //Estiliza os botões

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        private void ConfigurarBotoes(Button btn)
        {
            GraphicsPath path = new GraphicsPath();
            int raio = 20; // raio dos cantos

            if (btn != btnColaboradores)
            {
                path.AddArc(0, 0, raio, raio, 180, 90); // canto superior esquerdo
                path.AddArc(btn.Width - raio, 0, raio, raio, 270, 90); // canto superior direito
                path.AddArc(btn.Width - raio, btn.Height - raio, raio, raio, 0, 90); // canto inferior direito
                path.AddArc(0, btn.Height - raio, raio, raio, 90, 90); // canto inferior esquerdo
                path.CloseFigure();
            }
            else
            {
                path.StartFigure();
                path.AddLine(0, 0, btn.Width - raio, 0); // topo reto

                // canto superior direito
                path.AddArc(btn.Width - raio, 0, raio, raio, 270, 90);

                // lado direito
                path.AddLine(btn.Width, raio, btn.Width, btn.Height - raio);

                // canto inferior direito
                path.AddArc(btn.Width - raio, btn.Height - raio, raio, raio, 0, 90);

                // base reta até a esquerda
                path.AddLine(btn.Width - raio, btn.Height, 0, btn.Height);

                // lado esquerdo reto para cima
                path.AddLine(0, btn.Height, 0, 0);

                path.CloseFigure();
            }

            btn.Region = new Region(path);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;

        }

        private void dgvDados_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvDados.Visible == false)
            {
                return;
            }

            colIndex = dgvDados.CurrentCell.ColumnIndex;
            if (e.KeyCode == Keys.Enter)
            {
                if (dgvDados.Columns[colIndex].HeaderText == "Horário de saída" && dgvDados.CurrentCell.Value.ToString() == "Em aberto")
                {
                    e.Handled = true;
                    btn_editar_Click(this, EventArgs.Empty);
                }
            }

        }

        private void Principal_Load(object sender, EventArgs e)
        {

            //obtem a largura e altura da tela
            larguraTela = Screen.PrimaryScreen.Bounds.Width;
            alturaTela = Screen.PrimaryScreen.Bounds.Height;

            //esconde o botão deletar
            btnCriarUsuario.Visible = false;
            lblInsertPass.Visible = false;
            txtInsertSenha.PasswordChar = '*';
            lblInsertUser.Visible = false;
            txtInsertSenha.Visible = false;
            txtInsertUsuario.Visible = false;
            panel2.Visible = false;
            //se o usuário for administrador ele exibe o botão e permite a edição das células
            if (usuario_local == "administrador")
            {
                btnCriarUsuario.Visible = true;
                lblInsertPass.Visible = true;
                lblInsertUser.Visible = true;
                txtInsertSenha.Visible = true;
                txtInsertUsuario.Visible = true;
                panel2.Visible = true;
                dgvDados.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgvDados.EditMode = DataGridViewEditMode.EditOnEnter;

                dgvColaboradores.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgvColaboradores.EditMode = DataGridViewEditMode.EditOnEnter;
            }



            //atribui os eventos
            dtPicker.PreviewKeyDown += dtPicker_PreviewKeyDown;
            dtPicker.Leave += DtPicker_Leave;
            dgvDados.ColumnHeaderMouseClick += dgvDados_ColumnHeaderMouseClick;
            dgvColaboradores.CellBeginEdit += dgvColaboradores_CellBeginEdit;
            dgvColaboradores.CellValueChanged += dgvColaboradores_CellValueChanged;
            dgvDados.Sorted += dgvDados_Sorted;
            dgvDados.CellDoubleClick += dgvDados_CellDoubleClick;
            dgvColaboradores.CellDoubleClick += dgvColaboradores_CellDoubleClick;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvDados.KeyDown += dgvDados_KeyDown;
            btnColaboradores.MouseClick += btnColaboradores_MouseClick;
            dgvColaboradores.SelectionChanged += dgvColaboradores_SelectionChanged;
            //centraliza o símbolo da bandeirante no centro superior da tela
            //pcBox1.Size = new Size(larguraTela / 11, alturaTela / 21);
            //pcBox1.Left = (larguraTela - pcBox1.Width) / 2;
            //pcBox1.Top = 0;


            //chama a função que arredonda os botões
            ConfigurarBotoes(btnAdicionar);
            ConfigurarBotoes(btnSair);
            ConfigurarBotoes(btnEditar);

            configurarTamanhos(dgvDados);
            configurarTamanhos(dgvColaboradores);
            AtualizarDgv(dgvDados, "caminhao");

            SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 0, "Pesquise pelo motorista, empresa, placa, rg, setor, veículo...");
        }


        public Principal(string usuario)
        {
            InitializeComponent();

            //armazena o usuário em uma variavel local
            usuario_local = usuario;
            //inicializa maximizado
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            //não permite o redirecionamento da página
            MaximizeBox = false;
            MinimizeBox = true;

            lblUser.Text = "Usuário: " + usuario_local;
        }



        private void configurarTamanhos(DataGridView dgv)
        {
            dgv.MaximumSize = new Size(larguraTela - (larguraTela / 50), alturaTela - (alturaTela / 4));
            dgv.Size = dgv.MaximumSize;
            dgv.Left = (larguraTela - dgv.Width) / 2;



            panel1.Width = larguraTela;
            panel1.Top = 0;
            panel1.Height = alturaTela / 15;

            dgv.Top = panel1.Height + btnAdicionar.Height + (panel1.Height / 4);

            btnSair.Left = dgv.Right - btnSair.Width;
            btnSair.Top = (panel1.Height - btnSair.Height) / 2;
            lblUser.Left = btnSair.Left - lblUser.Width - 5;
            lblUser.Top = btnSair.Top;

            btnAdicionar.Top = (panel1.Height - btnSair.Height) / 2;
            btnEditar.Top = (panel1.Height - btnSair.Height) / 2;

            panelAberto.Size = new Size(larguraTela / 13, alturaTela / 20);
            panelFechado.Size = new Size(larguraTela / 13, alturaTela / 20);

            pcBoxVermelho.Size = new Size(panelFechado.Width / 3, panelFechado.Height / 2);

            pcBoxVerde.Size = new Size(panelAberto.Width / 3, panelAberto.Height / 2);

            Aberto.Anchor = AnchorStyles.Left;
            Aberto.Left = pcBoxVerde.Width;

            pcBoxVermelho.Top = (panelAberto.Height - pcBoxVermelho.Height) / 2;
            pcBoxVerde.Top = (panelAberto.Height - pcBoxVermelho.Height) / 2;

            Fechado.Anchor = AnchorStyles.Left;
            Fechado.Left = pcBoxVermelho.Width;

            panelAberto.Top = dgv.Bottom + ((alturaTela - dgv.Bottom) - panelAberto.Height) / 2;

            panelFechado.Top = dgv.Bottom + ((alturaTela - dgv.Bottom) - panelFechado.Height) / 2;

            Aberto.Font = new Font("Verdana", larguraTela / 160);
            Fechado.Font = new Font("Verdana", larguraTela / 160);
            Aberto.Top = (panelAberto.Height - Aberto.Height) / 2;
            Fechado.Top = (panelAberto.Height - Aberto.Height) / 2;

            panelAberto.Left = (larguraTela / 3) + panelAberto.Width;
            panelFechado.Left = larguraTela / 2 + panelAberto.Width;



            btnAdicionar.Left = panel1.Width / 16;
            btnEditar.Left = (panel1.Width / 16) + btnAdicionar.Width + 5;


            txtSearch.Width = larguraTela - (btnSair.Width * 2) - btnAdicionar.Width - btnEditar.Width - (lblUser.Width * 2);
            txtSearch.Left = (larguraTela - txtSearch.Width) / 2;
            txtSearch.Top = btnAdicionar.Top;


            btnColaboradores.Left = dgvDados.Left;


            btnColaboradores.MaximumSize = new Size(275, 25);
            btnColaboradores.Size = btnColaboradores.MaximumSize;


            btnColaboradores.Top = dgvDados.Bottom - dgv.Height - btnColaboradores.Height;

            btnColaboradores.BackColor = Color.White;
            tirarBordaBotao(btnColaboradores);
        }
        //evento que é chamado quando o usuário sai do datetimepicker que foi criado ao clicar na célula editar

        private void tirarBordaBotao(Button botao)
        {
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.FlatAppearance.MouseDownBackColor = Color.Transparent;
            botao.FlatAppearance.MouseOverBackColor = Color.Transparent;
            botao.TabStop = false;
        }
        private void DtPicker_Leave(object? sender, EventArgs e)
        {

            //permite a seleção programaticamente (por código)
            dgvDados.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvDados.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvDados.ReadOnly = true;
            dtPicker.Visible = false;

            //se o usuário alterou o valor da célula em questão ele progride
            if (dtPicker.Text != dgvDados[colIndex, rowIndex].Value.ToString())
            {
                //exibe uma mensage de confirmação
                DialogResult result = MessageBox.Show($"Deseja realmente editar esse registro para {dtPicker.Text} ?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // se o usuário clicar em sim 
                if (result == DialogResult.Yes)
                {
                    //conecta com o banco de dados
                    string linhaConexao = data.conectar();
                    string sql;
                    Conexao = new SqlConnection(linhaConexao);

                    sql = "UPDATE Caminhao SET saida = @horario WHERE id = @id";
                    SqlCommand comando = new SqlCommand(sql, Conexao);

                    // Usa o valor real do DateTimePicker, que será convertido corretamente para SQL TIME
                    comando.Parameters.AddWithValue("@horario", dtPicker.Text + " " + DateTime.Now.ToString("dd/MM/yyyy"));

                    comando.Parameters.AddWithValue("@id", idHorario);

                    //abre a conexão
                    Conexao.Open();

                    //executa o comando
                    comando.ExecuteNonQuery();

                    sql = "UPDATE Caminhao SET porteiro = @usuario WHERE id = @id";
                    comando = new SqlCommand(sql, Conexao);
                    comando.Parameters.AddWithValue("@id", idHorario);
                    comando.Parameters.AddWithValue("@usuario", usuario_local);
                    comando.ExecuteNonQuery();

                    MessageBox.Show("Valor alterado.");

                    //atualiza, conectando no banco de dados novamente
                    AtualizarDgv(dgvDados, "caminhao");

                }

            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            // exibe na tela a aba de adição (Adicionar.cs)
            Selecionar form = new Selecionar(this, usuario_local, dgvDados, dgvColaboradores);
            form.ShowDialog();
        }

        public void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtSearch.Text.Trim().Replace("'", "''"); // evita erro com apóstrofo
            if (dgvDados.Visible == false && dgvColaboradores.Visible == true)
            {
                if (string.IsNullOrWhiteSpace(filtro))
                {
                    (dgvColaboradores.DataSource as DataTable).DefaultView.RowFilter = "";
                    DgvDefault(dgvColaboradores);
                }
                else
                {
                    // Exemplo: buscar em múltiplas colunas
                    string filtroFinal = $"nome LIKE '%{filtro}%' OR modelo LIKE '%{filtro}%' OR placa LIKE '%{filtro}%' OR cor LIKE '%{filtro}%'";
                    (dgvColaboradores.DataSource as DataTable).DefaultView.RowFilter = filtroFinal;
                    DgvDefault(dgvColaboradores);
                }
                return;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(filtro))
                {
                    (dgvDados.DataSource as DataTable).DefaultView.RowFilter = "";
                    DgvDefault(dgvDados);
                }
                else
                {
                    // Exemplo: buscar em múltiplas colunas
                    string filtroFinal = $"motorista LIKE '%{filtro}%' OR empresa LIKE '%{filtro}%' OR placa LIKE '%{filtro}%' OR rg LIKE '%{filtro}%' OR saida LIKE '%{filtro}%' OR setor LIKE '%{filtro}%' OR veiculo LIKE '%{filtro}%' OR porteiro LIKE '%{filtro}%'";
                    (dgvDados.DataSource as DataTable).DefaultView.RowFilter = filtroFinal;
                    DgvDefault(dgvDados);
                }
            }

        }

        public void AtualizarDgv(DataGridView dgv, string linha)
        {
            //função que atualiza o datagridview (tabela)
            try
            {
                // conecta com o baco de dados
                string linhaConexao = data.conectar();
                Conexao = new SqlConnection(linhaConexao);

                //define a altura padrão das linhas
                dgv.RowTemplate.Height = 50;

                //string sql com o comando ( seleciona todos os itens da tabela caminhão )
                string sql = $"SELECT * FROM {linha}";
                //transforma a string no comando
                SqlCommand comando = new SqlCommand(sql, Conexao);
                // armazena a resposta do sql em um adapter

                //SqlDataAdapter adapter = new SqlDataAdapter(comando);
                //DataSet ds = new DataSet();
                //adapter.Fill(ds, $"{linha}");
                //dgv.DataSource = ds.Tables[$"{linha}"];
                adapterGlobal = new SqlDataAdapter(comando);
                tabelaGlobal = new DataTable();
                adapterGlobal.Fill(tabelaGlobal);
                dgv.DataSource = tabelaGlobal;
                nomeTabelaGlobal = linha;

                //chama a função que cria a coluna de status
                createIndex();


                //define o estilo padrão do datagridview
                DgvDefault(dgv);

                if (dgv == dgvDados)
                {
                    dgvDados.Columns["id"].Visible = false;
                    //nome do cabeçalho para ficar mais atrativo ao usuário
                    dgvDados.Columns["motorista"].HeaderText = "Motorista";
                    dgvDados.Columns["placa"].HeaderText = "Placa";
                    dgvDados.Columns["dia"].HeaderText = "Data";
                    dgvDados.Columns["empresa"].HeaderText = "Empresa";
                    dgvDados.Columns["entrada"].HeaderText = "Horário de entrada";
                    dgvDados.Columns["saida"].HeaderText = "Placa do veículo";
                    dgvDados.Columns["rg"].HeaderText = "Rg ou CPF";
                    dgvDados.Columns["saida"].HeaderText = "Horário de saída";
                    dgvDados.Columns["setor"].HeaderText = "Setor";
                    dgvDados.Columns["veiculo"].HeaderText = "Veículo";
                    dgvDados.Columns["porteiro"].HeaderText = "Responsável";
                    dgvDados.Sort(dgvDados.Columns["status"], ListSortDirection.Descending);
                    dgvDados.Columns["colAcao"].Width = 25;
                }
                else if (dgv == dgvColaboradores)
                {
                    dgvColaboradores.Columns["cracha"].HeaderText = "Crachá";
                    dgvColaboradores.Columns["nome"].HeaderText = "Nome";
                    dgvColaboradores.Columns["modelo"].HeaderText = "Modelo";
                    dgvColaboradores.Columns["placa"].HeaderText = "Placa";
                    dgvColaboradores.Columns["cor"].HeaderText = "Cor";
                    dgvColaboradores.Columns["semana"].HeaderText = "Semana";
                    dgvColaboradores.Columns["porteiro"].HeaderText = "Responsável";
                    dgvColaboradores.Columns["insert_data"].HeaderText = "Data de inserção/Horário";
                    dgvColaboradores.Columns["id"].Visible = false;
                }

                if (usuario_local == "administrador")
                {
                    dgv.ReadOnly = false;
                    btnSalvar.Visible = true;
                }
                else
                {
                    dgv.ReadOnly = true;
                    btnSalvar.Visible = false;
                }
            }
            catch (Exception ex)
            {
                //mensagem de erro, caso dê
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // se a conexão não for vazia ele fecha a conexão
                if (Conexao != null)
                {
                    Conexao.Close();
                }
            }
        }

        private void dgvColaboradores_SelectionChanged(object senders, EventArgs e)
        {
            if (usuario_local == "administrador") { return; }
            dgvColaboradores.ReadOnly = true;
            dgvColaboradores.EndEdit();
        }


        //função que determina a formatação do datagridview
        public void DgvDefault(DataGridView dgv)
        {
            dgv.AllowUserToResizeColumns = false;

            // seleciona a linha inteira
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("Verdana", 12);
            //deixa tods as colunas com autosize ativado
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.HeaderText != "colAcao")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

            }

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.IndianRed;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Verdana", 12);

            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgv.BackgroundColor = Color.White;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            dgv.RowsDefaultCellStyle.BackColor = Color.LightGray;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            int raio = 20;
            GraphicsPath path = new GraphicsPath();

            path.AddLine(0, 0, dgv.Width - raio, 0);
            path.AddArc(dgv.Width - raio, 0, raio, raio, 270, 90);
            path.AddArc(dgv.Width - raio, dgv.Height - raio, raio, raio, 0, 90);
            path.AddArc(0, dgv.Height - raio, raio, raio, 90, 90);
            path.CloseAllFigures();

            dgv.Region = new Region(path);

            dgvDados.Sort(dgvDados.Columns["status"], ListSortDirection.Descending);

        }

        //criação das variáveis para o botão editar (tem que criar fora para ele ser acessível globalmente por esse código)
        DateTimePicker dtPicker = new DateTimePicker();
        int idHorario = 0;
        int rowIndex = 0;
        int colIndex = 0;

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (usuario_local == "administrador") { return; }
            if (dgvDados.Visible == true)
            {
                // armazena o número da coluna da célula selecionada
                if (dgvDados.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Selecione uma célula");
                    return;
                }
                colIndex = dgvDados.CurrentCell.ColumnIndex;


                //se a coluna for horário de saída e estiver em aberto ele deixa alterar o horário
                if (dgvDados.Columns[colIndex].HeaderText == "Horário de saída" && dgvDados.CurrentCell.Value.ToString() == "Em aberto")
                {
                    //pega a linha
                    rowIndex = dgvDados.CurrentCell.RowIndex;
                    //pega a coluna novamente
                    colIndex = dgvDados.CurrentCell.ColumnIndex;

                    //cria um retangulo com a localização da célula selecionada
                    Rectangle cellDisplayRect = dgvDados.GetCellDisplayRectangle(colIndex, rowIndex, true);

                    //armazena a localização desse retangulo
                    int x = cellDisplayRect.X;
                    int y = cellDisplayRect.Y;

                    //se não tiver o datetimepicker ele adiciona
                    if (!dgvDados.Controls.Contains(dtPicker))
                        dgvDados.Controls.Add(dtPicker);

                    //deixa o datetimepicker na localização da célula, capturada pelo retangulo
                    dtPicker.Bounds = cellDisplayRect;

                    //deixa o datetimepicker visível
                    dtPicker.Visible = true;
                    //formata o datetimepicker para armazenar apenas o horário
                    dtPicker.Format = DateTimePickerFormat.Custom;
                    dtPicker.ShowUpDown = true;
                    dtPicker.CustomFormat = "HH:mm";
                    dtPicker.Font = new Font("Verdana", 12);
                    dtPicker.Location = new Point(x, y + 10);

                    //pega o id da alteração em questão, para atualizar também no banco de dados.
                    idHorario = Convert.ToInt32(dgvDados.Rows[rowIndex].Cells["id"].Value);

                    //foca  no datetimepicker para o usuário inserir o horário
                    dtPicker.Focus();
                }
                //verifica se é o horário de saída, mas ele está com um horário inserido
                else if (dgvDados.Columns[colIndex].HeaderText == "Horário de saída")
                {
                    MessageBox.Show("Horário de saida já inserido");
                }
                //se não for a coluna horário de saida, ele da uma mensagem que não pode alterar esse campo
                else
                {
                    MessageBox.Show("Não é possível alterar esse campo.");
                }
            }
            else if (dgvColaboradores.Visible == true)
            {

                // armazena o número da coluna da célula selecionada
                if (dgvColaboradores.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Selecione uma célula");
                    return;
                }
                rowIndex = dgvColaboradores.CurrentCell.RowIndex;
                colIndex = dgvColaboradores.CurrentCell.ColumnIndex;

                if (dgvColaboradores.Columns[colIndex].Name == "placa" | dgvColaboradores.Columns[colIndex].Name == "modelo" | dgvColaboradores.Columns[colIndex].Name == "cor")
                {
                    dgvColaboradores.ReadOnly = false;
                    dgvColaboradores.CurrentCell = dgvColaboradores.Rows[rowIndex].Cells[colIndex];
                    dgvColaboradores.EditMode = DataGridViewEditMode.EditOnEnter;
                    dgvColaboradores.BeginEdit(true);
                    alterar = true;
                }
                else
                {
                    MessageBox.Show("É possivel alterar apenas placa, modelo e cor do veículo.");
                }
            }
        }

        private void dgvDados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (usuario_local == "administrador") { return; }
            // armazena o número da coluna da célula selecionada
            colIndex = e.ColumnIndex;

            //se a coluna for horário de saída e estiver em aberto ele deixa alterar o horário
            if (dgvDados.Columns[colIndex].HeaderText == "Horário de saída" && dgvDados.CurrentCell.Value.ToString() == "Em aberto")
            {
                //pega a linha
                rowIndex = dgvDados.CurrentCell.RowIndex;
                //pega a coluna novamente
                colIndex = dgvDados.CurrentCell.ColumnIndex;

                //cria um retangulo com a localização da célula selecionada
                Rectangle cellDisplayRect = dgvDados.GetCellDisplayRectangle(colIndex, rowIndex, true);

                //armazena a localização desse retangulo
                int x = cellDisplayRect.X;
                int y = cellDisplayRect.Y;

                //se não tiver o datetimepicker ele adiciona
                if (!dgvDados.Controls.Contains(dtPicker))
                    dgvDados.Controls.Add(dtPicker);

                //deixa o datetimepicker na localização da célula, capturada pelo retangulo
                dtPicker.Bounds = cellDisplayRect;

                //deixa o datetimepicker visível
                dtPicker.Visible = true;
                //formata o datetimepicker para armazenar apenas o horário
                dtPicker.Format = DateTimePickerFormat.Custom;
                dtPicker.ShowUpDown = true;
                dtPicker.CustomFormat = "HH:mm";
                dtPicker.Font = new Font("Verdana", 12);
                dtPicker.Location = new Point(x, y + 10);

                //pega o id da alteração em questão, para atualizar também no banco de dados.
                idHorario = Convert.ToInt32(dgvDados.Rows[rowIndex].Cells["id"].Value);

                //foca  no datetimepicker para o usuário inserir o horário
                dtPicker.Focus();
            }
            //verifica se é o horário de saída, mas ele está com um horário inserido
            else if (dgvDados.Columns[colIndex].HeaderText == "Horário de saída")
            {
                MessageBox.Show("Horário de saida já inserido");
            }
            //se não for a coluna horário de saida, ele da uma mensagem que não pode alterar esse campo
            else
            {
                MessageBox.Show("Não é possível alterar esse campo.");
            }
        }

        private void dgvColaboradores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.btn_editar_Click(this, e);
        }

        // ao clicar na coluna "colAcao", ele reordena a coluna status que armazena 0 ou 1 
        private void dgvDados_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvDados.Columns[e.ColumnIndex].Name == "colAcao")
            {
                dgvDados.Sort(dgvDados.Columns["status"], ListSortDirection.Descending);
            }
        }

        // criar o index de status, que mostra a bolinha vermelha para os fechados e verde para em aberto
        private void createIndex()
        {
            dgvDados.Columns["status"].Visible = false;

            if (!dgvDados.Columns.Contains("colAcao"))
            {
                DataGridViewImageColumn colIcone = new DataGridViewImageColumn();
                colIcone.Name = "colAcao";
                colIcone.HeaderText = "";
                colIcone.ImageLayout = DataGridViewImageCellLayout.Zoom;
                colIcone.Width = 30;
                dgvDados.Columns.Insert(0, colIcone);
                colIcone.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            foreach (DataGridViewRow row in dgvDados.Rows)
            {
                var status = row.Cells["saida"].Value?.ToString(); // Coluna 8 = status

                if (status == "Em aberto")
                {
                    row.Cells["colAcao"].Value = new Bitmap(Resources.verde, new Size(24, 24));
                    row.Cells["status"].Value = 1;
                }
                else
                {
                    row.Cells["colAcao"].Value = new Bitmap(Resources.vermelho, new Size(24, 24));
                    row.Cells["status"].Value = 0;
                }


            }
        }

        //cada vez que o usuário reordenar as colunas chama a função createindex, que coloca o status do lado esquerdo no datagridview ( verde ou vermelho )
        private void dgvDados_Sorted(object sender, EventArgs e)
        {
            this.createIndex();
        }

        //quando apertar enter em um datetimepicker ele vai para próxima célula, ativando a função cellleave
        private void dtPicker_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter | e.KeyCode == Keys.Escape)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
            }

        }

        // verifica se a data é valida
        public static bool ValidarData(string data)
        {
            return DateTime.TryParseExact(
                data.Trim(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _ // ignora o valor convertido
            );
        }

        //travar duplo click na parte de cima
        protected override void WndProc(ref Message m)
        {
            const int WM_NCLBUTTONDBLCLK = 0x00A3; // Duplo clique na barra de título
            const int WM_NCLBUTTONDOWN = 0x00A1;  // Clique pressionado em uma parte da área não cliente
            const int HTCAPTION = 0x02;    // Área da barra de título (para arrastar)

            // Bloqueia o duplo clique para maximizar
            if (m.Msg == WM_NCLBUTTONDBLCLK && m.WParam.ToInt32() == HTCAPTION)
                return;

            // Bloqueia o clique simples na title bar (impede arrastar)
            if (m.Msg == WM_NCLBUTTONDOWN && m.WParam.ToInt32() == HTCAPTION)
                return;

            base.WndProc(ref m);
        }

        //editar coluna
        public void editar_coluna(int row, int col, string value)
        {
            if (usuario_local == "administrador") { return; }
            alterar = false;
            if (value == null)
            {
                AtualizarDgv(dgvDados, "caminhao");
                return;
            }


            DialogResult result = MessageBox.Show($"Deseja realmente mudar {dgvColaboradores.Columns[col].Name} para {value}?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {


                try
                {
                    //conecta com o banco de dados
                    string linhaConexao = data.conectar();
                    string sql;
                    string cracha = dgvColaboradores.Rows[row].Cells["cracha"].Value.ToString();
                    string column_name = dgvColaboradores.Columns[col].Name;

                    Conexao = new SqlConnection(linhaConexao);

                    sql = $"UPDATE Colaborador SET {column_name} = @value WHERE cracha = @cracha";
                    SqlCommand comando = new SqlCommand(sql, Conexao);

                    // Usa o valor real do DateTimePicker, que será convertido corretamente para SQL TIME

                    comando.Parameters.AddWithValue("@value", value);

                    comando.Parameters.AddWithValue("@cracha", cracha);

                    //abre a conexão
                    Conexao.Open();

                    //executa o comando
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Valor Alterado");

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
            else
            {
                dgvColaboradores.Rows[row].Cells[col].Value = valorAntigo;
                return;
            }
        }
        private string valorAntigo;
        public void dgvColaboradores_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (usuario_local == "administrador") { return; }
            valorAntigo = dgvColaboradores.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
        }


        public void dgvColaboradores_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (usuario_local == "administrador") { return; }

            if (alterar == false)
            {
                return;
            }

            int row = e.RowIndex;
            int col = e.ColumnIndex;
            string value = dgvColaboradores.Rows[row].Cells[col].Value.ToString();
            if (value != valorAntigo && (dgvColaboradores.Columns[col].Name == "modelo" | dgvColaboradores.Columns[col].Name == "placa") | dgvColaboradores.Columns[col].Name == "cor")
            {
                editar_coluna(row, col, value);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            var login = new Login();
            usuario_local = "";
            this.Hide();
            login.Closed += (s, args) => this.Close();
            login.Show();
        }

        private void btnCriarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (!txtInsertUsuario.Text.IsNullOrEmpty() && !txtInsertSenha.Text.IsNullOrEmpty())
                {
                    string data_source = data.conectar();
                    string sql;
                    using (SqlConnection conexao = new SqlConnection(data_source))
                    {
                        sql = $"insert into porteiro (usuario, senha) values (@usuario, @senha);";
                        using (SqlCommand comando = new SqlCommand(sql, conexao))
                        {
                            comando.Parameters.AddWithValue("@usuario", txtInsertUsuario.Text);

                            comando.Parameters.AddWithValue("@senha", txtInsertSenha.Text);

                            conexao.Open();

                            //executa o comando
                            comando.ExecuteNonQuery();
                        }
                    }
                    txtInsertSenha.Text = "";
                    txtInsertUsuario.Text = "";
                    MessageBox.Show("Usuário inserido com sucesso");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Text, ex.Message);
            }
            finally
            {
                Conexao.Close();
            }
        }

        private void btnColaboradores_Click(object sender, EventArgs e)
        {

        }

        private void btnColaboradores_MouseClick(object sender, MouseEventArgs e)
        {
            int metade = btnColaboradores.Width / 2;

            if (e.X < metade)
            {
                dgvDados.Visible = true;
                dgvColaboradores.Visible = false;
                btnColaboradores.Image = Resources.botao2;
                panelAberto.Visible = true;
                panelFechado.Visible = true;
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 0, "Pesquise pelo motorista, empresa, placa, rg, setor, veículo...");
            }
            else
            {
                dgvDados.Visible = false;
                btnColaboradores.Image = Resources.botao;
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 0, "Pesquise pelo nome, modelo, placa ou cor do veículo");
                dgvColaboradores.Visible = true;
                panelAberto.Visible = false;
                panelFechado.Visible = false;
                AtualizarDgv(dgvColaboradores, "colaborador");

            }
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (adapterGlobal != null && tabelaGlobal != null)
                {
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapterGlobal);
                    adapterGlobal.Update(tabelaGlobal);
                    MessageBox.Show("Alterações salvas com sucesso!");
                }
                else
                {
                    MessageBox.Show("Nenhuma tabela carregada para salvar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar alterações: " + ex.Message);
            }

        }
    }

}
