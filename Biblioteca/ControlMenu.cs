using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlMenu
    {
        //declarar Variável que representará as classes control
        private ControlLivro controleLivro;
        private ControlAutor controleAutor;
        private ControlCategoria controleCategoria;
        private int opcaoPrincipal;
        private int opcaoGeral;
        
        public ControlMenu()
        {
            controleLivro = new ControlLivro();
            controleAutor = new ControlAutor();
            controleCategoria = new ControlCategoria();
        }//fim do construtor

        //Metodos GETs E SETs
        public int ModificarOpcaoPrincipal
        {
            get { return opcaoPrincipal;  }
            set { opcaoPrincipal= value; }  
        }//fim do metodo

        public int ModificarOpcaoGeral
        {
            get { return opcaoGeral; } 
            set { opcaoGeral= value;}
        }//fim do método

        //Mostrar Menu
        public void MostrarMenu()
        {
            Console.Clear();//Limpar o console
            Console.WriteLine("\n\n Menu Principal \n\n"       +
                             "Escolha uma das opções abaixo: " +
                             "\n0. Sair"                       +
                             "\n1. Livro"                      +
                             "\n2. Autor"                      +
                             "\n3. Categoria");
            ModificarOpcaoPrincipal = Convert.ToInt32(Console.ReadLine());
        }//fim do método
        public void ExecutarMenuPrincipal()
        {
            //Mostrar menu - chamar o metodo do menu
            do
            {
                MostrarMenu();
                switch (ModificarOpcaoPrincipal)
                { 
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;//Fim de cada caso
                    case 1:
                        Console.WriteLine("Livro");
                        ExecutarLivro();
                        break;
                    case 2:
                        Console.WriteLine("Autor");
                        ExecutarAutor();
                        break;
                    case 3:
                        Console.WriteLine("Categoria");
                        ExecutarCategoria();
                        break;
                    default:
                        Console.WriteLine("Opção Invalida");
                        break;
                }//fim do escolha
            } while (ModificarOpcaoPrincipal != 0);//fim do while
        }//fim do executar

        public void MenuGeral()
        {
            Console.WriteLine("\n\n Escolha uma das ações do CRUD" +
                             "\n0. Voltar ao menu geral"           +
                             "\n1. Cadastrar"                      +
                             "\n2. Consultar"                      +
                             "\n3. Atualizar"                      +
                             "\n4. Excluir");
            ModificarOpcaoGeral = Convert.ToInt32(Console.ReadLine());//Coleto a opcao do usuario
        }//fim do metodo
        public void ExecutarLivro()
        {
            do 
            {
                
                Console.WriteLine("\n\nMENU LIVRO\n\n");
                MenuGeral();//Escolher a opção correta
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar\n");
                        //pegar os dados do livro
                        Console.WriteLine("\nInforme o código do livro: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("\nInforme o ISBN do livro: ");
                        long ISBN = Convert.ToInt64(Console.ReadLine());

                        Console.WriteLine("\nInforme o Título do livro: ");
                        string titulo = Console.ReadLine();

                        Console.WriteLine("\nInforme o Ano de Lancamento do livro: ");
                        DateTime ano = Convert.ToDateTime(Console.ReadLine());

                        Console.WriteLine("\nInforme a Editora do Livro:");
                        string editora = Console.ReadLine();

                        Console.WriteLine("\nInforme a Categoria do livro: ");
                        int codigoCategoria = Convert.ToInt32(Console.ReadLine());
                        //Chamar o livro
                        this.controleLivro = new ControlLivro(codigo, ISBN, titulo, ano, editora, codigoCategoria);
                        //Finaliza
                        Console.WriteLine("Cadastrado com sucesso!!!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        //Chamar os dados do livro
                        this.controleLivro.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar");
                        Console.WriteLine("Informe qual dos campos abaixo você deseja atualizar: " +
                                          "\n1. Título" +
                                          "\n2. Ano" +
                                          "\n3. Editora" +
                                          "\n4. Categoria");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //Coletando o dado para atualizar
                        Console.WriteLine("Informe o novo dado: ");
                        string dado = Console.ReadLine();
                        //Atualizando...
                        this.controleLivro.Atualizar(opcao, dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir");
                        this.controleLivro = new ControlLivro();//Zerando todos os dados - Excluir
                        Console.WriteLine("Dado excluido com sucesso!!!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não é válida. Tente novamente!");
                        break;

                }//fim do swtich
            }while (ModificarOpcaoGeral != 0) ;//Fim da repetição
        }//fim do metodo ExecutarLivro

        public void ExecutarAutor()
        {
            do
            {
                Console.WriteLine("\n\nMenu Autor\n\n");
                MenuGeral();//Mostrar o menu
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar Autor");
                        //Coletando os dados
                        Console.WriteLine("Informe o código: ");
                        int codigo = Convert.ToInt32(Console.ReadLine()); 
                        Console.WriteLine("Informe o nome do autor: ");
                        string nome = Console.ReadLine();
                        Console.WriteLine("Informe sua nacionalidade: ");
                        string nacionalidade = Console.ReadLine();
                        //Criar o construtor
                        this.controleAutor = new ControlAutor(codigo, nome, nacionalidade);
                        Console.WriteLine("Cadastrado com Sucesso!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar Autor");
                        this.controleAutor.imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar Autor");
                        Console.WriteLine("\nInforme o que deseja atualizar: " +
                                          "\n1. Nome" +
                                          "\n2. Nacionalidade");
                        
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //Pegar o novo dado
                        Console.WriteLine("Informe o novo dado: ");
                        string dado = Console.ReadLine();
                        //Executar a operação
                        this.controleAutor.Atualizar(opcao, dado);
                        break;

                    case 4:
                        Console.WriteLine("\nExcluir!");
                        this.controleAutor = new ControlAutor();
                        Console.WriteLine("\nExcluido!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não existe!");
                        break;
                }//fim do escolha
            } while (ModificarOpcaoGeral != 0); //fim da repetição
        }//  fim do metodo

        //Categoria
        public void ExecutarCategoria()
        {
            do
            {
                Console.WriteLine("\n\nMenu Categoria");
                MenuGeral();
                switch (ModificarOpcaoGeral) 
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("Cadastrar Categoria");
                        //Solicitar os dados    
                        Console.WriteLine("Informar o código: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe a descrição");
                        string descricao = Console.ReadLine();  
                        //Criar a estrutura
                        this.controleCategoria = new ControlCategoria(codigo, descricao);
                        Console.WriteLine("Cadastrado com sucesso!");
                        break;
                    case 2:
                        Console.WriteLine("Consultar Categoria");
                        this.controleCategoria.imprimir();
                        break;
                    case 3:
                        Console.WriteLine("Atualizar Categoria");
                        Console.WriteLine("Informe o novo titulo de categoria");
                        string categoria = Console.ReadLine();
                        this.controleCategoria.Atualizar(categoria);
                        Console.WriteLine("Atualizado com sucesso");
                        break;
                    case 4:
                        this.controleCategoria = new ControlCategoria();
                        Console.WriteLine("Excluído com sucesso!");
                        break;
                    default:
                        Console.WriteLine("Código informado não é válido! ");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0);
        }//fim do metodo
    }//fim da classe
}//fim do projeto
