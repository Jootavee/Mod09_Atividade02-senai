namespace Mod09_Atividade02
{
    public class Program
    {
        static void Main(string[] args) 
        {
            bool running = true;

            while(running)
            {
                Console.Clear();
                ExibirCabecalho("Cadastro: PF ou PJ");
                Console.WriteLine("");

                Console.WriteLine("Digite [PF] para Pessoa Física");
                Console.WriteLine("Digite [PJ] para Pessoa Jurídica");
                Console.WriteLine("Digite [S]  para Sair");
                Console.WriteLine("");

                var escolha = Console.ReadLine()?.ToUpper();

                if (escolha == "S") break;

                if (escolha == "PF" || escolha == "PJ")
                {
                    ProcessarCadastro(escolha);
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("\n Valor incorreto! Tente novamente.");
                    Thread.Sleep(1500);
                }
            }
        }

        static void ProcessarCadastro(string tipo)
        {
            Console.Clear();
            ExibirCabecalho($"CADASTRO {tipo}");

            try
            {

                Console.Write("Informe seu Nome: ");
                var nome = Console.ReadLine()!;

                Console.Write(tipo == "PF" ? "Informe seu CPF: " : "Informe seu CNPJ: ");
                var documento = Console.ReadLine()!;

                Console.Write("Informe seu Endereço: ");
                var endereco = Console.ReadLine()!;

                Console.Write("Informe Valor de Compra: ");
                if (!float.TryParse(Console.ReadLine(), out float valorPag))
                {
                    Console.WriteLine("Erro: O valor da compra precisa ser númerico!");
                    return;
                }

                var dadosParaSalvar = "";

                if (tipo == "PF")
                {
                    PessoaFisica pf = new()
                    {
                        Nome = nome,
                        CPF = documento,
                        Endereco = endereco
                    };

                    pf.PagarImposto(valorPag);
                    ExibirDados(pf.Nome, pf.CPF, pf.Endereco, pf.Valor, pf.ValorImposto, pf.Total);

                    // Salvar os dados no arquivo
                    dadosParaSalvar = $"Tipo: PF | Nome: {pf.Nome} | Doc: {pf.CPF} | Total: {pf.Total:C}";
                    SalvarDados(dadosParaSalvar);
                }
                else
                {
                    PessoaJuridica pj = new()
                    {
                        Nome = nome,
                        CNPJ = documento,
                        Endereco = endereco
                    };

                    pj.PagarImposto(valorPag);
                    ExibirDados(pj.Nome, pj.CNPJ, pj.Endereco, pj.Valor, pj.ValorImposto, pj.Total);

                    // Salvar os dados no arquivo
                    dadosParaSalvar = $"Tipo: PJ | Nome: {pj.Nome} | Doc: {pj.CNPJ} | Total: {pj.Total:C}";
                    SalvarDados(dadosParaSalvar);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro inesperado: {ex.Message}");
            }
        }

        static void ExibirCabecalho(string titulo)
        {
            string linha = new string('=', 50);
            Console.WriteLine(linha);
            Console.WriteLine(titulo.PadLeft((50 + titulo.Length) / 2));
            Console.WriteLine(linha);
        }

        static void ExibirDados(string nome, string documento, string endereco, float valorCompra, float valorImposto, float valorTotal)
        {
            Console.Clear();
            ExibirCabecalho("Cadastro concluído:");
            Console.WriteLine($"Nome............: {nome}");
            Console.WriteLine($"Endereço........: {endereco}");
            Console.WriteLine($"Documento.......: {documento}");
            Console.WriteLine($"Valor da Compra.: {valorCompra.ToString("C")}");
            Console.WriteLine($"Valor Imposto...: {valorImposto.ToString("C")}");
            Console.WriteLine($"Valor a Pagar...: {valorTotal.ToString("C")}");
            Console.WriteLine();
        }

        static void SalvarDados(string conteudo)
        {
            string caminho = "cadastros.txt";
            File.AppendAllLines(caminho, new[] { $"{DateTime.Now}: {conteudo}" });
            Console.WriteLine("Dados salvos com sucesso no arquivo!");
        }
    }
}
