namespace AGP
{
    partial class FormProcessos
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
            dgvProcessos = new DataGridView();
            msProcessos = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvProcessos).BeginInit();
            msProcessos.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProcessos
            // 
            dgvProcessos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProcessos.Location = new Point(0, 27);
            dgvProcessos.Name = "dgvProcessos";
            dgvProcessos.Size = new Size(800, 424);
            dgvProcessos.TabIndex = 4;
            // 
            // msProcessos
            // 
            msProcessos.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msProcessos.Location = new Point(0, 0);
            msProcessos.Name = "msProcessos";
            msProcessos.Size = new Size(800, 24);
            msProcessos.TabIndex = 5;
            msProcessos.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormProcessos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvProcessos);
            Controls.Add(msProcessos);
            Name = "FormProcessos";
            Text = "FormProcessos";
            ((System.ComponentModel.ISupportInitialize)dgvProcessos).EndInit();
            msProcessos.ResumeLayout(false);
            msProcessos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProcessos;
        private MenuStrip msProcessos;
        private ToolStripMenuItem tsmSalvar;
    }
}