namespace Teste
{
    partial class Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            btnAdicionar = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dgvDados = new DataGridView();
            btnEditar = new Button();
            pcBoxVermelho = new PictureBox();
            panel1 = new Panel();
            pcBoxVerde = new PictureBox();
            btnSair = new Button();
            Fechado = new Label();
            panelFechado = new Panel();
            panelAberto = new Panel();
            Aberto = new Label();
            lblUser = new Label();
            txtSearch = new TextBox();
            btnCriarUsuario = new Button();
            txtInsertUsuario = new TextBox();
            txtInsertSenha = new TextBox();
            lblInsertUser = new Label();
            lblInsertPass = new Label();
            panel2 = new Panel();
            dgvColaboradoresSearch = new DataGridView();
            btnColaboradores = new Button();
            dgvColaboradores = new DataGridView();
            btnSalvar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcBoxVermelho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcBoxVerde).BeginInit();
            panelFechado.SuspendLayout();
            panelAberto.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradoresSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).BeginInit();
            SuspendLayout();
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Calibri", 12F);
            btnAdicionar.ForeColor = SystemColors.ActiveCaptionText;
            btnAdicionar.Location = new Point(12, 42);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(132, 28);
            btnAdicionar.TabIndex = 10;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dgvDados
            // 
            dgvDados.AllowUserToAddRows = false;
            dgvDados.AllowUserToDeleteRows = false;
            dgvDados.AllowUserToResizeRows = false;
            dgvDados.BackgroundColor = Color.LightGray;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDados.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDados.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvDados.GridColor = Color.Gray;
            dgvDados.Location = new Point(12, 71);
            dgvDados.MultiSelect = false;
            dgvDados.Name = "dgvDados";
            dgvDados.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvDados.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvDados.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvDados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDados.Size = new Size(1321, 525);
            dgvDados.TabIndex = 21;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Calibri", 12F);
            btnEditar.Location = new Point(150, 42);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(64, 28);
            btnEditar.TabIndex = 23;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btn_editar_Click;
            // 
            // pcBoxVermelho
            // 
            pcBoxVermelho.Image = AplicativoPortaria.Properties.Resources.vermelho;
            pcBoxVermelho.Location = new Point(4, 10);
            pcBoxVermelho.Name = "pcBoxVermelho";
            pcBoxVermelho.Size = new Size(32, 31);
            pcBoxVermelho.SizeMode = PictureBoxSizeMode.Zoom;
            pcBoxVermelho.TabIndex = 25;
            pcBoxVermelho.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Location = new Point(-2, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1376, 41);
            panel1.TabIndex = 26;
            // 
            // pcBoxVerde
            // 
            pcBoxVerde.Image = AplicativoPortaria.Properties.Resources.verde;
            pcBoxVerde.Location = new Point(3, 10);
            pcBoxVerde.Name = "pcBoxVerde";
            pcBoxVerde.Size = new Size(31, 31);
            pcBoxVerde.SizeMode = PictureBoxSizeMode.Zoom;
            pcBoxVerde.TabIndex = 27;
            pcBoxVerde.TabStop = false;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.IndianRed;
            btnSair.Font = new Font("Calibri", 12F);
            btnSair.ForeColor = Color.Transparent;
            btnSair.Location = new Point(1181, 42);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(152, 28);
            btnSair.TabIndex = 28;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // Fechado
            // 
            Fechado.AutoSize = true;
            Fechado.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fechado.Location = new Point(39, 17);
            Fechado.Name = "Fechado";
            Fechado.Size = new Size(75, 18);
            Fechado.TabIndex = 29;
            Fechado.Text = "Fechado";
            // 
            // panelFechado
            // 
            panelFechado.Controls.Add(Fechado);
            panelFechado.Controls.Add(pcBoxVermelho);
            panelFechado.Location = new Point(792, 513);
            panelFechado.Name = "panelFechado";
            panelFechado.Size = new Size(129, 54);
            panelFechado.TabIndex = 30;
            // 
            // panelAberto
            // 
            panelAberto.Controls.Add(Aberto);
            panelAberto.Controls.Add(pcBoxVerde);
            panelAberto.Location = new Point(927, 513);
            panelAberto.Name = "panelAberto";
            panelAberto.Size = new Size(136, 54);
            panelAberto.TabIndex = 31;
            // 
            // Aberto
            // 
            Aberto.AutoSize = true;
            Aberto.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Aberto.Location = new Point(36, 17);
            Aberto.Name = "Aberto";
            Aberto.Size = new Size(92, 18);
            Aberto.TabIndex = 32;
            Aberto.Text = "Em aberto";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.IndianRed;
            lblUser.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.ForeColor = SystemColors.ControlLightLight;
            lblUser.Location = new Point(1024, 48);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(79, 23);
            lblUser.TabIndex = 32;
            lblUser.Text = "Usuario: ";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(456, 43);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(191, 31);
            txtSearch.TabIndex = 33;
            // 
            // btnCriarUsuario
            // 
            btnCriarUsuario.Font = new Font("Calibri", 9.75F);
            btnCriarUsuario.Location = new Point(22, 8);
            btnCriarUsuario.Name = "btnCriarUsuario";
            btnCriarUsuario.Size = new Size(153, 23);
            btnCriarUsuario.TabIndex = 35;
            btnCriarUsuario.Text = "Criar usuário";
            btnCriarUsuario.UseVisualStyleBackColor = true;
            btnCriarUsuario.Visible = false;
            btnCriarUsuario.Click += btnCriarUsuario_Click;
            // 
            // txtInsertUsuario
            // 
            txtInsertUsuario.Location = new Point(75, 37);
            txtInsertUsuario.Name = "txtInsertUsuario";
            txtInsertUsuario.Size = new Size(100, 23);
            txtInsertUsuario.TabIndex = 36;
            txtInsertUsuario.Visible = false;
            // 
            // txtInsertSenha
            // 
            txtInsertSenha.Location = new Point(75, 65);
            txtInsertSenha.Name = "txtInsertSenha";
            txtInsertSenha.Size = new Size(100, 23);
            txtInsertSenha.TabIndex = 37;
            txtInsertSenha.Visible = false;
            // 
            // lblInsertUser
            // 
            lblInsertUser.AutoSize = true;
            lblInsertUser.Font = new Font("Calibri", 9.75F);
            lblInsertUser.Location = new Point(22, 45);
            lblInsertUser.Name = "lblInsertUser";
            lblInsertUser.Size = new Size(51, 15);
            lblInsertUser.TabIndex = 38;
            lblInsertUser.Text = "Usuário";
            lblInsertUser.Visible = false;
            // 
            // lblInsertPass
            // 
            lblInsertPass.AutoSize = true;
            lblInsertPass.Font = new Font("Calibri", 9.75F);
            lblInsertPass.Location = new Point(22, 68);
            lblInsertPass.Name = "lblInsertPass";
            lblInsertPass.Size = new Size(40, 15);
            lblInsertPass.TabIndex = 39;
            lblInsertPass.Text = "Senha";
            lblInsertPass.Visible = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvColaboradoresSearch);
            panel2.Controls.Add(txtInsertSenha);
            panel2.Controls.Add(lblInsertPass);
            panel2.Controls.Add(btnCriarUsuario);
            panel2.Controls.Add(lblInsertUser);
            panel2.Controls.Add(txtInsertUsuario);
            panel2.Location = new Point(575, 304);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 100);
            panel2.TabIndex = 40;
            panel2.Visible = false;
            // 
            // dgvColaboradoresSearch
            // 
            dgvColaboradoresSearch.AllowUserToAddRows = false;
            dgvColaboradoresSearch.AllowUserToDeleteRows = false;
            dgvColaboradoresSearch.AllowUserToResizeRows = false;
            dgvColaboradoresSearch.BackgroundColor = Color.LightGray;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvColaboradoresSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvColaboradoresSearch.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvColaboradoresSearch.DefaultCellStyle = dataGridViewCellStyle5;
            dgvColaboradoresSearch.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvColaboradoresSearch.GridColor = Color.Gray;
            dgvColaboradoresSearch.Location = new Point(-593, -162);
            dgvColaboradoresSearch.MultiSelect = false;
            dgvColaboradoresSearch.Name = "dgvColaboradoresSearch";
            dgvColaboradoresSearch.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvColaboradoresSearch.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvColaboradoresSearch.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvColaboradoresSearch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvColaboradoresSearch.Size = new Size(1321, 525);
            dgvColaboradoresSearch.TabIndex = 44;
            dgvColaboradoresSearch.Visible = false;
            // 
            // btnColaboradores
            // 
            btnColaboradores.BackColor = Color.Transparent;
            btnColaboradores.BackgroundImage = AplicativoPortaria.Properties.Resources.botao2;
            btnColaboradores.BackgroundImageLayout = ImageLayout.None;
            btnColaboradores.Font = new Font("Calibri", 12F);
            btnColaboradores.Location = new Point(132, 69);
            btnColaboradores.Name = "btnColaboradores";
            btnColaboradores.Size = new Size(283, 35);
            btnColaboradores.TabIndex = 42;
            btnColaboradores.UseVisualStyleBackColor = false;
            btnColaboradores.Click += btnColaboradores_Click;
            // 
            // dgvColaboradores
            // 
            dgvColaboradores.AllowUserToAddRows = false;
            dgvColaboradores.AllowUserToDeleteRows = false;
            dgvColaboradores.AllowUserToResizeRows = false;
            dgvColaboradores.BackgroundColor = Color.LightGray;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvColaboradores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvColaboradores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvColaboradores.DefaultCellStyle = dataGridViewCellStyle8;
            dgvColaboradores.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvColaboradores.GridColor = Color.Gray;
            dgvColaboradores.Location = new Point(-2, 142);
            dgvColaboradores.MultiSelect = false;
            dgvColaboradores.Name = "dgvColaboradores";
            dgvColaboradores.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Control;
            dataGridViewCellStyle9.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvColaboradores.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvColaboradores.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvColaboradores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvColaboradores.Size = new Size(1321, 525);
            dgvColaboradores.TabIndex = 43;
            dgvColaboradores.Visible = false;
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Calibri", 12F);
            btnSalvar.Location = new Point(220, 42);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(64, 28);
            btnSalvar.TabIndex = 44;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1284, 658);
            Controls.Add(btnSalvar);
            Controls.Add(dgvColaboradores);
            Controls.Add(btnColaboradores);
            Controls.Add(panel2);
            Controls.Add(txtSearch);
            Controls.Add(lblUser);
            Controls.Add(panelAberto);
            Controls.Add(panelFechado);
            Controls.Add(btnSair);
            Controls.Add(btnEditar);
            Controls.Add(dgvDados);
            Controls.Add(btnAdicionar);
            Controls.Add(panel1);
            Name = "Principal";
            Text = "Portaria";
            WindowState = FormWindowState.Maximized;
            Load += Principal_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDados).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcBoxVermelho).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcBoxVerde).EndInit();
            panelFechado.ResumeLayout(false);
            panelFechado.PerformLayout();
            panelAberto.ResumeLayout(false);
            panelAberto.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradoresSearch).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdicionar;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DataGridView dgvDados;
        private Button btnEditar;
        private PictureBox pcBoxVermelho;
        private Panel panel1;
        private PictureBox pcBoxVerde;
        private Button btnSair;
        private Label Fechado;
        private Panel panelFechado;
        private Panel panelAberto;
        private Label Aberto;
        private Label lblUser;
        private TextBox txtSearch;
        private Button btnCriarUsuario;
        private TextBox txtInsertUsuario;
        private TextBox txtInsertSenha;
        private Label lblInsertUser;
        private Label lblInsertPass;
        private Panel panel2;
        private Button btnColaboradores;
        private DataGridView dgvColaboradores;
        private DataGridView dgvColaboradoresSearch;
        private Button btnSalvar;
    }
}
