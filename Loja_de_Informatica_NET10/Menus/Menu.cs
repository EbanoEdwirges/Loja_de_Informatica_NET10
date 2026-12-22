using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_de_Informatica_NET10
{

    //CLASSE MENU
    internal class Menu
    {
        internal static string nomeLoja = "\nLOJA DE INFORMÁTICA!\n\n\n";

        internal static string opcaoErro = ">> VALOR INFORMADO INVÁLIDO, FAVOR!! <<\n";

        //MÉTODO EXIBIR MENU PRINCIPAL
        public string MenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine(nomeLoja);
                Console.WriteLine("ESCOLHA:\n");
                Console.WriteLine("1-Funcionários;");
                Console.WriteLine("2-Fornecedores;");
                Console.WriteLine("3-Produtos;");
                Console.WriteLine("4-Clientes;");
                Console.WriteLine("5-Compra;");
                Console.WriteLine("6-Venda;\n");
                Console.WriteLine("0-Sair.");
                string entrada = Console.ReadLine()?.Trim() ?? "";
                Console.Clear();

                switch (entrada)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "0":
                        return entrada;

                    default:
                        Console.WriteLine(opcaoErro);
                        Console.WriteLine("Precione qualquer tecla para tentar novamento!");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }

        //MENU FUNCIONÁRIOS
        public string MenuFuncionario()
        {
            while (true)
            {
                Console.WriteLine(nomeLoja);
                Console.WriteLine("FUNCIONÁRIOS:\n");
                Console.WriteLine("1-Cadastrar;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;\n");
                Console.WriteLine("0-Retornar.");
                string entrada = Console.ReadLine()?.Trim() ?? "";
                Console.Clear();

                switch (entrada)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                    case "0":
                        return entrada;

                    default:
                        Console.WriteLine(opcaoErro);
                        Console.WriteLine("Precione qualquer tecla para tentar novamento!");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }

        }

        //MENU FORNECEDORES
        public string MenuFornecedor()
        {
            while (true)
            {
                Console.WriteLine(nomeLoja);
                Console.WriteLine("FORNECEDORES!\n");
                Console.WriteLine("1-Cadastrar;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;");
                Console.WriteLine("5-Produtos Fornecedor;\n");
                Console.WriteLine("0-Retornar.");
                string entrada = Console.ReadLine()?.Trim() ?? "";
                Console.Clear();

                switch (entrada)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "0":
                        return entrada;

                    default:
                        Console.WriteLine(opcaoErro);
                        Console.WriteLine("Precione qualquer tecla para tentar novamento!");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }

        //MENU PRODUTOS
        public string MenuProduto()
        {
            Console.WriteLine(nomeLoja);
            Console.WriteLine("PRODUTOS!\n");
            Console.WriteLine("CADASTRO PRODUTO!\n");
            Console.WriteLine("1-Cadastrar Produto;");
            Console.WriteLine("2-Consultar;");
            Console.WriteLine("3-Editar;");
            Console.WriteLine("4-Remover;");
            Console.WriteLine("0-Retornar.");
            string entrada = Console.ReadLine() ?? "";

            while (entrada != "1" && entrada != "2" && entrada != "3" && entrada != "4" && entrada != "5" && entrada != "0")
            {
                Console.Clear();
                Console.WriteLine(nomeLoja);
                Console.WriteLine("PRODUTOS:\n");
                Console.WriteLine("CADASTRO PRODUTO!\n");
                Console.WriteLine(opcaoErro);
                Console.WriteLine("Informe:\n");
                Console.WriteLine("1-Cadastrar Produto;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;");
                Console.WriteLine("0-Retornar.");
                entrada = Console.ReadLine() ?? "";
            }
            Console.Clear();

            return entrada;
        }

        //MENU VENDAS
        public string MenuVenda()
        {
            Console.WriteLine(nomeLoja);
            Console.WriteLine("VENDAS:\n");
            Console.WriteLine("1-Nova Venda;");
            Console.WriteLine("2-Consultar;");
            Console.WriteLine("3-Editar;");
            Console.WriteLine("4-Remover;\n");
            Console.WriteLine("0-Retornar.");
            string entrada = Console.ReadLine() ?? "";

            while (entrada != "1" && entrada != "2" && entrada != "3" && entrada != "4" && entrada != "0")
            {
                Console.Clear();
                Console.WriteLine(nomeLoja);
                Console.WriteLine("VENDAS:\n");
                Console.WriteLine(opcaoErro);
                Console.WriteLine("Informe:\n");
                Console.WriteLine("1-Nova Venda;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;\n");
                Console.WriteLine("0-Retornar.");
                entrada = Console.ReadLine() ?? "";
            }
            Console.Clear();

            return entrada;
        }

        //MENU COMPRAS
        public string MenuCompra()
        {
            Console.WriteLine(nomeLoja);
            Console.WriteLine("COMPRAS:\n");
            Console.WriteLine("1-Nova Compra;");
            Console.WriteLine("2-Consultar;");
            Console.WriteLine("3-Editar;");
            Console.WriteLine("4-Remover;\n");
            Console.WriteLine("0-Retornar.");
            string entrada = Console.ReadLine() ?? "";

            while (entrada != "1" && entrada != "2" && entrada != "3" && entrada != "4" && entrada != "0")
            {

                Console.Clear();
                Console.WriteLine(nomeLoja);
                Console.WriteLine("COMPRAS:\n");
                Console.WriteLine(opcaoErro);
                Console.WriteLine("Informe:\n");
                Console.WriteLine("1-Nova Compra;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;\n");
                Console.WriteLine("0-Retornar.");
                entrada = Console.ReadLine() ?? "";
            }
            Console.Clear();

            return entrada;
        }

        //MENU CLIENTES
        public string MenuCliente()
        {
            Console.WriteLine(nomeLoja);
            Console.WriteLine("CLIENTES:\n");
            Console.WriteLine("1-Cadastrar Cliente;");
            Console.WriteLine("2-Consultar;");
            Console.WriteLine("3-Editar;");
            Console.WriteLine("4-Remover;\n");
            Console.WriteLine("0-Retornar.");
            string entrada = Console.ReadLine() ?? "";

            while (entrada != "1" && entrada != "2" && entrada != "3" && entrada != "4" && entrada != "0")
            {

                Console.Clear();
                Console.WriteLine(nomeLoja);
                Console.WriteLine("CLIENTES:\n");
                Console.WriteLine(opcaoErro);
                Console.WriteLine("Informe:\n");
                Console.WriteLine("1-Cadastrar Cliente;");
                Console.WriteLine("2-Consultar;");
                Console.WriteLine("3-Editar;");
                Console.WriteLine("4-Remover;\n");
                Console.WriteLine("0-Retornar.");
                entrada = Console.ReadLine() ?? "";
            }
            Console.Clear();

            return entrada;
        }

    }
}