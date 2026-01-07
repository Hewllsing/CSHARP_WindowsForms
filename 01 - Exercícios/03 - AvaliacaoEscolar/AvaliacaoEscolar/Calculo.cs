using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AvaliacaoEscolar
{
    internal class Calculo
    {
        public float CalcularMedia(int[] notaDisciplina)
        {
            int somaNotas;
            somaNotas = 0;

            float mediaNotas;
            mediaNotas = 0;


            for (int i = 0; i < notaDisciplina.Length; i++)
            {
                somaNotas = somaNotas + notaDisciplina[i];
            }
            mediaNotas = somaNotas / 10;

            return mediaNotas;
        }


        public int ContarNegativas(int[] notaDisciplina)
        {
            int contadorNegativas = 0;
            for (int i = 0; i < notaDisciplina.Length; ++i)
            {
                if (notaDisciplina[i] < 10)
                {
                    contadorNegativas = contadorNegativas + 1;
                }
            }
            return contadorNegativas;
        }

    }
}
