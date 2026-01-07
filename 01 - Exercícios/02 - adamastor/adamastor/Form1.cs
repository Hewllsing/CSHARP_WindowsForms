using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace adamastor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Conecta conexao = new Conecta();
            string sSQL = "SELECT * FROM produtos;";
            string stringConnection = "Data Source = 10.30.10.1,62444; Initial Catalog = dbVBNet07Lucas; User ID = efa0125; Password = efa0125@";
            conexao.sSQL = sSQL;
            conexao.SC = stringConnection;


        }

        private void btnImportar_Click(object sender, EventArgs e)
        {
            Conecta conexao = new Conecta();
            string sSQL = "SELECT * FROM produtos;";
            string stringConnection = "Data Source = 10.30.10.1,62444; Initial Catalog = dbVBNet07Lucas; User ID = efa0125; Password = efa0125@";
            conexao.sSQL = sSQL;
            conexao.SC = stringConnection;
            dgvRegistos.DataSource = conexao.BuscarDados();
        }
    }
}
