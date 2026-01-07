using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AvaliacaoEscolar
{
    internal class Grid
    {
        public DataGridView CriarColunas(Form1 form)
        {
            // Instancia DataGridView
            DataGridView dgv = new DataGridView();

            // Configura propriedades
            dgv.Name = "dgvRegistos";
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cria colunas para cada informação do aluno na DataGridView quando o botão é clicado
            dgv.Columns.Add("colNumero", "N.");
            dgv.Columns.Add("colNome", "NOME");
            dgv.Columns.Add("colFreguesia", "FREGUESIA");
            dgv.Columns.Add("colAno", "ANO");
            dgv.Columns.Add("colSexo", "SEXO");
            dgv.Columns.Add("colPOR", "POR");
            dgv.Columns.Add("colING", "ING");
            dgv.Columns.Add("colFIL", "FIL");
            dgv.Columns.Add("colMAT", "MAT");
            dgv.Columns.Add("colFIS", "FÍS");
            dgv.Columns.Add("colQUI", "QUÍ");
            dgv.Columns.Add("colGEO", "GEO");
            dgv.Columns.Add("colHIS", "HIS");
            dgv.Columns.Add("colEF", "EF");
            dgv.Columns.Add("colMOR", "MOR");
            dgv.Columns.Add("colMedia", "MÉDIA");
            dgv.Columns.Add("colNegativa", "NEGATIVAS");
            dgv.Columns.Add("colEstado", "ESTADO");

            // Adiciona DataGridView ao Form1
            form.Controls.Add(dgv);

            // Traz DataGridView para a frente, sobrepondo outros controlos
            dgv.BringToFront();

            return dgv;
        }

        public void InserirDados(ref DataGridView dgv, Ficha ficha)
        {
            // Declara array do tipo Formando e associa a ele o array trazido do construtor (listaFormandos)
            Formando[] formandos = ficha.listaFormandos;


            try
            {
                // Adiciona items do array para cada campo do DataGridView
                foreach (Formando formando in formandos)
                {
                    dgv.Rows.Add(formando.numero, formando.nome, formando.freguesia, formando.ano, formando.sexo);
                }

                // Adiciona itens do array para cada campo do DataGridView
                for (int i = 0; i <= 19; i++)
                {
                    for (int j = 0; j <= 9; j++)
                    {
                        dgv.Rows[i].Cells[5 + j].Value = formandos[i].disciplinasNotas[j];
                    }
                }
            }
            catch
            {
                MessageBox.Show("Crie a GRID antes de inserir os dados!");
            }

            
        }

        public void CalcularMedia(ref DataGridView dgv)
        {
            try
            {
                for (int i = 0; i < 20; i++)
                {
                    double soma = 0;
                    int negativas = 0;
                    double media = 0;

                    for (int j = 5; j <= 14; j++)
                    {
                        if (Convert.ToInt32(dgv.Rows[i].Cells[j].Value.ToString()) < 9)
                            {
                                negativas += 1;
                            }

                        soma += Convert.ToInt32(dgv.Rows[i].Cells[j].Value.ToString());
                        media = soma / 10;
                    }

                    dgv.Rows[i].Cells[15].Value = media;
                    dgv.Rows[i].Cells[16].Value = negativas;
                    dgv.Rows[i].Cells[17].Value = negativas > 3 ? "Reprovado" : "Aprovado";
                }
            }
            catch
            {
                MessageBox.Show("Não há dados para serem calculados");
            }
        }

        public string EncontrarMelhorFormando(DataGridView dgv)
        {
            int posicao = -1;
            double maiorMedia = 0;
            // Percorre todas as rows da DataGridView
            for (int i = 0; i < 20; i++)
            {
                // Verifica se a nota achada é maior que a nota já armazenada. Se sim, substitui e guarda a posição onde foi achada
                if (Convert.ToDouble(dgv.Rows[i].Cells[15].Value.ToString()) > maiorMedia)
                {
                    maiorMedia = Convert.ToDouble(dgv.Rows[i].Cells[15].Value.ToString());
                    posicao = i;
                }
            }
            // Retorna o nome na posição onde foi achado
            return dgv.Rows[posicao].Cells[1].Value.ToString();
        }


    }
}
