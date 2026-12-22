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
                switch (opcao)
                {
                    case "1":
                        while (true) //Mantém no Menu Funcionário após return dos métodos a baixo
                        {
                            opcao = menu.MenuFuncionario();

                            switch (opcao)
                            {
                                //1-Cadastrar
                                case "1":
                                    sistemaLoja.CadastrarFuncionario();
                                    break;

                                //2-Consultar por Nome
                                case "2":
                                    sistemaLoja.ConsultarFuncionariosNome();
                                    break;

                                //3-Editar
                                case "3":
                                    sistemaLoja.EditarFuncionarioCPF();
                                    break;

                                //4-Remover
                                case "4":
                                    sistemaLoja.RemoverFuncionarioCPF();
                                    break;

                                //0-Retornar
                                case "0":
                                    break;
                            }
                            break;
                        }
                        break;

                    //2-Fornecedor!
                    case "2":
                        while (true)
                        {
                            opcao = menu.MenuFornecedor();

                            switch (opcao)
                            {
                                //1-Cadastrar Fornecedor
                                case "1":
                                    sistemaLoja.CadastrarFornecedor();
                                    break;

                                //2-Consultar por Nome
                                case "2":
                                    sistemaLoja.ConsultarFornecedoresNome();
                                    break;

                                //3-Editar
                                case "3":
                                    sistemaLoja.EditarFornecedorCNPJ();
                                    break;

                                //4-Remover
                                case "4":
                                    sistemaLoja.RemoverFornecedorCNPJ();
                                    break;

                                //0-Retornar
                                case "0":
                                    break;
                            }
                            break;
                        }
                        break;

                    //3-Produto!
                    case "3":
                        opcao = menu.MenuProduto();

                        while (true)
                        {
                            switch (opcao)
                            {
                                //1-Cadastrar Produto
                                case "1":
                                    sistemaLoja.CadastrarProduto();
                                    break;

                                //2-Consultar Produto
                                case "2":
                                    sistemaLoja.ConsultarProdutoPorNome();
                                    break;

                                //3-Editar Produto
                                case "3":
                                    sistemaLoja.EditarProduto();
                                    break;

                                //4-Remover
                                case "4":
                                    sistemaLoja.RemoverProduto();
                                    break;

                                //0-Retornar
                                case "0":
                                    break;
                            }
                            break;
                        }
                        break;

                    //4-Cliente!
                    case "4":
                        opcao = menu.MenuCliente();
                        while (true)
                        {
                            switch (opcao)
                            {
                                case "1":
                                case "2":
                                case "3":
                                case "4":

                                case "0":
                                    break;
                            }

                        }

                    //5-Compra!
                    case "5":
                        opcao = menu.MenuCompra();
                        while (true)
                        {
                            switch (opcao)
                            {
                                case "1":
                                case "2":
                                case "3":
                                case "4":
                                case "0":
                                    break;
                            }
                            break;
                        }
                        break;


                    //6-Venda!
                    case "6":
                        opcao = menu.MenuCompra();
                        while (true)
                        {
                            switch (opcao)
                            {
                                case "1":
                                case "2":
                                case "3":
                                case "4":
                                case "0":
                                    break;
                            }
                            break;
                        }
                        break;

                    //Sair
                    case "0":
                        return;

                }

            }


        }

    }
}