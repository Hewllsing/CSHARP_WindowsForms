using System;
using System.Linq;
using System.Windows.Forms;
using AGP.Data;
using AGP.Models;
using Microsoft.EntityFrameworkCore;

namespace AGP.Forms
{
    public partial class MainForm : Form
    {


        public MainForm()
        {
            InitializeComponent();

        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormClientes = new FormClientes();
            FormClientes.Show();

        }

        private void funcionáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormFuncionarios = new FormFuncionarios();
            FormFuncionarios.Show();
        }

        private void tsmCategorias_Click(object sender, EventArgs e)
        {
            Form FormCategorias = new FormCategorias();
            FormCategorias.Show();
        }

        private void tsmProcessos_Click(object sender, EventArgs e)
        {
            Form FormProcessos = new FormProcessos();
            FormProcessos.Show();
        }

        private void tsmDetalhesProcessos_Click(object sender, EventArgs e)
        {
            Form FormDetalhesProcesso = new FormDetalhesProcessos();
            FormDetalhesProcesso.Show();
        }

        private void tsmEstadoProcesso_Click(object sender, EventArgs e)
        {
            Form FormEstado = new FormEstados();
            FormEstado.Show();

        }

        private void tsmPrioridade_Click(object sender, EventArgs e)
        {
            Form FormPrioridade = new FormPrioridades();
            FormPrioridade.Show();
        }
    }
}
