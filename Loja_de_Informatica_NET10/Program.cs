using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Xml;
using Loja_de_Informatica_NET10;

namespace Loja_de_Informatica_NET10
{
    //CLASSE DO PROGRAMA
    internal class Program
    {

        //MÉTODO DO PROGRAMA
        static void Main(string[] args)
        {
            Menu menu = new Menu();

            SistemaLoja sistemaLoja = new SistemaLoja();

            while (true) //Mantém no Menu Principal
            {

                string opcao = menu.MenuPrincipal();

                //1-Funcionário!
                if (opcao == "1")
                {
                    while (true) //Mantém no Menu Funcionário após return dos métodos a baixo
                    {

                        opcao = menu.MenuFuncionario();

                        //1-Cadastrar
                        if (opcao == "1")
                        {
                            sistemaLoja.CadastrarFuncionario();
                        }

                        //2-Consultar por Nome
                        else if (opcao == "2")
                        {
                            sistemaLoja.ConsultarFuncionariosNome();
                        }

                        //3-Editar
                        else if (opcao == "3")
                        {
                            sistemaLoja.EditarFuncionarioCPF();
                        }

                        //4-Remover
                        else if (opcao == "4")
                        {
                            sistemaLoja.RemoverFuncionarioCPF();
                        }

                        //0-Retornar
                        else if (opcao == "0")
                        {
                            break;
                        }
                    }
                }

                //2-Fornecedor!
                else if (opcao == "2")
                {
                    while (true)
                    {
                        opcao = menu.MenuFornecedor();

                        //1-Cadastrar Fornecedor
                        if (opcao == "1")
                        {
                            sistemaLoja.CadastrarFornecedor();
                        }

                        //2-Consultar por Nome
                        else if (opcao == "2")
                        {
                            sistemaLoja.ConsultarFornecedoresNome();
                        }

                        //3-Editar
                        else if (opcao == "3")
                        {
                            sistemaLoja.EditarFornecedorCNPJ();
                        }

                        //4-Remover
                        else if (opcao == "4")
                        {
                            sistemaLoja.RemoverFornecedorCNPJ();
                        }

                        //0-Retornar
                        else if (opcao == "0")
                        {
                            break;
                        }

                    }

                }

                //3-Produto!
                else if (opcao == "3")
                {
                    opcao = menu.MenuProduto();

                    while (true)
                    {
                        //1-Cadastrar Produto
                        if (opcao == "1")
                        {
                            sistemaLoja.CadastrarProduto();
                        }

                        //2-Consultar Produto
                        else if (opcao == "2")
                        {
                            sistemaLoja.ConsultarProdutoPorNome();
                        }

                        //3-Editar Produto
                        else if (opcao == "3")
                        {
                            sistemaLoja.EditarProduto();
                        }

                        //4-Remover
                        else if (opcao == "4")
                        {
                            sistemaLoja.RemoverProduto();
                        }

                        //0-Retornar
                        else if (opcao == "0")
                        {
                            break;
                        }

                    }
                }

                //4-Cliente!
                else if (opcao == "4")
                {
                    menu.MenuCliente();
                }

                //5-Compra!
                else if (opcao == "5")
                {
                    menu.MenuCompra();
                }

                //6-Venda!
                else if (opcao == "6")
                {
                    opcao = menu.MenuVenda();

                    if (opcao == "1")
                    {

                    }

                }

                //Sair
                else if (opcao == "0")
                {
                    return;
                }

            }




        }

    }
}