using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Livro
    {
        //Variavel Global
        //Encapsulamento
        private int codigo;
        private long ISBN;
        private string titulo;
        private DateTime anoLancamento;
        private string editora;
        private int codigoCategoria;

        //Primeiro Grande Método - Método Construtor
        //Instancia as variáveis na mmemória do equipamento

        public Livro() 
        {
            ModificarCodigo = 0;
            ModificarISBN = 0;
            ModificarTitulo = "";
            ModificarAnoLancamento = new DateTime();
            ModificarEditora = "";
            ModificarCodigoCategoria = 0;
        }//Fim do construtor

        public Livro(int codigo,long ISBN,string titulo,DateTime anoLancamento,string editora,int codigoCategoria)
        {
            ModificarCodigo = codigo;
            ModificarISBN = ISBN;
            ModificarTitulo = titulo;
            ModificarAnoLancamento = anoLancamento;
            ModificarEditora = editora;
            ModificarCodigoCategoria = codigoCategoria;
        }//Fim do construtor

        //Métodos GET's e SET's
        //Métodos de acesso e modifificação
        public int ModificarCodigo
        {
            get
            {
                return this.codigo;
            }//Fim do get
            set
            {
                this.codigo = value;
            }//Fim do set
        }//Fim do modificarCodigo
        public long ModificarISBN
        {
                get { return this.ISBN; }
                set { this.ISBN = value; } 
        }//Fim do modificarISBN

        public string ModificarTitulo
        {
            get { return this.titulo; }
            set { this.titulo = value; }
        }//Fim do modificarTitulo

        public DateTime ModificarAnoLancamento
        {
            get { return this.anoLancamento; }
            set { this.anoLancamento = value; }
        }
        public string ModificarEditora
        {
            get { return this.editora; }
            set { this.editora = value; }
        }
        public int ModificarCodigoCategoria
        {
            get { return this.codigoCategoria; }
            set { this.codigoCategoria = value; }
        }

        public string imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nISBN: "   + ModificarISBN +
                   "\nTitulo: " + ModificarTitulo +
                   "\nData: "   + ModificarAnoLancamento +
                   "\nEditora: "+ ModificarEditora +
                   "\nCategoria: "+ ModificarCodigoCategoria;
        }//Fim do imprimir
    }//Fim da classe
}//Fim do projeto
