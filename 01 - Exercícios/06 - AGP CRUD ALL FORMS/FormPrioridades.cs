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
    public partial class FormPrioridades : Form
    {
        AppDbContext db = new AppDbContext(); // <- create an object responsible for DataBase
        BindingSource bs = new BindingSource(); // <- create an object responsible for linking database to BindingSource
        public FormPrioridades()
        {
            InitializeComponent();
            db.Prioridades.Load();
            bs.DataSource = db.Prioridades.Local.ToBindingList();
            dgvPrioridade.DataSource = bs.DataSource;
            dgvPrioridade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrioridade.Columns["Id"].ReadOnly = true;
        }

        private void tsmSalvar_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            MessageBox.Show("Successfully Saved!");
        }
    }
}
