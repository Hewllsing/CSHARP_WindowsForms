namespace AGP
{
    partial class FormDetalhesProcessos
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
            dgvLinhaProcesso = new DataGridView();
            msLinhaProcesso = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvLinhaProcesso).BeginInit();
            msLinhaProcesso.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLinhaProcesso
            // 
            dgvLinhaProcesso.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLinhaProcesso.Location = new Point(0, 27);
            dgvLinhaProcesso.Name = "dgvLinhaProcesso";
            dgvLinhaProcesso.Size = new Size(800, 424);
            dgvLinhaProcesso.TabIndex = 2;
            // 
            // msLinhaProcesso
            // 
            msLinhaProcesso.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msLinhaProcesso.Location = new Point(0, 0);
            msLinhaProcesso.Name = "msLinhaProcesso";
            msLinhaProcesso.Size = new Size(800, 24);
            msLinhaProcesso.TabIndex = 3;
            msLinhaProcesso.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormDetalhesProcesso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvLinhaProcesso);
            Controls.Add(msLinhaProcesso);
            Name = "FormDetalhesProcesso";
            Text = "FormDetalhesProcesso";
            ((System.ComponentModel.ISupportInitialize)dgvLinhaProcesso).EndInit();
            msLinhaProcesso.ResumeLayout(false);
            msLinhaProcesso.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLinhaProcesso;
        private MenuStrip msLinhaProcesso;
        private ToolStripMenuItem tsmSalvar;
    }
}