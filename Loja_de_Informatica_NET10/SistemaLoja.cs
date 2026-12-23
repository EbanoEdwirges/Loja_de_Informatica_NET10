using Loja_de_Informatica_NET10;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;//Adicionar Classes CultureInfo(IgnoreNonSpace-Ignorar acentuação em textos) e ComprareInfo(IgnoreCase-Ignorar Maiúsculo e Minúsculo)

namespace Loja_de_Informatica_NET10
{

    //CLASSE SISTEMA DA LOJA
    internal class SistemaLoja
    {
        //estaciando as listas de todos os objetos que irei precisar no meu sistema
        internal List<Funcionario> _funcionarios = new List<Funcionario>();

        internal List<Fornecedor> _fornecedores = new List<Fornecedor>();

        internal List<Cliente> _clientes = new List<Cliente>();

        internal List<NotaFiscal> _notaFiscais = new List<NotaFiscal>();

        internal List<Compra> _compras = new List<Compra>();

        internal List<Venda> _vendas = new List<Venda>();

        internal List<CategoriaProduto> _categoriasProdutos = new List<CategoriaProduto>();


        //CompareInfo: Passa configurações do método CompareInfo do novo objeto da Classe CultureInfo para novo objeto criado do tipo CompareInfo
        //CultureInfo: Cria objeto com as funções da Classe CultureInfo na linguagem pt-BR
        CompareInfo comparador = new CultureInfo("pt-BR").CompareInfo;

        //MÉTODOS SISTEMA LOJA PARA MENU
        //MÉTODO EBIBIR MENU PRINCIPAL

        //MÉTODOS SISTEMA LOJA PARA FUNCIONÁRIO
        //MÉTODO CADASTRAR FUNCIONÁRIOO
        internal void CadastrarFuncionario()
        {
            //Também foram implementados no método "BuscarFuncionarioPorNome"
            Funcionario funcionario = new Funcionario();

            //Cadastro do nome
            while (true)
            {
                ListarFuncionarios();

                Console.WriteLine(Menu.nomeLoja);

                Console.WriteLine("CADASTRAR FUNCIONÁRIO\n");
                Console.WriteLine("INFORME 'NOME' DO FUNCIONÁRIO");
                Console.WriteLine("OU '0' PARA RETORNAR!\n");

                Console.Write("Nome: ");
                funcionario.Nome = (Console.ReadLine() ?? "").Trim();
                Console.Clear();
                if (funcionario.Nome == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(funcionario.Nome))
                {
                    Console.WriteLine("Nome inválido!\n");
                    Console.WriteLine("Digite qualquer tecla para continuar!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                bool nomeDuplicado = false;

                //Verifica se já existe Funcionário com esse nome
                foreach (Funcionario funcionarioExistente in _funcionarios)
                {
                    if (comparador.Compare(funcionarioExistente.Nome, funcionario.Nome, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0)
                    {
                        nomeDuplicado = true;
                        break;
                    }
                }

                if (nomeDuplicado)
                {
                    Console.WriteLine("CADASTRAR FUNCIONÁRIO\n");
                    Console.WriteLine("Já existe Funcionário cadastrado com este nome!\n");
                    Console.WriteLine("1-Tentar outro Nome;");
                    Console.WriteLine("2-Manter Nome informado;");
                    Console.WriteLine("0-Retornar.");
                    string opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "2" && opcao != "0")
                    {
                        Console.WriteLine("Valor inválido!\n");
                        Console.WriteLine("1-Tentar outro Nome;");
                        Console.WriteLine("2-Manter Nome informado;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    if (opcao == "1")
                    {
                        continue;
                    }

                    break;
                }

                break;
            }
            Console.WriteLine("CADASTRAR FUNCIONÁRIO\n");
            Console.WriteLine($"Nome: {funcionario.Nome}");

            Console.Write("Telefone: ");
            funcionario.Telefone = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
            Console.Clear();
            while (funcionario.Telefone.Length != 11)
            {
                Console.WriteLine("Formato Telefone 'DDD + 9 números'!\n");
                Console.Write("Telefone: ");
                funcionario.Telefone = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                Console.Clear();
            }

            while (true)
            {
                Console.WriteLine("CADASTRAR FUNCIONÁRIO\n");
                Console.WriteLine($"Nome: {funcionario.Nome}");
                Console.WriteLine($"Telefone: {funcionario.Telefone}");

                Console.Write("CPF: ");
                funcionario.CPF = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                Console.Clear();
                while (funcionario.CPF.Length != 11)
                {
                    Console.WriteLine("CPF deve conter 11 números!\n");
                    Console.Write("CPF: ");
                    funcionario.CPF = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                    Console.Clear();
                }
                bool cpfDuplicado = false;
                foreach (Funcionario funcionarioExistente in _funcionarios)
                {
                    if (comparador.Compare(funcionarioExistente.CPF, funcionario.CPF) == 0)
                    {
                        cpfDuplicado = true;
                        break;
                    }
                }

                if (cpfDuplicado)
                {
                    Console.WriteLine("Já existe este CPF cadastrado!\n");
                    Console.WriteLine("1-Tentar outro CPF;");
                    Console.WriteLine("0-Retornar.");
                    string opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar outro CPF;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }

                break;
            }

            Console.WriteLine("CADASTRAR FUNCIONÁRIO\n");
            Console.WriteLine($"Nome: {funcionario.Nome}");
            Console.WriteLine($"Telefone: {funcionario.Telefone}");
            Console.WriteLine($"CPF: {funcionario.CPF}");

            Console.Write("Função: ");
            funcionario.Funcao = Console.ReadLine() ?? "";

            Console.Write("Salário: ");
            decimal salario;
            while (!decimal.TryParse(Console.ReadLine(), out salario))
            {
                Console.Write("Salário inválido! Informe valor correto: ");
            }
            funcionario.Salario = salario;
            Console.Clear();

            _funcionarios.Add(funcionario);

            Console.WriteLine("Funcionário cadastrado com sucesso!\n");
            Console.WriteLine("Precione qualquer tecla para retornar.");
            Console.ReadKey();
            Console.Clear();
        }

        //MÉTODO LISTAR FUNCIONÁRIOS
        internal void ListarFuncionarios()
        {

            if (_funcionarios.Count == 0)
            {
                Console.WriteLine("Não existe funcionário cadastrado");
                Console.WriteLine("---------------------------------------------------------------------\n");
                return;
            }

            Console.WriteLine("FUNCIONÁRIOS CADASTRADOS:\n");

            //foreach está dizendo, Para cada funcionário existente dentro de _funcionarios: pegue esse funcionário e mostre seus dados(Nome, Telefone, Funcão)
            foreach (Funcionario funcionario in _funcionarios)
            {
                Console.Write($"Nome: {funcionario.Nome}");
                Console.Write($" - Telefone: {funcionario.Telefone}");
                Console.Write($" - CPF: {funcionario.CPF}");
                Console.WriteLine($" - Função: {funcionario.Funcao}");
            }

            Console.WriteLine("---------------------------------------------------------------------\n");
        }

        //MÉTODO BUSCAR FUNCIONÁRIO PELO CPF
        internal Funcionario? BuscarFuncionarioPorCPF(string cpf)
        {
            foreach (Funcionario funcionario in _funcionarios)
            {
                if (funcionario.CPF == cpf)
                {
                    return funcionario;
                }
            }
            return null;
        }

        //BUSCAR FUNCIONÁRIOS PELO NOME
        internal List<Funcionario> BuscarFuncionariosPorNome(string nome)
        {
            List<Funcionario> _funcionariosEncontrados = new List<Funcionario>();

            //Cria objeto com as funções da Classe CultureInfo na linguagem pt-BR
            //CultureInfo cultura = new CultureInfo("pt-BR");

            //Passa configurações do método CompareInfo do novo objeto da Classe CultureInfo para novo objeto criado do tipo CompareInfo
            //CompareInfo comparador = cultura.CompareInfo;

            foreach (Funcionario funcionario in _funcionarios)
            {
                //Utiliza as configurações do novo objeto "comparador" para comparar e ignorar maiúsculo e minúsculo, também com ou sem acentuação
                //IndexOf retorna posição do início da string buscada e caso não encontre, retorna "0", portanto ">= 0" se encontrar irá retornar valor igual ou maior que "0", caso não, retorna "-1", então condição será "true" quando encontrar ou "false" quando não encontrar, devido a verificação ">= 0"
                if (funcionario.Nome != null && comparador.IndexOf(funcionario.Nome, nome, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
                {
                    _funcionariosEncontrados.Add(funcionario);
                }
            }
            return _funcionariosEncontrados;
        }

        /*
        //MÉTODO CONSULTAR FUNCIONÁRIO PELO CPF
        internal void ConsultarFuncionarioCPF()
        {
            string cpf;
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("CONSULTAR FUNCIONÁRIO\n");

                Console.WriteLine("INFORME '0' PARA RETORNAR ou!\n");
                Console.Write($"Informe CPF: ");

                cpf = Console.ReadLine() ?? "";

                if (cpf == "0")
                {
                    return;
                }

                Console.Clear();

                if (string.IsNullOrWhiteSpace(cpf))
                {
                    Console.WriteLine("VALOR INVÁLIDO!\n");
                    Console.WriteLine("Precione qualquer tecla para tentar novamente!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }
                break;
            }

            Funcionario? funcionario = BuscarFuncionarioPorCPF(cpf);

            if (funcionario == null)
            {
                Console.WriteLine(">>> Funcionario não encontrado!\n");
                Console.WriteLine("Precione qualquer tecla para retornar!");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            Console.WriteLine($"Nome: {funcionario.Nome}");
            Console.WriteLine($"Telefone: {funcionario.Telefone}");
            Console.WriteLine($"Função: {funcionario.Funcao}");
        }
        */

        //CONSULTAR FUNCIONARIO PELO NOME
        internal void ConsultarFuncionariosNome()
        {
            ListarFuncionarios();

            if (_funcionarios.Count == 0)
            {
                return;
            }

            List<Funcionario> _funcionariosEncontrados;
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("CONSULTAR FUNCIONÁRIO\n");

                Console.WriteLine("INFORME '0' PARA RETORNAR ou!\n");
                Console.Write("Informe Nome: ");
                string nomeFuncionario = Console.ReadLine() ?? "";
                Console.Clear();

                if (nomeFuncionario == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(nomeFuncionario))
                {
                    Console.WriteLine("VALOR INVÁLIDO!");
                    Console.WriteLine("Precione qualquer tecla para tentar novamente!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                _funcionariosEncontrados = BuscarFuncionariosPorNome(nomeFuncionario);

                if (_funcionariosEncontrados.Count == 0)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("CONSULTAR FUNCIONÁRIO\n");

                    Console.WriteLine(">>> Não foi encontrado Funcionário!! <<<\n");
                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");

                    string opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("CONSULTAR FUNCIONÁRIO\n");

                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }

                break;
            }

            foreach (Funcionario funcionario in _funcionariosEncontrados)
            {
                Console.Write($"Nome: {funcionario.Nome}");
                Console.WriteLine($" - Telefone: {funcionario.Telefone}");
                Console.WriteLine($"CPF: {funcionario.CPF}\n");
            }

            Console.WriteLine("\nPrecione qualquer tecla para retornar!");

            Console.ReadKey();
            Console.Clear();
        }

        //REMOVER FUNCIONARIO
        internal void RemoverFuncionarioCPF()
        {
            ListarFuncionarios();

            if (_funcionarios.Count == 0)
            {
                return;
            }

            Funcionario? funcionario;
            string opcao;
            while (true)
            {
                Console.WriteLine("INFORME '0' PARA RETORNAR ou!\n");
                Console.Write("Informe CPF: ");
                string cpf = Console.ReadLine() ?? "";
                Console.Clear();

                if (cpf == "0")
                {
                    return;
                }

                funcionario = BuscarFuncionarioPorCPF(cpf);

                if (funcionario == null)
                {
                    Console.WriteLine("Funcionário não encontrado!");

                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");

                    opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }
                break;
            }

            Console.WriteLine("Confirmar remoção do Funcionário?\n");
            Console.Write($"Nome: {funcionario.Nome} - ");
            Console.Write($"CPF: {funcionario.CPF} - ");
            Console.WriteLine($"Função: {funcionario.Funcao}\n");
            Console.WriteLine("Deseja confirmar remoção do Funcionário?\n");
            Console.WriteLine("1-Confirmar e Remover;");
            Console.WriteLine("0-Retornar.");
            opcao = Console.ReadLine() ?? "";
            Console.Clear();

            while (opcao != "1" && opcao != "0")
            {
                Console.WriteLine("VALOR INVÁLIDO!\n");
                Console.Write($"Nome: {funcionario.Nome} - ");
                Console.Write($"CPF: {funcionario.CPF} - ");
                Console.WriteLine($"Função: {funcionario.Funcao}\n");
                Console.WriteLine("Deseja confirmar remoção do Funcionário?\n");
                Console.WriteLine("1-Confirmar e Remover;");
                Console.WriteLine("0-Retornar.");
                opcao = Console.ReadLine() ?? "";
                Console.Clear();
            }

            if (opcao == "0")
            {
                return;
            }

            _funcionarios.Remove(funcionario);
            Console.WriteLine("Funcionário removido com sucesso!");
            Console.Write("\nPrecione qualquer tecla para retornar.");
            Console.ReadKey();
            Console.Clear();
        }


        //EDITAR FUNCIONÁRIO
        //Nome, Telefone, CPF, Função e Salário
        internal void EditarFuncionarioCPF()
        {
            ListarFuncionarios();

            if (_funcionarios.Count == 0)
            {
                return;
            }

            Funcionario? funcionario;
            string opcao;
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("EDITAR FUNCIONÁRIO\n");

                Console.WriteLine("INFORME '0' PARA RETORNAR OU!\n");
                Console.WriteLine("Informe CPF: ");
                string cpf = Console.ReadLine() ?? "";
                Console.Clear();

                if (cpf == "0")
                {
                    return;
                }

                funcionario = BuscarFuncionarioPorCPF(cpf);

                while (funcionario == null)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("EDITAR FUNCIONÁRIO\n");
                    Console.WriteLine("Funcionário não encontrado!");
                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");

                    opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.Clear();
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("EDITAR FUNCIONÁRIO\n");
                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }
                break;
            }

            //NOME
            Console.WriteLine(Menu.nomeLoja);
            Console.WriteLine("EDITAR FUNCIONÁRIO\n");
            Console.WriteLine("Informe novo valor para editar ou precione ENTER para próximo campo!\n");
            Console.Write($"Nome ({funcionario.Nome}): ");

            string nome = Console.ReadLine() ?? "";

            //verifica se parâmetro é "nulo", "vazio" ou "apenas espaços"
            // e "!" inverte valor booleano (true para false ou false para true)
            if (!string.IsNullOrWhiteSpace(nome))
            {
                funcionario.Nome = nome;
            }

            //TELEFONE
            Console.Write($"Telefone ({funcionario.Telefone}): ");

            string telefone = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(telefone))
            {
                funcionario.Telefone = telefone;
            }

            //CPF
            Console.Write($"CPF ({funcionario.CPF}): ");

            string Cpf = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(Cpf))
            {
                funcionario.CPF = Cpf;
            }

            //FUNÇÃO
            Console.Write($"Função ({funcionario.Funcao}): ");

            string funcao = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(funcao))
            {
                funcionario.Funcao = funcao;
            }

            //SALÁRIO
            Console.Write($"Salário ({funcionario.Salario}): ");

            string entradaSalario = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(entradaSalario))
            {
                decimal salario;
                while (!decimal.TryParse(entradaSalario, out salario))
                {
                    Console.WriteLine("Salário inválido! Informe valor compatível: ");
                    entradaSalario = Console.ReadLine() ?? "";
                }

                funcionario.Salario = salario;
            }
            Console.Clear();
            Console.WriteLine("\nFuncionário editado com sucesso!\n");
            Console.WriteLine("Precione qualquer tecla para retornar!");
            Console.ReadKey();
            Console.Clear();
        }


        //MÉTODOS SISTEMA LOJA PARA FORNECEDOR
        //MÉTODO CADASTRAR FORNECEDOR
        internal void CadastrarFornecedor()
        {
            Fornecedor fornecedor = new Fornecedor();

            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("CADASTRO FORNECEDOR!\n");
                Console.WriteLine("INFORME NOME FORNECEDOR OU '0' PARA RETORNAR!\n");

                Console.Write("Nome: ");
                fornecedor.Nome = (Console.ReadLine() ?? "").Trim();
                Console.Clear();
                if (fornecedor.Nome == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(fornecedor.Nome))
                {
                    Console.WriteLine("Nome Inválido!");
                    Console.WriteLine("Informe qualquer tecla para continuar!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                bool nomeDuplicado = false;
                foreach (Fornecedor fornecedorExistente in _fornecedores)
                {
                    if (comparador.Compare(fornecedorExistente.Nome, fornecedor.Nome) == 0)
                    {
                        nomeDuplicado = true;
                        break;
                    }
                }

                if (nomeDuplicado)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("Já existe Fornecedor com este Nome!");
                    Console.WriteLine("1-Tentar outro Nome;");
                    Console.WriteLine("0-Retornar.");

                    string opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("OPÇÃO INVÁLIDA!\n");
                        Console.WriteLine("1-Tentar outro Nome;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }

                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine($"Nome: {fornecedor.Nome}");
                Console.Write("Telefone: ");
                fornecedor.Telefone = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                Console.Clear();

                while (fornecedor.Telefone.Length != 11)
                {
                    Console.WriteLine("Formato Telefone 'DDD + 9 números'!\n");
                    Console.Write("Telefone: ");
                    fornecedor.Telefone = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                    Console.Clear();
                }

                while (true)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine($"Nome: {fornecedor.Nome}");
                    Console.WriteLine($"Telefone: {fornecedor.Telefone}");
                    Console.Write("CNPJ: ");
                    fornecedor.CNPJ = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                    Console.Clear();
                    while (fornecedor.CNPJ.Length != 14)
                    {
                        Console.WriteLine("CNPJ precisa ter 14 numerais para ser válido!\n");
                        Console.Write("CNPJ: ");
                        fornecedor.CNPJ = Utilitarios.somenteNumeros(Console.ReadLine() ?? "");
                        Console.Clear();
                    }

                    bool cnpjDuplicado = false;
                    foreach (Fornecedor fornecedorExistente in _fornecedores)
                    {
                        if (comparador.Compare(fornecedorExistente.CNPJ, fornecedor.CNPJ) == 0)
                        {
                            cnpjDuplicado = true;
                            break;
                        }
                    }

                    if (cnpjDuplicado)
                    {
                        Console.WriteLine("Já existe Fornecedor com esse CNPJ!");
                        Console.WriteLine("1-Tentar outro CNPJ;");
                        Console.WriteLine("0-Retornar.");

                        string opcao = Console.ReadLine() ?? "";
                        Console.Clear();

                        while (opcao != "1" && opcao != "0")
                        {
                            Console.WriteLine("OPÇÃO INVÁLIDA!");
                            Console.WriteLine("1-Tentar outro CNPJ;");
                            Console.WriteLine("0-Retornar.");

                            opcao = Console.ReadLine() ?? "";
                            Console.Clear();
                        }

                        if (opcao == "0")
                        {
                            return;
                        }

                        continue;
                    }

                    break;
                }
                break;
            }

            _fornecedores.Add(fornecedor);
            Console.Clear();

            Console.WriteLine("Fornecedor cadastrado com sucesso!\n");
            Console.WriteLine("Precione qualquer tecla para retornar.");
            Console.ReadKey();
            Console.Clear();
        }


        //LISTAR FORNECEDORES
        internal void ListarFornecedores()
        {
            if (_fornecedores.Count == 0)
            {
                Console.WriteLine("Não existe Fornecedor cadastrado!");
                Console.WriteLine("---------------------------------------------------------------------\n");

                return;
            }

            Console.WriteLine("FORNECEDORES JÁ CADASTRADOS!\n");
            foreach (Fornecedor fornecedor in _fornecedores)
            {
                Console.Write($"Nome: {fornecedor.Nome} - ");
                Console.Write($"Telefone: {fornecedor.Telefone} - ");
                Console.Write($"CNPJ: {fornecedor.CNPJ}\n");
            }
            Console.WriteLine("---------------------------------------------------------------------\n");
        }


        //BUSCAR FORNECEDOR POR CNPJ
        internal Fornecedor? BuscarFornecedorPorCNPJ(string cnpj)
        {
            foreach (Fornecedor fornecedor in _fornecedores)
            {
                if (fornecedor.CNPJ == cnpj)
                {
                    return fornecedor;
                }
            }
            return null;
        }


        //BUSCAR FORNECEDORES POR NOME
        internal List<Fornecedor> BuscarFornecedoresPorNome(string nome)
        {
            List<Fornecedor> _fornecedoresEncontrados = new List<Fornecedor>();

            foreach (Fornecedor fornecedor in _fornecedores)
            {
                if (comparador.IndexOf(fornecedor.Nome, nome, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
                {
                    _fornecedoresEncontrados.Add(fornecedor);
                }
            }
            return _fornecedoresEncontrados;
        }

        /*
        //CONSULTAR FORNECEDOR POR CNPJ
        internal void ConsultarFornecedorCNPJ()
        {
            if (_fornecedores.Count == 0)
            {
                ListarFornecedores();
                return;
            }

            Console.Write("Informe CNPJ: ");
            string cnpj = Console.ReadLine() ?? "";

            Fornecedor? fornecedor = BuscarFornecedorPorCNPJ(cnpj);

            if (fornecedor == null)
            {
                Console.WriteLine("Fornecedor não encontrado!");
                Console.WriteLine("Precione qualquer tecla para retornar!");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            Console.Write($"Nome: {fornecedor.Nome}");
            Console.Write($"Telefone: {fornecedor.Telefone}");
        }
        */

        //SELECIONAR FORNECEDOR
        internal Fornecedor? SelecionarFornecedorCNPJ()
        {
            ListarFornecedores();

            if (_fornecedores.Count == 0)
            {
                return null;
            }

            Fornecedor? fornecedor;
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("REMOVER FUNCIONÁRIO\n");
                Console.WriteLine("PARA RETORNAR INFORME '0' ou");
                Console.Write("Informe CNPJ: ");
                string cnpj = Console.ReadLine() ?? "";
                string opcao;
                Console.Clear();

                if (cnpj == "0")
                {
                    return null;
                }


                if (string.IsNullOrWhiteSpace(cnpj))
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("VALOR INVÁLIDO!\n");
                    Console.WriteLine("Informe qualquer tecla para continuar!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                fornecedor = BuscarFornecedorPorCNPJ(cnpj);
                if (fornecedor == null)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("REMOVER FUNCIONÁRIO\n");
                    Console.WriteLine("FORNECEDOR NÃO ENCONTRADO!\n");
                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");
                    Console.Clear();

                    opcao = Console.ReadLine() ?? "";
                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("OPCAO INVÁLIDA!\n");
                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return null;
                    }

                    continue;
                }
                return fornecedor;
            }
        }


        //CONSULTAR FORNECEDORES PELO NOME
        internal void ConsultarFornecedoresNome()
        {
            ListarFornecedores();

            if (_fornecedores.Count == 0)
            {
                return;
            }

            List<Fornecedor>? _fornecedoresEncontrados;
            string opcao;
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("CONSULTAR FUNCIONÁRIO\n");

                Console.WriteLine("INFORME '0' PARA RETORNAR ou!\n");
                Console.Write("Informe Nome: ");
                string nomeFornecedor = Console.ReadLine()?.Trim() ?? "";
                Console.Clear();

                if (nomeFornecedor == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(nomeFornecedor))
                {
                    Console.WriteLine("VALOR INVÁLIDO!");
                    Console.WriteLine("Precione qualquer tecla para continuar!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                _fornecedoresEncontrados = BuscarFornecedoresPorNome(nomeFornecedor);

                if (_fornecedoresEncontrados.Count == 0)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("NENHUM FORNECEDOR ENCONTRADO COM ESTE NOME!\n");
                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine()?.Trim() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("OPÇÃO INVÁLIDA!\n");
                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }

                break;
            }

            Fornecedor? fornecedorModificar;
            string cnpj;
            while (true)
            {
                foreach (Fornecedor fornecedor in _fornecedoresEncontrados)
                {
                    Console.Write($"Nome: {fornecedor.Nome} - ");
                    Console.Write($"Telefone: {fornecedor.Telefone} - ");
                    Console.Write($"CNPJ: {fornecedor.CNPJ}\n");
                }

                Console.WriteLine("----------------------------------------------------\n");
                Console.WriteLine("OPÇÕES:\n");
                Console.WriteLine("1-Informe CNPJ para selecionar Fornecedor;");
                Console.WriteLine("0-Retornar.");
                cnpj = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                Console.Clear();

                if (cnpj == "0")
                {
                    return;
                }

                if (cnpj.Length != 14)
                {
                    Console.WriteLine("CNPJ INVÁLIDO!");
                    Console.WriteLine("Informe qualquer tecla para continuar!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                fornecedorModificar = BuscarFornecedorPorCNPJ(cnpj);
                break;
            }

            while (true)
            {
                Console.Write($"Nome: {fornecedorModificar?.Nome} - ");
                Console.Write($"Nome: {fornecedorModificar?.Telefone} - ");
                Console.Write($"Nome: {fornecedorModificar?.CNPJ}\n\n");
                Console.WriteLine("1-Editar;");
                Console.WriteLine("2-Remover;");
                Console.WriteLine("0-Retonar.");
                opcao = Console.ReadLine()?.Trim() ?? "";
                Console.Clear();

                switch (opcao)
                {
                    case "1":
                        //NOME
                        Console.WriteLine("Informe novo valor ou precione ENTER para próximo campo!\n");
                        Console.WriteLine($"Nome: ({fornecedorModificar?.Nome}): ");
                        string nome = Console.ReadLine()?.Trim() ?? "";
                        Console.Clear();

                        if (!string.IsNullOrWhiteSpace(nome))
                        {
                            fornecedorModificar?.Nome = nome;
                        }

                        //TELEFONE
                        Console.WriteLine($"Telefone: ({fornecedorModificar?.Telefone}): ");
                        string telefone = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                        Console.Clear();

                        if (!string.IsNullOrWhiteSpace(telefone))
                        {
                            while (telefone.Length != 11)
                            {
                                Console.WriteLine("TELEFONE INVÁLIDO!\n");
                                Console.WriteLine("Formato telefone precisa ser 'DDD'+ 9 numerais:");
                                Console.WriteLine($"Telefone: ");
                                telefone = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                                Console.Clear();

                                fornecedorModificar?.Telefone = telefone;
                            }
                        }

                        //CNPJ
                        Console.WriteLine("CNPJ: ");
                        string Cnpj = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                        Console.Clear();

                        if (!string.IsNullOrWhiteSpace(Cnpj))
                        {
                            while (Cnpj.Length != 14)
                            {
                                Console.WriteLine("CNPJ INVÁLIDO!\n");
                                Console.WriteLine("CNPJ precisa ter 14 numerais:");
                                Console.WriteLine($"CNPJ: ");
                                Cnpj = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                                Console.Clear();
                            }

                            fornecedorModificar?.CNPJ = Cnpj;
                        }

                        Console.WriteLine("Fornecedor editado com sucesso!");
                        Console.WriteLine("Informe qualquer tecla para retornar.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case "2":
                        Console.WriteLine("DESEJA CONFIRMAR REMOÇÃO DO FORNECEDOR?\n");
                        Console.Write($"Nome: {fornecedorModificar?.Nome} - ");
                        Console.Write($"Telefone: {fornecedorModificar?.Telefone} - ");
                        Console.Write($"CNPJ: {fornecedorModificar?.CNPJ}\n\n");
                        Console.WriteLine("1- Cofirmar e remover;");
                        Console.WriteLine("0- Não. Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();

                        while (opcao != "1" && opcao != "0")
                        {
                            Console.WriteLine("VALOR INVÁLIDO!! INFORME: \n");
                            Console.WriteLine("1- Cofirmar e remover;");
                            Console.WriteLine("0- Não. Retornar.");
                            opcao = Console.ReadLine() ?? "";
                            Console.Clear();
                        }

                        if (opcao == "0")
                        {
                            return;
                        }

                        _fornecedores.Remove(fornecedorModificar);

                        Console.WriteLine("FORNECEDOR REMOVIDO COM SUCESSO!\n");
                        Console.WriteLine("Informe qualquer tecla para retornar.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case "0":
                        return;

                    default:
                        Console.WriteLine("VALOR INVÁLIDA!");
                        Console.WriteLine("Informe qualquer tecla para continuar!");
                        Console.ReadKey();
                        Console.Clear();
                        continue;
                }
                break;
            }
        }


        //REMOVER FORNECEDOR
        internal void RemoverFornecedorCNPJ()
        {
            ListarFornecedores();

            if (_fornecedores.Count == 0)
            {
                return;
            }

            Console.WriteLine(Menu.nomeLoja);
            Console.WriteLine("REMOVER FUNCIONÁRIO\n");
            Console.WriteLine("PARA RETORNAR INFORME '0' ou");
            Console.Write("Informe CNPJ: ");
            string cnpj = Console.ReadLine() ?? "";
            string opcao;
            Console.Clear();

            if (cnpj == "0")
            {
                return;
            }

            Fornecedor? fornecedor;
            while (true)
            {
                while (string.IsNullOrWhiteSpace(cnpj))
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("VALOR INVÁLIDO!\n");
                    Console.WriteLine("PARA RETORNAR INFORME '0' ou");
                    Console.Write("Informe CNPJ: ");
                    cnpj = Console.ReadLine() ?? "";
                    Console.Clear();

                    if (cnpj == "0")
                    {
                        return;
                    }
                }

                fornecedor = BuscarFornecedorPorCNPJ(cnpj);
                while (fornecedor == null)
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("REMOVER FUNCIONÁRIO\n");
                    Console.WriteLine("FORNECEDOR NÃO ENCONTRADO!\n");
                    Console.WriteLine("1-Tentar novamente;");
                    Console.WriteLine("0-Retornar.");
                    Console.Clear();

                    opcao = Console.ReadLine() ?? "";
                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine(Menu.nomeLoja);
                        Console.WriteLine("OPCAO INVÁLIDA!\n");
                        Console.WriteLine("1-Tentar novamente;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("REMOVER FUNCIONÁRIO\n");
                    Console.Write("Informe CNPJ: ");
                    cnpj = Console.ReadLine() ?? "";
                    fornecedor = BuscarFornecedorPorCNPJ(cnpj);
                    Console.Clear();
                }
                break;
            }

            Console.WriteLine("DESEJA CONFIRMAR REMOÇÃO DO FORNECEDOR?\n");
            Console.Write($"Nome: {fornecedor.Nome} - ");
            Console.Write($"Telefone: {fornecedor.Telefone} - ");
            Console.Write($"CNPJ: {fornecedor.CNPJ}\n");
            Console.WriteLine("1- Cofirmar e remover;");
            Console.WriteLine("0- Não. Retornar.");
            opcao = Console.ReadLine() ?? "";
            Console.Clear();

            while (opcao != "1" && opcao != "0")
            {
                Console.WriteLine("VALOR INVÁLIDO!! INFORME: \n");
                Console.WriteLine("1- Cofirmar e remover;");
                Console.WriteLine("0- Não. Retornar.");
                opcao = Console.ReadLine() ?? "";
                Console.Clear();
            }

            if (opcao == "0")
            {
                return;
            }

            _fornecedores.Remove(fornecedor);

            Console.WriteLine("FORNECEDOR REMOVIDO COM SUCESSO!\n");
            Console.WriteLine("Informe qualquer tecla para retornar.");
            Console.ReadKey();
            Console.Clear();
        }

        //EDITAR FORNECEDOR
        internal void EditarFornecedorCNPJ()
        {
            ListarFornecedores();

            if (_fornecedores.Count == 0)
            {
                return;
            }

            Fornecedor? fornecedor;
            string opcao;
            //LOCALIZAR FORNECEDOR
            while (true)
            {
                Console.WriteLine(Menu.nomeLoja);
                Console.WriteLine("PARA RETORNAR INFORME 'O' ou PARA CONTINUAR");
                Console.Write("Informe CNPJ: ");
                string cnpj = Console.ReadLine() ?? "";
                Console.Clear();

                if (cnpj == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(cnpj))
                {
                    Console.WriteLine(Menu.nomeLoja);
                    Console.WriteLine("VALOR INFORMADO INVÁLIDO!\n");
                    Console.WriteLine("PARA RETORNAR INFORME 'O' ou PARA CONTINUAR");
                    Console.Write("Informe CNPJ: ");
                    cnpj = Console.ReadLine() ?? "";
                    Console.Clear();

                    if (cnpj == "0")
                    {
                        return;
                    }
                }

                fornecedor = BuscarFornecedorPorCNPJ(cnpj);

                if (fornecedor == null)
                {
                    Console.WriteLine("FORNECEDOR NÃO ENCONTRADO!\n");
                    Console.WriteLine("1-Tentar novamente");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                    Console.Clear();

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("VALOR INVÁLIDO!\n");
                        Console.WriteLine("1-Tentar novamente");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                        Console.Clear();
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    continue;
                }
                break;
            }

            //NOME
            Console.WriteLine("Informe novo valor ou precione ENTER para próximo campo!\n");
            Console.WriteLine($"Nome: ({fornecedor.Nome}): ");
            string nome = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(nome))
            {
                fornecedor.Nome = nome;
            }

            //TELEFONE
            Console.WriteLine($"Telefone: ({fornecedor.Telefone}): ");
            string telefone = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
            Console.Clear();

            while (telefone.Length != 11)
            {
                Console.WriteLine("TELEFONE INVÁLIDO!\n");
                Console.WriteLine("Formato telefone precisa ser 'DDD'+ 9 numerais:");
                Console.WriteLine($"Telefone: ");
                telefone = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                Console.Clear();
            }

            fornecedor.Telefone = telefone;

            //CNPJ
            Console.WriteLine("CNPJ: ");
            string Cnpj = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
            Console.Clear();

            while (Cnpj.Length != 14)
            {
                Console.WriteLine("CNPJ INVÁLIDO!\n");
                Console.WriteLine("CNPJ precisa ter 14 numerais:");
                Console.WriteLine($"CNPJ: ");
                Cnpj = Utilitarios.somenteNumeros(Console.ReadLine()?.Trim() ?? "");
                Console.Clear();
            }

            fornecedor.CNPJ = Cnpj;

            Console.WriteLine("Fornecedor editado com sucesso!");
            Console.WriteLine("Informe qualquer tecla para retornar.");
            Console.ReadKey();
            Console.Clear();
        }

        /*
        public void ProdutosFornecedor(string cnpj)
        {

        }
        */


        //MÉTODOS SISTEMA LOJA PARA CLIENTE
        //CADASTRAR CLIENTE
        internal void CadastrarCLiente()
        {
            Cliente cliente = new Cliente();

            Console.WriteLine("Nome: ");
            cliente.Nome = Console.ReadLine() ?? "";

            Console.WriteLine("Telefone: ");
            cliente.Telefone = Console.ReadLine() ?? "";

            Console.WriteLine("CPF: ");
            cliente.CPF = Console.ReadLine() ?? "";

            _clientes.Add(cliente);

            Console.WriteLine("Cliente cadastrado com sucesso!");
        }

        //LISTAR CLIENTES
        internal void ListarCLientes()
        {
            if (_clientes.Count == 0)
            {
                Console.WriteLine("Não existe cliente cadastrado!");

                return;
            }

            foreach (Cliente cliente in _clientes)
            {
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Telefone: {cliente.Telefone}");
                Console.WriteLine($"CPF: {cliente.CPF}\n");
            }
        }

        //BUSCAR CLIENTE POR CPF
        internal Cliente BuscarClientePorCPF(string cpf)
        {
            foreach (Cliente cliente in _clientes)
            {
                if (cliente.CPF == cpf)
                {
                    return cliente;
                }
            }
            return null;
        }

        //BUSCAR CLIENTE POR NOME
        internal Cliente BuscarClientePorNome(string nome)
        {
            foreach (Cliente cliente in _clientes)
            {
                if (cliente.Nome == nome)
                {
                    return cliente;
                }
            }
            return null;
        }

        //CONSULTAR CLIENTE POR CPF
        internal void ConsultarClienteCPF()
        {
            Console.Write("InformeCPF: ");
            string cpf = Console.ReadLine() ?? "";

            Cliente cliente = BuscarClientePorCPF(cpf);

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado!");

                return;
            }
            Console.WriteLine($"Nome: {cliente.Nome}");
            Console.WriteLine($"Telefone: {cliente.Telefone}");
        }

        //CONSULTAR CLIENTE POR NOME
        internal void ConsultarClienteNome()
        {
            Console.Write("Informe Nome: ");

            Cliente cliente = BuscarClientePorNome(Console.ReadLine() ?? "");

            if (cliente == null)
            {
                Console.WriteLine("Cliente não localizado!");

                return;
            }
            Console.Write($"Nome: {cliente.Nome}");
            Console.Write($"Telefone: {cliente.Telefone}");
        }

        //REMOVER CLIENTE
        internal void RemoverCLienteCPF()
        {
            Console.WriteLine("Informe CPF: ");
            string cpf = Console.ReadLine() ?? "";

            Cliente cliente = BuscarClientePorCPF(cpf);

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado!");

                return;
            }
            _clientes.Remove(cliente);

            Console.WriteLine("Cliente removido com sucesso!");
        }

        //EDITAR CLIENTE
        internal void EditarClienteCPF()
        {
            //LOCALIZAR CLIENTE
            Console.WriteLine("Informe CPF: ");
            string cpf = Console.ReadLine() ?? "";

            Cliente cliente = BuscarClientePorCPF(cpf);

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado!");

                return;
            }
            Console.WriteLine("Informe novo falor ou ENTER para próximo campo!\n");

            //NOME
            Console.Write($"Nome ({cliente.Nome}): ");
            string nome = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nome))
            {
                cliente.Nome = nome;
            }

            //TELEFONE
            Console.Write($"Telefone ({cliente.Telefone}): ");
            string telefone = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(telefone))
            {
                cliente.Telefone = telefone;
            }

            //CPF
            Console.Write($"CPF: ({cliente.CPF}): ");
            string Cpf = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(Cpf))
            {
                cliente.CPF = Cpf;
            }
            Console.WriteLine("Cliente editado com sucesso!");
        }

        //MÉTODO SISTEMA LOJA PARA CATEGORIA PRODUTO
        //CADASTRAR CATEGORIA PRODUTO
        internal void CadastrarCategoriaProduto()
        {
            CategoriaProduto categoriaProduto = new CategoriaProduto();

            Console.WriteLine("Informe Nome: ");
            string nome = Console.ReadLine() ?? "";

            //VERIFICAR SE NOME CATEGORIA PRODUTO JÁ EXISTE
            bool nomeExiste = true;

            while (nomeExiste)
            {
                nomeExiste = false;

                foreach (CategoriaProduto categoria in _categoriasProdutos)
                {
                    if (categoriaProduto.Nome == nome)
                    {
                        nomeExiste = true;

                        break;
                    }
                }

                if (nomeExiste)
                {
                    Console.WriteLine("Categoria Produto já existe!");
                    Console.WriteLine("1-Tentar novo nome; ");
                    Console.WriteLine("0-Retornar.");

                    string opcao = Console.ReadLine() ?? "";

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novo nome; ");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                    }

                    if (opcao == "0")
                    {
                        return;
                    }
                    Console.Write("Nome: ");
                    nome = Console.ReadLine() ?? "";
                }
            }
            categoriaProduto.Nome = nome;

            _categoriasProdutos.Add(categoriaProduto);

            Console.WriteLine("Categoria produto cadastrado com sucesso!");
        }

        //LISTAR CATEGORIAS PRODUTOS
        internal void ListarCategoriasProdutos()
        {
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria Produto Cadastrado!");

                return;
            }
            foreach (CategoriaProduto categoriaProduto in _categoriasProdutos)
            {
                Console.WriteLine($"Categoria: {categoriaProduto.Nome}");
            }

        }

        //BUSCAR CATEGORIA PRODUTO POR NOME
        internal CategoriaProduto BuscarCategoriaProdutoPorNome(string nomeCategoriaProduto)
        {
            foreach (CategoriaProduto categoriaProduto in _categoriasProdutos)
            {
                if (categoriaProduto.Nome == nomeCategoriaProduto)
                {
                    return categoriaProduto;
                }
            }
            return null;
        }

        //REMOVER CATEGORIA PRODUTO
        internal void RemoverCategoriaProduto()
        {
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria Produto Cadastrado!");

                return;
            }

            Console.Write("Informe Nome Categoria: ");

            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            if (categoriaProduto == null)
            {
                Console.WriteLine("Categoria de Produto NÃO encontrado!");

                return;
            }
            _categoriasProdutos.Remove(categoriaProduto);
            Console.WriteLine("Categoria Produto removido com sucesso!");
        }

        //MÉTODO SISTEMA LOJA PARA PRODUTO
        //CADASTRAR PRODUTO
        internal void CadastrarProduto()
        {
            //VERIFICAR SE EXISTE ALGUMA CATEGORIA E FORNECEDOR JÁ CADASTRADO
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria de Produto cadastrado!");
                Console.WriteLine("Necessário cadastrar Categoria antes de cadastrar Produto!!");

                return;
            }

            if (_fornecedores.Count == 0)
            {
                Console.WriteLine("Não existe Fornecedor cadasrtrado!");
                Console.WriteLine("Necessário cadastrar Fornecedor antes de cadastrar Produto!!");

                return;
            }

            //BUSCAR CATEGORIA
            Console.WriteLine("Informe NOME Categoria para Cadastro!");
            ListarCategoriasProdutos();
            Console.Write("\nCategoria: ");
            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            if (categoriaProduto == null)
            {
                Console.WriteLine("Não existe a Categoria informada!");
                Console.WriteLine("Necessário cadastrar Categoria para depois cadastrar Produto!!");

                return;
            }

            //CRIAR NOVO PRODUTO
            Produto produto = new Produto();

            //FORNECEDOR DESTE PRODUTO
            Console.WriteLine("Informe NOME do fornecedor!\n");
            ListarFornecedores();
            Console.Write("\nFornecedor: ");
            List<Fornecedor>? _fornecedoresEncontrados = BuscarFornecedoresPorNome(Console.ReadLine() ?? "");

            /* REVISAR TRECHO
            while (fornecedor == null)
            {
                Console.WriteLine("Fornecedor não encontrado!");
                Console.WriteLine("Informe NOME Fornecedor válido!");
                ListarFornecedores();
                Console.Write("\nFornecedor: ");
                fornecedor = BuscarFornecedorPorNome(Console.ReadLine() ?? "");
            }
            produto.NomeFornecedor = fornecedor.Nome;
            */

            //NOME PRODUTO
            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";

            //VERIFICAR SE JÁ EXISTE PRODUTO COM ESTE NOME
            bool nomeExiste = true;
            while (nomeExiste)
            {
                nomeExiste = false;

                foreach (Produto produtoV in categoriaProduto._produtos)
                {
                    if (produto.Nome == nome)
                    {
                        nomeExiste = true;
                        break;
                    }
                }

                if (nomeExiste)
                {
                    Console.WriteLine("Produto informado já existe!");
                    Console.WriteLine("1-Tentar novo Nome;");
                    Console.WriteLine("0-Retornar.");

                    string opcao = Console.ReadLine() ?? "";

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novo Nome;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                    }

                    if (opcao == "0")
                    {
                        return;
                    }
                    Console.WriteLine("Nome: ");
                    nome = Console.ReadLine() ?? "";
                }
            }
            produto.Nome = nome;

            //CÓDIGO DE BARRA PRODUTO
            Console.Write("Código de barra: ");
            string codigo = Console.ReadLine() ?? "";

            //VERIFICAR SE CÓDIGO DE BARRA JÁ EXISTE
            bool codigoExiste = true;

            while (codigoExiste)
            {
                codigoExiste = false;

                foreach (Produto produtoV in categoriaProduto._produtos)
                {
                    if (produto.CodigoBarra == codigo)
                    {
                        codigoExiste = true;
                        break;
                    }
                }

                if (codigoExiste)
                {
                    Console.WriteLine("Código de Barra já existe!");
                    Console.WriteLine("1-Tentar novo Còdigo de Barra;");
                    Console.WriteLine("0-Retornar.");

                    string opcao = Console.ReadLine() ?? "";

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novo Còdigo de Barra;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                    }

                    if (opcao == "0")
                    {
                        return;
                    }
                    Console.Write("Código de Barra: ");
                    codigo = Console.ReadLine() ?? "";
                }
            }
            produto.CodigoBarra = codigo;

            //FABRICANTE PRODUTO
            Console.Write("Fabricante: ");
            produto.Fabricante = Console.ReadLine() ?? "";

            //VALOR DE COMPRA
            Console.Write("Valor de compra: ");
            decimal.TryParse(Console.ReadLine(), out decimal valorCompra);
            produto.ValorCompra = valorCompra;

            //VALOR DE VENDA
            Console.Write("Valor de Venda: ");
            decimal.TryParse(Console.ReadLine(), out decimal valorVenda);
            produto.ValorVenda = valorVenda;

            //ADICIONANDO NOVO OBJETO PRODUTO A LISTA DE PRODUTOS DA CATEGORIA QUE FOI ENCONTRADA COM MÉTODO BUSCAR CATEGORIA E ALOCADO EM "categoriaProduto"
            categoriaProduto._produtos.Add(produto);
        }

        /*
        //LISTAR PRODUTOS
        private void ListarProdutos()
        {
            Console.WriteLine("Informe Categoria do Produto: \n");
            ListarCategoriasProdutos();
            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine());

            while(categoriaProduto == null)
            {
                Console.WriteLine("Categoria não encontrado!");
                Console.WriteLine("1-Tentar de novo;");
                Console.WriteLine("0-Retornar.");

                string opcao = Console.ReadLine();

                while(opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine();
                }

                if(opcao == "0")
                {
                    return;
                }

                Console.WriteLine("Informe categoria válida da lista: \n");
                ListarCategoriasProdutos();
                categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine());
            }

            foreach(Produto produto in categoriaProduto._produtos)
            {
                Console.WriteLine($"Código: {produto.CodigoBarra}" + $" - Nome: {produto.Nome}");
                Console.WriteLine($"Valor de Compra: {produto.ValorCompra}" + $" - Valor de Venda: {produto.ValorVenda}\n");
            }
        }
        */

        //LISTAR PRODUTOS ESTOQUE
        internal void ListarProdutos(CategoriaProduto categoriaProduto)
        {
            foreach (Produto produto in categoriaProduto._produtos)
            {
                Console.WriteLine($"Código: {produto.CodigoBarra}" + $" - Nome: {produto.Nome}");
                Console.WriteLine($"Valor de Compra: {produto.ValorCompra}" + $" - Valor de Venda: {produto.ValorVenda}\n");
            }
        }

        //BUSCAR PRODUTO POR NOME POR NOME
        internal Produto BuscarProdutoPorNome(CategoriaProduto categoriaProduto, string nomeProduto)
        {
            foreach (Produto produto in categoriaProduto._produtos)
            {
                if (produto.Nome == nomeProduto)
                {
                    return produto;
                }
            }
            return null;
        }

        //BUSCAR PRODUTO POR CÓDIGO DE BARRA
        internal Produto BuscarProdutoPorCodigo(CategoriaProduto categoriaProduto, string codigoProduto)
        {
            foreach (Produto produto in categoriaProduto._produtos)
            {
                if (produto.CodigoBarra == codigoProduto)
                {
                    return produto;
                }
            }
            return null;
        }

        //CONSULTAR PRODUTO POR NOME
        internal void ConsultarProdutoPorNome()
        {
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria de Produto cadastrado!");
                Console.WriteLine("Necessário Cadastrar Categoria e depois Produto antes de Consultar!");

                return;
            }

            Console.WriteLine("Informe Categoria desejada!");
            ListarCategoriasProdutos();
            Console.Write("Categoria: ");

            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            string opcao;

            while (categoriaProduto == null)
            {
                Console.WriteLine("Categoria Não localizada!");
                Console.WriteLine("1-Tentar novo nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }
                Console.Write("Categoria: ");
                categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");
            }

            if (categoriaProduto._produtos.Count == 0)
            {
                Console.WriteLine("Essa categoria ainda não possui Produto cadastrado!");

                return;
            }

            Console.WriteLine("Informe nome do Produto: ");
            ListarProdutos(categoriaProduto);
            Console.Write("\nProduto: ");

            string nomeProduto = Console.ReadLine() ?? "";
            Produto produto = BuscarProdutoPorNome(categoriaProduto, nomeProduto);

            while (produto == null)
            {
                Console.WriteLine("Produto não localizado!");
                Console.WriteLine("1-Tentar novo nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("Produto: ");
                nomeProduto = Console.ReadLine() ?? "";
                produto = BuscarProdutoPorNome(categoriaProduto, nomeProduto);
            }

            Console.WriteLine($"Código: {produto.CodigoBarra}" + $"Nome: {produto.Nome}");
            Console.WriteLine($"Valor: {produto.ValorVenda}");
        }

        //CONSULTAR PRODUTO POR CÓDIGO DE BARRA
        internal void ConsultarProdutoPorCodigo()
        {
            Console.WriteLine("Informe Cartegoria do Produto!");
            ListarCategoriasProdutos();
            Console.WriteLine("\nCategoria: ");

            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            string opcao;

            while (categoriaProduto == null)
            {
                Console.WriteLine("Categoria não encontrado!");
                Console.WriteLine("1-Tentar novo nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }
                Console.Write("Categoria: ");

                categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");
            }

            Console.WriteLine("Informe Código do Produto: ");
            ListarProdutos(categoriaProduto);
            Console.Write("\nCódigo do Produto: ");

            string codigoProduto = Console.ReadLine() ?? "";
            Produto produto = BuscarProdutoPorCodigo(categoriaProduto, codigoProduto);

            while (produto == null)
            {
                Console.WriteLine("Produto não localizado!");
                Console.WriteLine("1-Tentar novo nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("Código: ");
                codigoProduto = Console.ReadLine() ?? "";
                produto = BuscarProdutoPorCodigo(categoriaProduto, codigoProduto);
            }

            Console.WriteLine($"Código: {produto.CodigoBarra}" + $"Nome: {produto.Nome}");
            Console.WriteLine($"Valor: {produto.ValorVenda}");
        }

        //EXIBIR PRODUTO
        internal void ExibirProduto(Produto produto)
        {
            Console.WriteLine($"Código: {produto.CodigoBarra}" + $"Nome: {produto.Nome}");
            Console.WriteLine($"Valor: {produto.ValorVenda}");
        }

        //REMOVER PRODUTO
        internal void RemoverProduto()
        {
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria de Produto cadastrado!");
                Console.WriteLine("Necessário Cadastrar Categoria e depois Produto antes de Consultar!");

                return;
            }

            Console.WriteLine("REMOVER PRODUTO!\n");

            Console.WriteLine("Informe Categoria do Produto");
            ListarCategoriasProdutos();
            Console.Write("\nCategoria: ");
            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            string opcao;

            while (categoriaProduto == null)
            {
                Console.WriteLine("Categoria não encontrada!");
                Console.WriteLine("1-Tentar novo Nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo Nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("Categoria: ");
                categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");
            }

            ListarProdutos(categoriaProduto);

            Console.WriteLine("\nInforme Código do Produto a Remover: ");
            string codigo = Console.ReadLine() ?? "";

            Produto produto = BuscarProdutoPorCodigo(categoriaProduto, codigo);

            while (produto == null)
            {
                Console.WriteLine("Produto não localizado!");
                Console.WriteLine("1-Tentar novo dódigo;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo dódigo;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.WriteLine("Codigo do Produto: ");
                codigo = Console.ReadLine() ?? "";
                produto = BuscarProdutoPorCodigo(categoriaProduto, codigo);
            }

            Console.WriteLine("Confirmar Remoção do Produdo!\n");

            ExibirProduto(produto);

            Console.WriteLine("\n1-Remover Produto;!\n");
            Console.WriteLine("0-Retornar.");

            opcao = Console.ReadLine() ?? "";

            while (opcao != "1" && opcao != "0")
            {
                Console.WriteLine("\n1-Remover Produto;!\n");
                Console.WriteLine("0-Retornar.");
                opcao = Console.ReadLine() ?? "";
            }

            if (opcao == "0")
            {
                return;
            }

            categoriaProduto._produtos.Remove(produto);

            Console.WriteLine("Produto removido com sucesso!");
        }

        //EDITAR PRODUTO
        internal void EditarProduto()
        {
            if (_categoriasProdutos.Count == 0)
            {
                Console.WriteLine("Não existe Categoria ou Produto cadastrado!");
                Console.WriteLine("Necessário cadastrar Categoria e Produto antes de Editar!,");

                return;
            }

            Console.WriteLine("Informe Categoria do Produto: ");
            ListarCategoriasProdutos();
            Console.Write("\nCategoria: ");
            CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

            string opcao = Console.ReadLine() ?? "";

            while (categoriaProduto == null)
            {
                Console.WriteLine("Categoria não encontrada!");
                Console.WriteLine("1-Tentar novo nome;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("\nCategoria: ");
                categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");
            }

            Console.WriteLine("Informe Código do Produto a Editar!");
            ListarProdutos(categoriaProduto);
            Console.Write("Código Produto: ");

            Produto produto = BuscarProdutoPorCodigo(categoriaProduto, Console.ReadLine() ?? "");

            while (produto == null)
            {
                Console.WriteLine("Produto não localizado!");
                Console.WriteLine("1-Tentar novo Dódigo;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo Dódigo;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("Código Produto: ");

                produto = BuscarProdutoPorCodigo(categoriaProduto, Console.ReadLine() ?? "");
            }

            Console.WriteLine("Confirmar Edição do Produto!");
            ExibirProduto(produto);
            Console.WriteLine("\n1-Editar Produto;");
            Console.WriteLine("0-Retornar.");

            opcao = Console.ReadLine() ?? "";

            while (opcao != "1" && opcao != "0")
            {
                Console.WriteLine("\n1-Editar Produto;");
                Console.WriteLine("0-Retornar.");
                opcao = Console.ReadLine() ?? "";
            }

            if (opcao == "0")
            {
                return;
            }

            //EDITAR:
            //Nome, CodigoBarra, Fabricante,NomeFornecedor, ValorCompra, ValorVenda

            //NOME
            Console.WriteLine("Informe novo Valor ou ENTER para próximo campo!\n");

            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(nome))
            {
                produto.Nome = nome;
            }

            //CÓDIGO DE BARRA
            Console.Write("Código: ");

            string codigo = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(codigo))
            {
                produto.CodigoBarra = codigo;
            }

            //FABRICANTE
            Console.Write("Fabricante: ");

            string fabricante = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(fabricante))
            {
                produto.Fabricante = fabricante;
            }

            //FORNECEDOR
            Console.WriteLine("Informe CNPJ do Fornecedor!");
            ListarFornecedores();
            Console.Write("\nCNPJ Fornecedor: ");

            string CNPJFornecedor = Console.ReadLine() ?? "";

            Fornecedor fornecedor = new Fornecedor();

            if (!string.IsNullOrWhiteSpace(CNPJFornecedor))
            {
                fornecedor = BuscarFornecedorPorCNPJ(CNPJFornecedor);

                while (fornecedor == null)
                {
                    Console.WriteLine("Fornecedor não localizado!");
                    Console.WriteLine("1-Tentar novo CNPJ;");
                    Console.WriteLine("0-Retornar.");

                    opcao = Console.ReadLine() ?? "";

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novo CNPJ;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    Console.Write("\nCNPJ Fornecedor: ");

                    fornecedor = BuscarFornecedorPorCNPJ(Console.ReadLine() ?? "");
                }

                produto.NomeFornecedor = fornecedor.Nome;
            }


            //VALOR DE COMPRA
            Console.Write("Valor de Compra: ");

            string entrada = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(entrada))
            {
                if (decimal.TryParse(entrada, out decimal valorCompra))
                {
                    produto.ValorCompra = valorCompra;
                }
            }

            //VALOR DE VENDA
            Console.Write("Valor de Venda: ");

            entrada = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(entrada))
            {
                if (decimal.TryParse(entrada, out decimal valorVenda))
                {
                    produto.ValorVenda = valorVenda;
                }
            }
        }

        //PRODUTOS FORNECEDOR
        //CADASTRAR PRODUTO FORNECEDOR
        internal void CadastrarProdutoFornecedor(Fornecedor fornecedor, string codigo, string nome, decimal valorCompra)
        {
            Produto produto = new Produto();

            produto.CodigoBarra = codigo;

            produto.Nome = nome;

            produto.ValorCompra = valorCompra;

            fornecedor._produtosFornecedor.Add(produto);
        }

        //BUSCAR PRODUTO FORNECEDOR POR CÓDIGO
        internal Produto BuscarProdutoFornecedorPorCodigo(Fornecedor fornecedor, string codigoProduto)
        {
            foreach (Produto produto in fornecedor._produtosFornecedor)
            {
                if (produto.CodigoBarra == codigoProduto)
                {
                    return produto;
                }
            }
            return null;
        }

        //EXIBIR PRODUTO FORNECEDOR POR CÓDIGO
        internal void ExibirProdutoFornecedor(Fornecedor fornecedor, string codigo)
        {
            Produto produto = BuscarProdutoFornecedorPorCodigo(fornecedor, codigo);

            Console.WriteLine($"Código: {produto.CodigoBarra}" + $" - Nome: {produto.Nome}");
            Console.WriteLine($"Valor Compra: {produto.ValorCompra}\n");
        }


        //LISTAR PRODUTOS FORNECEDOR POR CÓDIGO
        internal void ListarProdutosFornecedor()
        {
            Fornecedor fornecedor = new Fornecedor();

            foreach (Produto produto in fornecedor._produtosFornecedor)
            {
                Console.WriteLine($"Código: {produto.CodigoBarra}" + $" - Nome: {produto.Nome}");
                Console.WriteLine($"Valor Compra: {produto.ValorCompra}\n");
            }
        }

        //REMOVER PRODUTO FORNECEDOR POR CÓDIGO
        internal void RemoverProdutoFornecedor(Fornecedor fornecedor, string codigo)
        {
            Produto produto = BuscarProdutoFornecedorPorCodigo(fornecedor, codigo);

            fornecedor._produtosFornecedor.Remove(produto);
        }

        //EDITAR PRODUTO FORNECEDOR POR CÓDIGO
        internal void EditarProdutoFornecedor(Fornecedor fornecedor, string codigo, string nome, decimal valorCompra)
        {
            Produto produto = BuscarProdutoFornecedorPorCodigo(fornecedor, codigo);

            produto.CodigoBarra = codigo;

            produto.Nome = nome;

            produto.ValorCompra = valorCompra;
        }


        //SISTEMA LOJA DE INFORMÁTICA
        //CADASTRAR COMPRA
        //[1]NOTA FISCAL -  [1]COMPRA[...] - [1]CLIENTE
        internal void CadastrarCompra()
        {
            //NOVA COMPRA
            Compra compra = new Compra();

            NotaFiscal notaFiscal = new NotaFiscal();
            notaFiscal.IdNota = NotaFiscal.ProximoId++;

            //DADOS FORNECEDOR
            Console.WriteLine("COMPRAR PRODUTO(S)!\n");
            Console.WriteLine("Informe CNPJ do Fornecedor: ");
            ListarFornecedores();
            Console.Write("\nCNPJ Fornecedor: ");

            Fornecedor fornecedor = BuscarFornecedorPorCNPJ(Console.ReadLine() ?? "");

            string opcao;

            while (fornecedor == null)
            {
                Console.WriteLine("Fornecedor não localizado!");
                Console.WriteLine("1-Tentar novo CNPJ;");
                Console.WriteLine("0-Retornar.");

                opcao = Console.ReadLine() ?? "";

                while (opcao != "1" && opcao != "0")
                {
                    Console.WriteLine("1-Tentar novo CNPJ;");
                    Console.WriteLine("0-Retornar.");
                    opcao = Console.ReadLine() ?? "";
                }

                if (opcao == "0")
                {
                    return;
                }

                Console.Write("\nFornecedor: ");
                fornecedor = BuscarFornecedorPorCNPJ(Console.ReadLine() ?? "");
            }
            compra.CnpjFornecedor = fornecedor.CNPJ;

            compra.NomeFornecedor = fornecedor.Nome;

            compra.TelefoneFornecedor = fornecedor.Telefone;

            string entrada = "";

            while (entrada == "1")
            {
                //CATEGORIA
                Console.WriteLine("Informe Categoria do Produto: ");
                ListarCategoriasProdutos();
                Console.Write("Categoria Produdo: ");

                CategoriaProduto categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");

                while (categoriaProduto == null)
                {
                    Console.WriteLine("Categoria não localizada!");
                    Console.WriteLine("1-Tentar novo nome;");
                    Console.WriteLine("0-Retornar.");

                    opcao = Console.ReadLine() ?? "";

                    while (opcao != "1" && opcao != "0")
                    {
                        Console.WriteLine("1-Tentar novo nome;");
                        Console.WriteLine("0-Retornar.");
                        opcao = Console.ReadLine() ?? "";
                    }

                    if (opcao == "0")
                    {
                        return;
                    }

                    Console.Write("Categoria Produdo: ");
                    categoriaProduto = BuscarCategoriaProdutoPorNome(Console.ReadLine() ?? "");
                }

                /*
                //PRODUTOS
                Console.WriteLine("1-Comprar Produto já cadastrado;");
                Console.WriteLine("2-Comprar novo Produto.");

                opcao = Console.ReadLine();

                while (opcao != "1" && opcao != "2")
                {
                    Console.WriteLine("1-Comprar Produto já cadastrado;");
                    Console.WriteLine("2-Comprar novo Produto.");
                    opcao = Console.ReadLine();
                }

                Console.WriteLine("Inoforme Código do Produtos!\n");
                ListarProdutosFornecedor();
                Console.Write("\nCódigo do Produto: ");

                Produto produto = BuscarProdutoFornecedorPorCodigo(fornecedor, Console.ReadLine());

                if (opcao == "1")
                {
                    while (produto == null)
                    {
                        Console.WriteLine("Produto não localizado!");
                        Console.WriteLine("1-Informar código;");
                        Console.WriteLine("0-Retornar.");

                        opcao = Console.ReadLine();

                        while (opcao != "1" && opcao != "0")
                        {
                            Console.WriteLine("1-Informar código;");
                            Console.WriteLine("0-Retornar.");
                            opcao = Console.ReadLine();
                        }

                        if (opcao == "0")
                        {
                            return;
                        }

                        Console.Write("\nCódigo do Produto: ");
                        produto = BuscarProdutoPorCodigo(categoriaProduto, Console.ReadLine());
                    }
                }

                else if (opcao == "2")
                {
                    Console.WriteLine("Informe Valor de Venda: ");
                    double.TryParse(Console.ReadLine(), out double valorVenda);
                    produto.ValorVenda = valorVenda;

                    categoriaProduto._produtos.Add(produto);
                }

                Console.WriteLine("Quantidade: ");
                int.TryParse(Console.ReadLine(), out int quantidade);

                Produto produtoNota = produto;

                produtoNota.Quantidade = quantidade;

                notaFiscal._produtosNota.Add(produto);

                produto.Quantidade += quantidade;

                notaFiscal.ValorTotal += produto.ValorCompra * quantidade;

                Console.WriteLine("1-Incluir outro Produto;");
                Console.WriteLine("0-Finalizar Compra.");

                while (entrada != "1" && entrada != "0")
                {
                    Console.WriteLine("1-Incluir outro Produto;");
                    Console.WriteLine("0-Finalizar Compra.");
                }

                entrada = Console.ReadLine();
            }

            //FINALIZAR COMPRA
            Console.WriteLine("1-Finalizar Compra;");
            Console.WriteLine("2-Modificar Compra;");
            Console.WriteLine("3-Cancelar Compra.");
            entrada = Console.ReadLine();

            while (entrada != "1" && entrada != "2" && entrada != "3")
            {
                Console.WriteLine("1-Finalizar Compra;");
                Console.WriteLine("2-Modificar Compra;");
                Console.WriteLine("3-Cancelar.");
                entrada = Console.ReadLine();
            }

            if (entrada == "3")
            {
                return;
            }

            else if (entrada == "2")
            {
                foreach (Produto produtoV in notaFiscal._produtosNota)
                {
                    Console.WriteLine($"Código: { }");
                }
            }

            else if (entrada == "1")
            {
                foreach (Produto produtoV in notaFiscal._produtosNota)
                {



                }
            */


            }



            Console.WriteLine("Compra Finalizada com Sucesso!");

            _notaFiscais.Add(notaFiscal);
        }


        //LISTAR COMPRAS CLIENTE


        //BUSCAR COMPRA CLIENTE


        //CONSULTAR COMPRA CLIENTE


        //EXIBIR COMPRA CLIENTE


        //REMOVER COMPRA


        //EDITAR COMPRA



        //SISTEMA DA LOJA DE INFORMÁTICA
        //EMITIR NOTA FISCAL
        //[1]NOTA FISCAL -  [1]COMPRA[...] - [1]CLIENTE



        //ELIMINAR NOTA FISCAL





    }//FIM DA CLASSE SISTEMA DA LOJA
}
