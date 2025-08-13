namespace AplicativoPortaria
{
    partial class Selecionar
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
            button2 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(11, 104);
            button1.Name = "button1";
            button1.Size = new Size(145, 70);
            button1.TabIndex = 0;
            button1.Text = "Colaborador";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(197, 104);
            button2.Name = "button2";
            button2.Size = new Size(151, 70);
            button2.TabIndex = 1;
            button2.Text = "Utilitários";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(49, 33);
            label1.Name = "label1";
            label1.Size = new Size(261, 25);
            label1.TabIndex = 2;
            label1.Text = "Qual o tipo de entrada?";
            // 
            // Selecionar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(358, 190);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Selecionar";
            Text = "Selecionar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
    }
}