namespace encomenda
{
    partial class Form1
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
            cmbPizza = new ComboBox();
            cbxAzeitona = new CheckBox();
            cbxCogumelo = new CheckBox();
            cbxQueijo = new CheckBox();
            lblExtras = new Label();
            rdbSim = new RadioButton();
            rdbNao = new RadioButton();
            lblDesconto = new Label();
            txtQuantidade = new TextBox();
            lblQuantidade = new Label();
            btnCalcular = new Button();
            txtTotal = new TextBox();
            SuspendLayout();
            // 
            // cmbPizza
            // 
            cmbPizza.FormattingEnabled = true;
            cmbPizza.Location = new Point(69, 70);
            cmbPizza.Name = "cmbPizza";
            cmbPizza.Size = new Size(193, 23);
            cmbPizza.TabIndex = 0;
            // 
            // cbxAzeitona
            // 
            cbxAzeitona.AutoSize = true;
            cbxAzeitona.Location = new Point(137, 116);
            cbxAzeitona.Name = "cbxAzeitona";
            cbxAzeitona.Size = new Size(97, 19);
            cbxAzeitona.TabIndex = 1;
            cbxAzeitona.Text = "AZEITONA 1€";
            cbxAzeitona.UseVisualStyleBackColor = true;
            // 
            // cbxCogumelo
            // 
            cbxCogumelo.AutoSize = true;
            cbxCogumelo.Location = new Point(137, 141);
            cbxCogumelo.Name = "cbxCogumelo";
            cbxCogumelo.Size = new Size(106, 19);
            cbxCogumelo.TabIndex = 2;
            cbxCogumelo.Text = "COGUMELO 1€";
            cbxCogumelo.UseVisualStyleBackColor = true;
            // 
            // cbxQueijo
            // 
            cbxQueijo.AutoSize = true;
            cbxQueijo.Location = new Point(137, 166);
            cbxQueijo.Name = "cbxQueijo";
            cbxQueijo.Size = new Size(80, 19);
            cbxQueijo.TabIndex = 3;
            cbxQueijo.Text = "QUEIJO 2€";
            cbxQueijo.UseVisualStyleBackColor = true;
            // 
            // lblExtras
            // 
            lblExtras.AutoSize = true;
            lblExtras.Location = new Point(69, 141);
            lblExtras.Name = "lblExtras";
            lblExtras.Size = new Size(54, 15);
            lblExtras.TabIndex = 4;
            lblExtras.Text = "EXTRAS: ";
            // 
            // rdbSim
            // 
            rdbSim.AutoSize = true;
            rdbSim.Location = new Point(164, 281);
            rdbSim.Name = "rdbSim";
            rdbSim.Size = new Size(45, 19);
            rdbSim.TabIndex = 5;
            rdbSim.TabStop = true;
            rdbSim.Text = "SIM";
            rdbSim.UseVisualStyleBackColor = true;
            // 
            // rdbNao
            // 
            rdbNao.AutoSize = true;
            rdbNao.Location = new Point(211, 281);
            rdbNao.Name = "rdbNao";
            rdbNao.Size = new Size(51, 19);
            rdbNao.TabIndex = 6;
            rdbNao.TabStop = true;
            rdbNao.Text = "NÃO";
            rdbNao.UseVisualStyleBackColor = true;
            // 
            // lblDesconto
            // 
            lblDesconto.AutoSize = true;
            lblDesconto.Location = new Point(68, 283);
            lblDesconto.Name = "lblDesconto";
            lblDesconto.Size = new Size(93, 15);
            lblDesconto.TabIndex = 7;
            lblDesconto.Text = "DESCONTO 10%";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(162, 227);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(100, 23);
            txtQuantidade.TabIndex = 8;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(69, 230);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(87, 15);
            lblQuantidade.TabIndex = 9;
            lblQuantidade.Text = "QUANTIDADE: ";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(68, 340);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(164, 340);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(98, 23);
            txtTotal.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 445);
            Controls.Add(txtTotal);
            Controls.Add(btnCalcular);
            Controls.Add(lblQuantidade);
            Controls.Add(txtQuantidade);
            Controls.Add(lblDesconto);
            Controls.Add(rdbNao);
            Controls.Add(rdbSim);
            Controls.Add(lblExtras);
            Controls.Add(cbxQueijo);
            Controls.Add(cbxCogumelo);
            Controls.Add(cbxAzeitona);
            Controls.Add(cmbPizza);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPizza;
        private CheckBox cbxAzeitona;
        private CheckBox cbxCogumelo;
        private CheckBox cbxQueijo;
        private Label lblExtras;
        private RadioButton rdbSim;
        private RadioButton rdbNao;
        private Label lblDesconto;
        private TextBox txtQuantidade;
        private Label lblQuantidade;
        private Button btnCalcular;
        private TextBox txtTotal;
    }
}
