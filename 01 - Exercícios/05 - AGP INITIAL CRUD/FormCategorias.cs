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
        AppDbContext db = new AppDbContext();
        BindingSource bs = new BindingSource();
        public FormCategorias()
        {
            InitializeComponent();
            db.Categorias.Load();
            bs.DataSource = db.Categorias.Local.ToBindingList();
            dgvCategorias.DataSource = bs.DataSource;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.Columns["Id"].ReadOnly = true;

        }

        private void FormCategorias_Load(object sender, EventArgs e)
        {

        }

        private void stmSave_Click(object sender, EventArgs e)
        {
            bs.EndEdit();
            db.SaveChanges();
            MessageBox.Show("Successfuly saved!");
        }
    }
}
