namespace AplicativoPortaria
{
    partial class Adicionar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            txtData = new DateTimePicker();
            txtEntrada = new DateTimePicker();
            txtSetor = new TextBox();
            txtPlaca = new TextBox();
            txtVeiculo = new TextBox();
            txtEmpresa = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtCpf = new TextBox();
            txtNome = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Verdana", 9F, FontStyle.Bold);
            button1.Location = new Point(87, 453);
            button1.Name = "button1";
            button1.Size = new Size(155, 33);
            button1.TabIndex = 58;
            button1.Text = "Ok";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtData
            // 
            txtData.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtData.Location = new Point(157, 14);
            txtData.Name = "txtData";
            txtData.Size = new Size(137, 22);
            txtData.TabIndex = 57;
            // 
            // txtEntrada
            // 
            txtEntrada.CustomFormat = "";
            txtEntrada.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtEntrada.Location = new Point(157, 303);
            txtEntrada.Name = "txtEntrada";
            txtEntrada.Size = new Size(137, 22);
            txtEntrada.TabIndex = 55;
            // 
            // txtSetor
            // 
            txtSetor.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtSetor.Location = new Point(157, 352);
            txtSetor.MaxLength = 20;
            txtSetor.Name = "txtSetor";
            txtSetor.Size = new Size(137, 22);
            txtSetor.TabIndex = 46;
            // 
            // txtPlaca
            // 
            txtPlaca.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtPlaca.Location = new Point(157, 249);
            txtPlaca.MaxLength = 8;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(137, 22);
            txtPlaca.TabIndex = 44;
            // 
            // txtVeiculo
            // 
            txtVeiculo.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtVeiculo.Location = new Point(157, 200);
            txtVeiculo.MaxLength = 20;
            txtVeiculo.Name = "txtVeiculo";
            txtVeiculo.Size = new Size(137, 22);
            txtVeiculo.TabIndex = 43;
            // 
            // txtEmpresa
            // 
            txtEmpresa.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtEmpresa.Location = new Point(157, 157);
            txtEmpresa.MaxLength = 30;
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.Size = new Size(137, 22);
            txtEmpresa.TabIndex = 42;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label9.Location = new Point(19, 252);
            label9.Name = "label9";
            label9.Size = new Size(43, 14);
            label9.TabIndex = 54;
            label9.Text = "Placa";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label8.Location = new Point(20, 208);
            label8.Name = "label8";
            label8.Size = new Size(55, 14);
            label8.TabIndex = 53;
            label8.Text = "Veículo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label7.Location = new Point(19, 160);
            label7.Name = "label7";
            label7.Size = new Size(64, 14);
            label7.TabIndex = 52;
            label7.Text = "Empresa";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label6.Location = new Point(20, 352);
            label6.Name = "label6";
            label6.Size = new Size(43, 14);
            label6.TabIndex = 51;
            label6.Text = "Setor";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label5.Location = new Point(20, 20);
            label5.Name = "label5";
            label5.Size = new Size(38, 14);
            label5.TabIndex = 50;
            label5.Text = "Data";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label3.Location = new Point(18, 303);
            label3.Name = "label3";
            label3.Size = new Size(132, 14);
            label3.TabIndex = 48;
            label3.Text = "Horário de entrada";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label2.Location = new Point(20, 116);
            label2.Name = "label2";
            label2.Size = new Size(72, 14);
            label2.TabIndex = 47;
            label2.Text = "Cpf ou RG";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9F, FontStyle.Bold);
            label1.Location = new Point(20, 64);
            label1.Name = "label1";
            label1.Size = new Size(69, 14);
            label1.TabIndex = 45;
            label1.Text = "Motorista";
            // 
            // txtCpf
            // 
            txtCpf.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtCpf.Location = new Point(157, 108);
            txtCpf.MaxLength = 15;
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(137, 22);
            txtCpf.TabIndex = 41;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtNome.Location = new Point(157, 64);
            txtNome.MaxLength = 20;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(137, 22);
            txtNome.TabIndex = 40;
            // 
            // Adicionar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 501);
            Controls.Add(button1);
            Controls.Add(txtData);
            Controls.Add(txtEntrada);
            Controls.Add(txtSetor);
            Controls.Add(txtPlaca);
            Controls.Add(txtVeiculo);
            Controls.Add(txtEmpresa);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCpf);
            Controls.Add(txtNome);
            Name = "Adicionar";
            Text = "Adicionar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DateTimePicker txtData;
        private DateTimePicker txtEntrada;
        private TextBox txtSetor;
        private TextBox txtPlaca;
        private TextBox txtVeiculo;
        private TextBox txtEmpresa;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtCpf;
        private TextBox txtNome;
    }
}