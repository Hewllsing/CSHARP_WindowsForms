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
    public partial class FormCategorias : Form
    {
        AppDbContext db = new AppDbContext(); // <- create an object responsible for DataBase
        BindingSource bs = new BindingSource(); // <- create an object responsible for linking database to BindingSource
        public FormCategorias()
        {
            InitializeComponent();
            db.Categorias.Load();
            bs.DataSource = db.Categorias.Local.ToBindingList();
            dgvCategorias.DataSource = bs.DataSource;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.Columns["Id"].ReadOnly = true;
        }

        private void tsmSalvar_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            MessageBox.Show("Successfully Saved!");
        }
    }
}
