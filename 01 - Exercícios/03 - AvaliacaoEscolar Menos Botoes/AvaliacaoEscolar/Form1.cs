using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AvaliacaoEscolar
{
    public partial class Form1 : Form
    {
        // Declara objecto ficha para aceder aos arrays na classe Ficha
        Ficha ficha = new Ficha();

        // Declara novo objeto da classe Grid
        Grid registos = new Grid();

        // Declara DataGridView
        DataGridView dgvRegistos = new DataGridView();

        public Form1()
        {
            InitializeComponent();
        }

        private void tsmCriarGrid_Click(object sender, EventArgs e)
        {
            dgvRegistos = registos.CriarColunas(this);
        }

        private void tsmInserirDados_Click(object sender, EventArgs e)
        {
            registos.InserirDados(ref dgvRegistos, ficha);
        }

        private void tsmCalcular_Click(object sender, EventArgs e)
        {
            registos.CalcularMedia(ref dgvRegistos);
        }

        private void tsmMelhorFormando_Click(object sender, EventArgs e)
        {
            string melhorFormando = registos.EncontrarMelhorFormando(dgvRegistos);
            MessageBox.Show(melhorFormando);
        }
    }
}
