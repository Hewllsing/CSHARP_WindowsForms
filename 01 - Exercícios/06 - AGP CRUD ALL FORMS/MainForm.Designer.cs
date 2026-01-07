namespace AGP.Forms
{
    partial class MainForm :Form
    {
        private System.ComponentModel.IContainer components = null;
        

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tsmClientes = new ToolStripMenuItem();
            tsmFuncionarios = new ToolStripMenuItem();
            tsmProcessos = new ToolStripMenuItem();
            tsmDetalhesProcessos = new ToolStripMenuItem();
            tsmEstadoProcessos = new ToolStripMenuItem();
            tsmPrioridade = new ToolStripMenuItem();
            tsmCategorias = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmClientes, tsmFuncionarios, tsmProcessos, tsmDetalhesProcessos, tsmEstadoProcessos, tsmPrioridade, tsmCategorias });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(907, 24);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsmClientes
            // 
            tsmClientes.Name = "tsmClientes";
            tsmClientes.Size = new Size(70, 20);
            tsmClientes.Text = "CLIENTES";
            tsmClientes.Click += clientesToolStripMenuItem_Click;
            // 
            // tsmFuncionarios
            // 
            tsmFuncionarios.Name = "tsmFuncionarios";
            tsmFuncionarios.Size = new Size(104, 20);
            tsmFuncionarios.Text = "FUNCIONÁRIOS";
            tsmFuncionarios.Click += funcionáriosToolStripMenuItem_Click;
            // 
            // tsmProcessos
            // 
            tsmProcessos.Name = "tsmProcessos";
            tsmProcessos.Size = new Size(83, 20);
            tsmProcessos.Text = "PROCESSOS";
            tsmProcessos.Click += tsmProcessos_Click;
            // 
            // tsmDetalhesProcessos
            // 
            tsmDetalhesProcessos.Name = "tsmDetalhesProcessos";
            tsmDetalhesProcessos.Size = new Size(167, 20);
            tsmDetalhesProcessos.Text = "DETALHES DOS PROCESSOS";
            tsmDetalhesProcessos.Click += tsmDetalhesProcessos_Click;
            // 
            // tsmEstadoProcessos
            // 
            tsmEstadoProcessos.Name = "tsmEstadoProcessos";
            tsmEstadoProcessos.Size = new Size(155, 20);
            tsmEstadoProcessos.Text = "ESTADO DOS PROCESSOS";
            tsmEstadoProcessos.Click += tsmEstadoProcesso_Click;
            // 
            // tsmPrioridade
            // 
            tsmPrioridade.Name = "tsmPrioridade";
            tsmPrioridade.Size = new Size(91, 20);
            tsmPrioridade.Text = "PRIORIDADES";
            tsmPrioridade.Click += tsmPrioridade_Click;
            // 
            // tsmCategorias
            // 
            tsmCategorias.Name = "tsmCategorias";
            tsmCategorias.Size = new Size(88, 20);
            tsmCategorias.Text = "CATEGORIAS";
            tsmCategorias.Click += tsmCategorias_Click;
            // 
            // MainForm
            // 
            ClientSize = new Size(907, 597);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Clientes";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsmClientes;
        private ToolStripMenuItem tsmFuncionarios;
        private ToolStripMenuItem tsmProcessos;
        private ToolStripMenuItem tsmDetalhesProcessos;
        private ToolStripMenuItem tsmEstadoProcessos;
        private ToolStripMenuItem tsmPrioridade;
        private ToolStripMenuItem tsmCategorias;
    }
}
