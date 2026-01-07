namespace AGP
{
    partial class FormFuncionarios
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
            dgvFuncionarios = new DataGridView();
            msFuncionarios = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvFuncionarios).BeginInit();
            msFuncionarios.SuspendLayout();
            SuspendLayout();
            // 
            // dgvFuncionarios
            // 
            dgvFuncionarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFuncionarios.Location = new Point(0, 27);
            dgvFuncionarios.Name = "dgvFuncionarios";
            dgvFuncionarios.Size = new Size(800, 424);
            dgvFuncionarios.TabIndex = 2;
            // 
            // msFuncionarios
            // 
            msFuncionarios.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msFuncionarios.Location = new Point(0, 0);
            msFuncionarios.Name = "msFuncionarios";
            msFuncionarios.Size = new Size(800, 24);
            msFuncionarios.TabIndex = 3;
            msFuncionarios.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormFuncionarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvFuncionarios);
            Controls.Add(msFuncionarios);
            Name = "FormFuncionarios";
            Text = "FormFuncionarios";
            ((System.ComponentModel.ISupportInitialize)dgvFuncionarios).EndInit();
            msFuncionarios.ResumeLayout(false);
            msFuncionarios.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFuncionarios;
        private MenuStrip msFuncionarios;
        private ToolStripMenuItem tsmSalvar;
    }
}