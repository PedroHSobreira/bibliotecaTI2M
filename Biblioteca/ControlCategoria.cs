using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlCategoria
    {
        private Categoria categoria;

        public ControlCategoria()
        {
            categoria = new Categoria();
        }//fim do control

        public ControlCategoria(int codigo, string descricao)
        {
            categoria = new Categoria(codigo, descricao);
        }//fim do construtor

        public void imprimir()
        {
            Console.WriteLine(categoria.imprimir());
        }//fim do imprimir

        public void Atualizar (string categoria)
        {
            this.categoria.ModificarDescricao = categoria;
        }//fim do atualizar
    }//fim da classe
}// fim do projeto
