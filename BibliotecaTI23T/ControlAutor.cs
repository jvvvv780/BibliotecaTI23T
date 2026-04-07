using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaTI23T
{
     class ControlAutor
    {
        DAOautor autor;
        public int opcao;
        public ControlAutor()
        {
            this.autor = new DAOautor();//Abrindo a conexão com o BD
        }//Fim do Construtor

        //Mostrar Menu

        public void MostrarMenu()
        {
            Console.WriteLine("------ MENU ------\n\n"   +
                             "\n0. Sair"                 +
                             "\n1. Cadastrar"            +
                             "\n2. Consultar tudo"       +
                             "\n3. Consultar por código" +
                             "\n4. Atualizar"            +
                             "\n5. Excluir"              +
                             "\nEscolher uma das opções acima");
            this.opcao = Convert.ToInt32(Console.ReadLine());
        }//Fim do Método

        public void ExecutarOperacao()
        {
            do
            {
                this.MostrarMenu();//Mostrar opções disponíveis
                switch (this.opcao)
                {
                    case 0:
                        Console.WriteLine("Obrigado");
                        break;

                    case 1:
                        Console.WriteLine("Cadastrar Autor");
                        //Formulário de cadastro
                        Console.WriteLine("Informe um nome do autor: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("Informe o gênero do autor: ");
                        string genero = Console.ReadLine();

                        Console.WriteLine("Informe o endereço do autor: ");
                        string endereco = Console.ReadLine();

                        //Inserir esses dados no banco
                        this.autor.Inserir(nome, genero, endereco);
                        break;

                    case 2:
                        Console.WriteLine("Consultar Tudo - Autor");

                        //Chamar o método
                        Console.WriteLine(this.autor.ConsultarTudo());
                        break;

                    case 3:
                        Console.WriteLine("Consultar por Código - Autor");
                        
                        //Pedir código
                        Console.WriteLine("Informe um código: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        //Chamar o método
                        Console.WriteLine(this.autor.ConsultarPorCodigo(codigo));
                        break;

                    case 4:
                        Console.WriteLine("Atualizar Autor");

                        Console.WriteLine("Informe o código do autor que deseja atualizar");
                        codigo = Convert.ToInt32(Console.ReadLine());

                        //Criar um menu para atualização
                        Console.WriteLine("Escolha qual campo deseja atualizar:\n\n" +
                                         "\n1. Nome" +
                                         "\n2. Gênero" +
                                         "\n3. Endereço");
                        int opcaoCampo = Convert.ToInt32(Console.ReadLine());
                        string campo = "";
                        //Escolha
                        switch (opcaoCampo)
                        {
                            case 1:
                                campo = "nome";
                                break;

                            case 2:
                                campo = "genero";
                                break;

                            case 3:
                                campo = "endereco";
                                break;

                            default:
                                Console.WriteLine("Não é possível atualizar! Escolha um campo válido");
                                break;
                        }//Fim do escolha

                        //Pedir o novo dado
                        Console.WriteLine($"Informe o novo {campo}");
                        string NovoDado = Console.ReadLine();
                        Console.WriteLine(this.autor.Atualizar(codigo, campo, NovoDado));
                        break;

                    case 5:
                        Console.WriteLine("Excluir Autor");
                        //Solicitar cógigo para exclusão
                        codigo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine(this.autor.Deletar(codigo));
                        break;

                    default:
                        Console.WriteLine("Código informado é inválido!");
                        break;

                }//Fim do Escolha
            }while (this.opcao != 0);  
        }//Fim do Método

    }//Fim do ControlAutor
}//Fim da Classe
