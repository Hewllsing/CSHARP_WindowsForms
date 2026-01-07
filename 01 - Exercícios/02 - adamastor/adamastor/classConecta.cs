using System.Data;
using System.Data.SqlClient;

public class Conecta{
   

        public DataTable BuscarDados()
        {
            //criar uma conexão:
            SqlConnection C = new SqlConnection(SC);
            C.Open();
            //criar comando SQL para extrair os dados pretendidos:
            SqlCommand command = C.CreateCommand();
            command.CommandText = sSQL;

            //trazer os dados da tabela especificada para uma "tabela" em memória:
            SqlDataAdapter da = new SqlDataAdapter(command);
            var dt = new DataTable();
            da.Fill(dt);

            //desligar a conexão:
            C.Close();
            return dt;
        }

	public string sSQL;
	public string SC;

	}