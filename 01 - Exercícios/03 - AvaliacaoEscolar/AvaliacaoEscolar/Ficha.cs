using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliacaoEscolar
{
    internal class Ficha
    {
        Random Random = new Random();
        // Array que será preenchido pelo construtor
        public Formando[] listaFormandos;


        // Contrutor para preencher o array criado acima
        public Ficha()
        {
            listaFormandos = new Formando[]
            {
            new Formando { numero = 1, nome = "Ana Rita Cunha", freguesia = "Gualtar", ano = 1997, sexo = 'F', },
            new Formando { numero = 2, nome = "Bela Costa Silva", freguesia = "Maximinos", ano = 1999, sexo = 'F' },
            new Formando { numero = 3, nome = "Carlos Alberto Costa", freguesia = "Aveleda", ano = 2000, sexo = 'M' },
            new Formando { numero = 4, nome = "Carlos Daniel Ferreira", freguesia = "Gualtar", ano = 2000, sexo = 'M' },
            new Formando { numero = 5, nome = "Daniel Bastos Gomes", freguesia = "Maximinos", ano = 2001, sexo = 'M' },
            new Formando { numero = 6, nome = "Daniel Silva Ferraz", freguesia = "Ferreiros", ano = 1997, sexo = 'M' },
            new Formando { numero = 7, nome = "Elvira Gomes Pendes", freguesia = "Maximinos", ano = 2002, sexo = 'F' },
            new Formando { numero = 8, nome = "Fernanda Maria Silva", freguesia = "Aveleda", ano = 2001, sexo = 'F' },
            new Formando { numero = 9, nome = "Fernando Gomes Barros", freguesia = "Gualtar", ano = 1997, sexo = 'M' },
            new Formando { numero = 10, nome = "Guilherme Alexandre Barros", freguesia = "Aveleda", ano = 1997, sexo = 'M' },
            new Formando { numero = 11, nome = "Hilda Fonseca Silva", freguesia = "Maximinos", ano = 1997, sexo = 'F' },
            new Formando { numero = 12, nome = "José Manuel Carvalho", freguesia = "Sé", ano = 2001, sexo = 'M' },
            new Formando { numero = 13, nome = "José Alberto Gomes", freguesia = "Maximinos", ano = 2002, sexo = 'M' },
            new Formando { numero = 14, nome = "Maria Silvéria Bastos", freguesia = "Lovios", ano = 2001, sexo = 'F' },
            new Formando { numero = 15, nome = "Anabela Bastos Torres", freguesia = "Ferreiros", ano = 1997, sexo = 'F' },
            new Formando { numero = 16, nome = "Rui Vasco Santos", freguesia = "Maximinos", ano = 2001, sexo = 'M' },
            new Formando { numero = 17, nome = "Otávio Ferreira", freguesia = "Gualtar", ano = 2002, sexo = 'M' },
            new Formando { numero = 18, nome = "Silvério Silva Teixeira", freguesia = "Ferreiros", ano = 1997, sexo = 'M' },
            new Formando { numero = 19, nome = "Teodoro Armando Matos", freguesia = "Maximinos", ano = 2004, sexo = 'M' },
            new Formando { numero = 20, nome = "Zacarias Alexandre Sampaio", freguesia = "Sequeira", ano = 1995, sexo = 'M' },
            };

            for (int i = 0; i < listaFormandos.Length; i++)
            {
                // Cria array com 10 posições
                listaFormandos[i].disciplinasNotas = new int[10];

                // Preenche notas com numeros aleatórios (0–20)
                for (int j = 0; j < 10; j++)
                {
                    listaFormandos[i].disciplinasNotas[j] = Random.Next(0, 21);
                }
            }

        }


    }
}
