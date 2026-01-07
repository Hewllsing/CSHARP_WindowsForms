namespace AGP
{
    partial class FormPrioridades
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
            dgvPrioridade = new DataGridView();
            msPrioridade = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvPrioridade).BeginInit();
            msPrioridade.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPrioridade
            // 
            dgvPrioridade.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrioridade.Location = new Point(0, 27);
            dgvPrioridade.Name = "dgvPrioridade";
            dgvPrioridade.Size = new Size(800, 424);
            dgvPrioridade.TabIndex = 8;
            // 
            // msPrioridade
            // 
            msPrioridade.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msPrioridade.Location = new Point(0, 0);
            msPrioridade.Name = "msPrioridade";
            msPrioridade.Size = new Size(800, 24);
            msPrioridade.TabIndex = 9;
            msPrioridade.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormPrioridade
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPrioridade);
            Controls.Add(msPrioridade);
            Name = "FormPrioridade";
            Text = "FormPrioridade";
            ((System.ComponentModel.ISupportInitialize)dgvPrioridade).EndInit();
            msPrioridade.ResumeLayout(false);
            msPrioridade.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPrioridade;
        private MenuStrip msPrioridade;
        private ToolStripMenuItem tsmSalvar;
    }
}