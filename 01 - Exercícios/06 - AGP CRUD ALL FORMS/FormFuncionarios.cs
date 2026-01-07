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
    public partial class FormFuncionarios : Form
    {
        AppDbContext db = new AppDbContext(); // <- create an object responsible for DataBase
        BindingSource bs = new BindingSource(); // <- create an object responsible for linking database to BindingSource
        public FormFuncionarios()
        {
            InitializeComponent();
            db.Funcionarios.Load();
            bs.DataSource = db.Funcionarios.Local.ToBindingList();
            dgvFuncionarios.DataSource = bs.DataSource;
            dgvFuncionarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFuncionarios.Columns["Id"].ReadOnly = true;
        }

        private void tsmSalvar_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            MessageBox.Show("Successfully Saved!");
        }
    }
}
