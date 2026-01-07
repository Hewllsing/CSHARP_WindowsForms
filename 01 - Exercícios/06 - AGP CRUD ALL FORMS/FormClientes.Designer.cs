namespace AGP
{
    partial class FormClientes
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
            dgvClientes = new DataGridView();
            msClientes = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            msClientes.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(0, 27);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(800, 424);
            dgvClientes.TabIndex = 0;
            // 
            // msClientes
            // 
            msClientes.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msClientes.Location = new Point(0, 0);
            msClientes.Name = "msClientes";
            msClientes.Size = new Size(800, 24);
            msClientes.TabIndex = 1;
            msClientes.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvClientes);
            Controls.Add(msClientes);
            MainMenuStrip = msClientes;
            Name = "FormClientes";
            Text = "FormClientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            msClientes.ResumeLayout(false);
            msClientes.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private MenuStrip msClientes;
        private ToolStripMenuItem tsmSalvar;
    }
}