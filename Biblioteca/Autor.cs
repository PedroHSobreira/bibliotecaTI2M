using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Autor
    {
        private int codigo;
        private string nome;
        private string nacionalidade;
    
        public Autor()
        {
            this.codigo = 0;
            this.nome = "";
            this.nacionalidade = "";
        }//fim do costrutor vazio

        public Autor(int codigo, string nome, string nacionalidade)
        {
            this.codigo = codigo;
            this.nome = nome;
            this.nacionalidade = nacionalidade;
        }//fim do construtor autor

        public int ModificarCodigo
        {
            get { return this.codigo; } 
            set { this.codigo = value; }
        }//fim do ModificarCodigo

        public string ModificarNome
        {
            get { return this.nome; }
            set { this.nome = value; }
        }//fim do ModificarNome

        public string ModificarNacionalidade
        {
            get { return this.nacionalidade; } 
            set { this.nacionalidade = value; }
        }//fim do ModificarNacionalidade

        public string imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nNome: " + ModificarNome +
                   "\nNacionalidade: " + ModificarNacionalidade;
        }//fim do imprimir

    }//fim da classe
}//fim do projeto
