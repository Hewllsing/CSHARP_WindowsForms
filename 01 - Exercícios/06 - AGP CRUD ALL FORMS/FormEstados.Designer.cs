namespace AGP
{
    partial class FormEstados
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
            dgvEstado = new DataGridView();
            msEstado = new MenuStrip();
            tsmSalvar = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvEstado).BeginInit();
            msEstado.SuspendLayout();
            SuspendLayout();
            // 
            // dgvEstado
            // 
            dgvEstado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstado.Location = new Point(0, 27);
            dgvEstado.Name = "dgvEstado";
            dgvEstado.Size = new Size(800, 424);
            dgvEstado.TabIndex = 6;
            // 
            // msEstado
            // 
            msEstado.Items.AddRange(new ToolStripItem[] { tsmSalvar });
            msEstado.Location = new Point(0, 0);
            msEstado.Name = "msEstado";
            msEstado.Size = new Size(800, 24);
            msEstado.TabIndex = 7;
            msEstado.Text = "menuStrip1";
            // 
            // tsmSalvar
            // 
            tsmSalvar.Name = "tsmSalvar";
            tsmSalvar.Size = new Size(59, 20);
            tsmSalvar.Text = "SALVAR";
            tsmSalvar.Click += tsmSalvar_Click;
            // 
            // FormEstado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvEstado);
            Controls.Add(msEstado);
            Name = "FormEstado";
            Text = "FormEstado";
            ((System.ComponentModel.ISupportInitialize)dgvEstado).EndInit();
            msEstado.ResumeLayout(false);
            msEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEstado;
        private MenuStrip msEstado;
        private ToolStripMenuItem tsmSalvar;
    }
}