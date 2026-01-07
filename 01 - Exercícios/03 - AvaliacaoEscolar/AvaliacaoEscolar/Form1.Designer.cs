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
            this.tsmColunasFormandos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmInserirFormandos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmColunasNotas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmInserirNotas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmColunasCalculos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCalcular = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmContarReprovados = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmCriarGrid,
            this.tsmColunasFormandos,
            this.tsmInserirFormandos,
            this.tsmColunasNotas,
            this.tsmInserirNotas,
            this.tsmColunasCalculos,
            this.tsmCalcular,
            this.tsmContarReprovados});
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
            // tsmColunasFormandos
            // 
            this.tsmColunasFormandos.Name = "tsmColunasFormandos";
            this.tsmColunasFormandos.Size = new System.Drawing.Size(149, 20);
            this.tsmColunasFormandos.Text = "COLUNAS FORMANDOS";
            this.tsmColunasFormandos.Click += new System.EventHandler(this.tsmColunasFormandos_Click);
            // 
            // tsmInserirFormandos
            // 
            this.tsmInserirFormandos.Name = "tsmInserirFormandos";
            this.tsmInserirFormandos.Size = new System.Drawing.Size(136, 20);
            this.tsmInserirFormandos.Text = "INSERIR FORMANDOS";
            this.tsmInserirFormandos.Click += new System.EventHandler(this.tsmInserirFormandos_Click);
            // 
            // tsmColunasNotas
            // 
            this.tsmColunasNotas.Name = "tsmColunasNotas";
            this.tsmColunasNotas.Size = new System.Drawing.Size(113, 20);
            this.tsmColunasNotas.Text = "COLUNAS NOTAS";
            this.tsmColunasNotas.Click += new System.EventHandler(this.tsmColunasNotas_Click);
            // 
            // tsmInserirNotas
            // 
            this.tsmInserirNotas.Name = "tsmInserirNotas";
            this.tsmInserirNotas.Size = new System.Drawing.Size(100, 20);
            this.tsmInserirNotas.Text = "INSERIR NOTAS";
            this.tsmInserirNotas.Click += new System.EventHandler(this.tsmInserirNotas_Click);
            // 
            // tsmColunasCalculos
            // 
            this.tsmColunasCalculos.Name = "tsmColunasCalculos";
            this.tsmColunasCalculos.Size = new System.Drawing.Size(135, 20);
            this.tsmColunasCalculos.Text = "COLUNAS CALCULOS";
            this.tsmColunasCalculos.Click += new System.EventHandler(this.tsmColunasCalculos_Click);
            // 
            // tsmCalcular
            // 
            this.tsmCalcular.Name = "tsmCalcular";
            this.tsmCalcular.Size = new System.Drawing.Size(78, 20);
            this.tsmCalcular.Text = "CALCULAR";
            this.tsmCalcular.Click += new System.EventHandler(this.tsmCalcular_Click);
            // 
            // tsmContarReprovados
            // 
            this.tsmContarReprovados.Name = "tsmContarReprovados";
            this.tsmContarReprovados.Size = new System.Drawing.Size(142, 20);
            this.tsmContarReprovados.Text = "CONTAR REPROVADOS";
            this.tsmContarReprovados.Click += new System.EventHandler(this.tsmContarReprovados_Click);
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
        private System.Windows.Forms.ToolStripMenuItem tsmColunasFormandos;
        private System.Windows.Forms.ToolStripMenuItem tsmInserirFormandos;
        private System.Windows.Forms.ToolStripMenuItem tsmColunasNotas;
        private System.Windows.Forms.ToolStripMenuItem tsmInserirNotas;
        private System.Windows.Forms.ToolStripMenuItem tsmCalcular;
        private System.Windows.Forms.ToolStripMenuItem tsmColunasCalculos;
        private System.Windows.Forms.ToolStripMenuItem tsmCriarGrid;
        private System.Windows.Forms.ToolStripMenuItem tsmContarReprovados;
    }
}

