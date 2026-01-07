using static System.Net.Mime.MediaTypeNames;

namespace encomenda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Preenche ComboBox com sabores de pizza
            cmbPizza.Items.Add("Margueritta");
            cmbPizza.Items.Add("Napolitana");
            cmbPizza.Items.Add("4 Queijos");
            cmbPizza.Items.Add("Preso e Queijunto");

            // Inicia TextBox Quantidade com o valor 1
            txtQuantidade.Text = "1";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double total = 0;
            double desconto = 0.1;
            int quantidade = Convert.ToInt32(txtQuantidade.Text);

            // Atribui valor à variável total de acordo com o sabor que está selecionado
            if (cmbPizza.SelectedItem == "Margueritta")
            {
                total = total + 10;
            }
            else if (cmbPizza.SelectedItem == "Napolitana")
            {
                total = total + 11;
            }
            else if (cmbPizza.SelectedItem == "4 Queijos")
            {
                total = total + 12;
            }
            else if (cmbPizza.SelectedItem == "Preso e Queijunto")
            {
                total = total + 99;
            }

            // Verifica quais extras estão selecionados e soma ao valor total
            if (cbxAzeitona.Checked)
            {
                total = total + 1;
            }
            if (cbxCogumelo.Checked)
            {
                total = total + 1;
            }
            if (cbxQueijo.Checked)
            {
                total = total + 2;
            }

            // Verifica se há desconto; Se sim, total - 10%; Se não, não subtrai nada
            if (rdbSim.Checked)
            {
                desconto = desconto * total;
                total = total - desconto;
            }
            if (rdbNao.Checked)
            {
                total = total + 0;
            }

            // Multiplica valor total pela quantidade de pizzas (leva extras em consideração ao multiplicar)
            total = total * quantidade;
            txtTotal.Text = total.ToString() + "€";
        }
    }
}
