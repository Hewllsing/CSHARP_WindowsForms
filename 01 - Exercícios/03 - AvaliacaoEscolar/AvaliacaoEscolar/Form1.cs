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
        // Declara e instancia objecto ficha para aceder aos arrays na classe Ficha
        Ficha ficha = new Ficha();
        
        // Declara DataGridView
        DataGridView dgvRegistos;

        public Form1()
        {
            InitializeComponent();
        }

        private void tsmCriarGrid_Click(object sender, EventArgs e)
        {
            // Instancia DataGridView
            dgvRegistos = new DataGridView();

            // Configura propriedades
            dgvRegistos.Name = "dgvRegistos";

            dgvRegistos.Dock = DockStyle.Fill;
            dgvRegistos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Adiciona DataGridView ao Form1
            this.Controls.Add(dgvRegistos);
        }

        private void tsmColunasFormandos_Click(object sender, EventArgs e)
        {
            // Cria colunas para cada informação do aluno na DataGridView quando o botão é clicado
            dgvRegistos.Columns.Add("colNumero", "N.");
            dgvRegistos.Columns.Add("colNome", "NOME");
            dgvRegistos.Columns.Add("colFreguesia", "FREGUESIA");
            dgvRegistos.Columns.Add("colAno", "ANO");
            dgvRegistos.Columns.Add("colSexo", "SEXO");
        }

        private void tsmInserirFormandos_Click(object sender, EventArgs e)
        {
            // Declara array do tipo Formando e associa a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;

            // Limpa linhas existentes se houver
            dgvRegistos.Rows.Clear();

            // Adiciona items do array para cada campo do DataGridView
            try
            {
                foreach (Formando formando in formandos)
                {
                    dgvRegistos.Rows.Add(formando.numero, formando.nome, formando.freguesia, formando.ano, formando.sexo);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Pressione COLUNAS ALUNOS antes de preencher");
            }
        }

        private void tsmColunasNotas_Click(object sender, EventArgs e)
        {
            // Cria colunas para cada disciplina na DataGridView quando o botão é clicado
            dgvRegistos.Columns.Add("colPOR", "POR");
            dgvRegistos.Columns.Add("colING", "ING");
            dgvRegistos.Columns.Add("colFIL", "FIL");
            dgvRegistos.Columns.Add("colMAT", "MAT");
            dgvRegistos.Columns.Add("colFIS", "FÍS");
            dgvRegistos.Columns.Add("colQUI", "QUÍ");
            dgvRegistos.Columns.Add("colGEO", "GEO");
            dgvRegistos.Columns.Add("colHIS", "HIS");
            dgvRegistos.Columns.Add("colEF", "EF");
            dgvRegistos.Columns.Add("colMOR", "MOR");
        }

        private void tsmInserirNotas_Click(object sender, EventArgs e)
        {
            // Declara array do tipo Formando e associa a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;
            // Adiciona itens do array para cada campo do DataGridView
            try
            {
                for (int i = 0; i <= 19; i++)
                {
                    for (int j = 0; j <= 9; j++)
                    {
                        dgvRegistos.Rows[i].Cells[5 + j].Value = formandos[i].disciplinasNotas[j];
                    }
                }
            }
            catch
            {
                MessageBox.Show("Pressione COLUNAS DISCIPLINAS antes de preencher");
            }
        }

        private void tsmColunasCalculos_Click(object sender, EventArgs e)
        {
            // Cria coluna para Média e Negativas
            dgvRegistos.Columns.Add("colMedia", "MÉDIA");
            dgvRegistos.Columns.Add("colNegativa", "NEGATIVAS");
            dgvRegistos.Columns.Add("colEstado", "ESTADO");
        }

        private void tsmCalcular_Click(object sender, EventArgs e)
        {
            // Declara array do tipo Formando e a ssocia a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;
            // Instancia objeto da classe Calculo para usar metodos CalcularMedia() e ContarNegativas()
            Calculo calculo = new Calculo();

            // Loop para adicionar na célula 15 (Média) e 16 (Negativas) os respectivos valores apos serem calculados usando os métodos CalcularMedia() e ContarNegatias()
            try
            {
                for (int i = 0; i < formandos.Length; i++)
                {
                    dgvRegistos.Rows[i].Cells[15].Value = calculo.CalcularMedia(formandos[i].disciplinasNotas);
                    dgvRegistos.Rows[i].Cells[16].Value = calculo.ContarNegativas(formandos[i].disciplinasNotas);
                    if (Convert.ToInt32(dgvRegistos.Rows[i].Cells[16].Value) <= 3)
                    {
                        dgvRegistos.Rows[i].Cells[17].Value = "Reprovado";
                    }
                    else
                    {
                        dgvRegistos.Rows[i].Cells[17].Value = "Aprovado";
                    }
                }
            }
            catch
            {
                MessageBox.Show("Pressione COLUNAS CALCULOS antes de preencher");
            }            
        }

        private void tsmReprovados_Click(object sender, EventArgs e)
        {
            // Declara array do tipo Formando e a ssocia a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;
            int contadorRapazesReprovados = 0;
            int contadorRaparigasReprovadas = 0;
            string nomesReprovados = "";

            for (int i = 0; i < formandos.Length; i++)
            {


                if (dgvRegistos.Rows[i].Cells[17].Value.ToString() == "Reprovado")
                {

                    nomesReprovados = nomesReprovados + "\n" + dgvRegistos.Rows[i].Cells[1].Value.ToString() + $" (Média: {dgvRegistos.Rows[i].Cells[15].Value.ToString()}, Negativas: {dgvRegistos.Rows[i].Cells[16].Value.ToString()})";

                    if (dgvRegistos.Rows[i].Cells[4].Value.ToString() == "M")
                    {
                        contadorRapazesReprovados += 1;
                    }

                    else if (dgvRegistos.Rows[i].Cells[4].Value.ToString() == "F")
                    {
                        contadorRaparigasReprovadas += 1;
                    }
                }
            }

            MessageBox.Show("Há " + contadorRapazesReprovados + " rapaz(es) reprovado(s) e " + contadorRaparigasReprovadas + " rapariga(s) reprovada(s)");
            MessageBox.Show("Os reprovados são: \n" + nomesReprovados);

        }

        private void tsmContarReprovados_Click(object sender, EventArgs e)
        {
            // Declara array do tipo Formando e a ssocia a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;
            int contadorRapazesReprovados = 0;
            int contadorRaparigasReprovadas = 0;
            string nomesReprovados = "";

            for (int i = 0; i < formandos.Length; i++)
            {


                if (dgvRegistos.Rows[i].Cells[17].Value.ToString() == "Reprovado")
                {

                    nomesReprovados = nomesReprovados + "\n" + dgvRegistos.Rows[i].Cells[1].Value.ToString() + $" (Média: {dgvRegistos.Rows[i].Cells[15].Value.ToString()}, Negativas: {dgvRegistos.Rows[i].Cells[16].Value.ToString()})";

                    if (dgvRegistos.Rows[i].Cells[4].Value.ToString() == "M")
                    {
                        contadorRapazesReprovados += 1;
                    }

                    else if (dgvRegistos.Rows[i].Cells[4].Value.ToString() == "F")
                    {
                        contadorRaparigasReprovadas += 1;
                    }
                }
            }

            MessageBox.Show("Há " + contadorRapazesReprovados + " rapaz(es) reprovado(s) e " + contadorRaparigasReprovadas + " rapariga(s) reprovada(s)");
            MessageBox.Show("Os reprovados são: \n" + nomesReprovados);
        }
    }
}
