using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlLivro
    {
        //Variaveis que se conectam
        private Livro Livro;

        public ControlLivro()
        {
            this.Livro = new Livro();//Conecta as classes
        }//fim do construtor

        public ControlLivro(int codigo,long ISBN,string titulo,DateTime ano,string editora,int codigoCategoria)
        {
            this.Livro = new Livro(codigo,ISBN, titulo, ano, editora, codigoCategoria);
        }//fim do construtor

        public void Imprimir()
        {
            Console.WriteLine(Livro.imprimir());
        }//fim do metodo

        //metodo atualizar
        public void Atualizar(int opcao, string dado)
        {
            switch (opcao)
            {
                case 1:
                    this.Livro.ModificarTitulo = dado;
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 2:
                    this.Livro.ModificarAnoLancamento = Convert.ToDateTime(dado);
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 3:
                    this.Livro.ModificarEditora = dado;
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 4:
                    this.Livro.ModificarCodigoCategoria = Convert.ToInt32(dado);
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                default:
                    Console.WriteLine("Não é possivel atualizar esse dado! Código Errado!");
                    break;
            }//fim do switch
        }//fim do metodo
    }//fim da classe
}//fim do projeto Biblioteca
