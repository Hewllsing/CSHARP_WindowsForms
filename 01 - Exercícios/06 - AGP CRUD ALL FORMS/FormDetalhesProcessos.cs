using AGP.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AGP
{
    public partial class FormDetalhesProcessos : Form
    {
        AppDbContext db = new AppDbContext(); // <- create an object responsible for DataBase
        BindingSource bs = new BindingSource(); // <- create an object responsible for linking database to BindingSource
        public FormDetalhesProcessos()
        {
            InitializeComponent();
            db.LinhaProcessos.Load();
            bs.DataSource = db.LinhaProcessos.Local.ToBindingList();
            dgvLinhaProcesso.DataSource = bs.DataSource;
            dgvLinhaProcesso.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLinhaProcesso.Columns["Id"].ReadOnly = true;
        }

        private void tsmSalvar_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            MessageBox.Show("Successfully Saved!");
        }
    }
}
