namespace AvaliacaoEscolar
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmCriarGrid = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmInserirDados = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCriarColunas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCalcular = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmMelhorFormando = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmCriarGrid,
            this.tsmInserirDados,
            this.tsmCriarColunas,
            this.tsmCalcular,
            this.tsmMelhorFormando});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1287, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmCriarGrid
            // 
            this.tsmCriarGrid.Name = "tsmCriarGrid";
            this.tsmCriarGrid.Size = new System.Drawing.Size(81, 20);
            this.tsmCriarGrid.Text = "CRIAR GRID";
            this.tsmCriarGrid.Click += new System.EventHandler(this.tsmCriarGrid_Click);
            // 
            // tsmInserirDados
            // 
            this.tsmInserirDados.Name = "tsmInserirDados";
            this.tsmInserirDados.Size = new System.Drawing.Size(102, 20);
            this.tsmInserirDados.Text = "INSERIR DADOS";
            this.tsmInserirDados.Click += new System.EventHandler(this.tsmInserirDados_Click);
            // 
            // tsmCriarColunas
            // 
            this.tsmCriarColunas.Name = "tsmCriarColunas";
            this.tsmCriarColunas.Size = new System.Drawing.Size(12, 20);
            // 
            // tsmCalcular
            // 
            this.tsmCalcular.Name = "tsmCalcular";
            this.tsmCalcular.Size = new System.Drawing.Size(78, 20);
            this.tsmCalcular.Text = "CALCULAR";
            this.tsmCalcular.Click += new System.EventHandler(this.tsmCalcular_Click);
            // 
            // tsmMelhorFormando
            // 
            this.tsmMelhorFormando.Name = "tsmMelhorFormando";
            this.tsmMelhorFormando.Size = new System.Drawing.Size(195, 20);
            this.tsmMelhorFormando.Text = "MOSTRAR MELHOR FORMANDO";
            this.tsmMelhorFormando.Click += new System.EventHandler(this.tsmMelhorFormando_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 665);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmCalcular;
        private System.Windows.Forms.ToolStripMenuItem tsmCriarGrid;
        private System.Windows.Forms.ToolStripMenuItem tsmCriarColunas;
        private System.Windows.Forms.ToolStripMenuItem tsmInserirDados;
        private System.Windows.Forms.ToolStripMenuItem tsmMelhorFormando;
    }
}

