// Meu Cartão de Apresentação:
// Nome, idade, profissão, cidade natal

var nome = "Larissa Victoria";
int idade = 25;
var profissao = "Desenvolvedora";
var cidadeNatal = "Rio de Janeiro";

ExibirCartaoApresentacao();
//Exibir informações
void ExibirCartaoApresentacao()
{
    Console.WriteLine("====================================\n");
    Console.WriteLine("**** Meu Cartão de Apresentação ****\n");
    Console.WriteLine($"Nome: {nome}");
    Console.WriteLine($"Idade: {idade}");
    Console.WriteLine($"Profissão: {profissao}");
    Console.WriteLine($"Cidade Natal: {cidadeNatal}");
    Console.WriteLine("\n====================================\n");
}

void ExibirInformacoesDeProduto(
    string nomeProduto,
    decimal preco,
    int quantidade)
{
    Console.WriteLine("====================================\n");
    Console.WriteLine("************* Produto **************\n");
    Console.WriteLine($"Produto: {nomeProduto}");
    Console.WriteLine($"Preço: {preco}");
    Console.WriteLine($"Quantidade: {quantidade}");
    Console.WriteLine("\n====================================\n");
}
 ExibirInformacoesDeProduto("Teclado", 299, 5);

void EmpresaEFuncionario(
    string nomeEmpresa,
    string nomeFuncionario,
    double salario ,
    bool ativo)
{
Console.WriteLine("====================================\n");
Console.WriteLine("**** Empresa e Funcionario ****\n");
Console.WriteLine($"Empresa: {nomeEmpresa}");
Console.WriteLine($"Funcionário: {nomeFuncionario}");
Console.WriteLine($"Salário:R$ {salario}");
Console.WriteLine($"Ativo: {ativo}");
Console.WriteLine("\n====================================\n");
}
EmpresaEFuncionario(
    nomeEmpresa: "Tech Solutions",
    nomeFuncionario: "Maria",
    salario: 3500 ,
    ativo: true);
EmpresaEFuncionario(
    nomeEmpresa: "Tech Solutions",
    nomeFuncionario: "João",
    salario: 2500,
    ativo: true);

