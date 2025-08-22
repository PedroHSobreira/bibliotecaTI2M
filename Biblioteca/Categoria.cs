using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Categoria
    {
        private int codigo;
        private string descricao;

        public Categoria()
        {
            this.codigo = 0;
            this.descricao = "";
        }//fim do construtor vazio

        public Categoria(int codigo, string descricao)
        {
            this.codigo = codigo;
            this.descricao = descricao;
        }//fim do construtor categoria

        //Metodo get e set

        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }//fim do ModificarCodigo

        public string ModificarDescricao
        {
            get { return this.descricao; }
            set { this.descricao = value;}
        }//fim do ModificarDescricao

        public string imprimir()
        {
            return "\nCodigo: " + ModificarCodigo +
                   "\nDescrição: " + ModificarDescricao;
        }//fim do imprimir

    }//fim da classe
}//fim do projeto
