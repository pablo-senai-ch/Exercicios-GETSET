///////// 1 ///////
 using API;
// Aluno aluno = new Aluno();

// aluno.Nome = "João";
// aluno.Matricula = "2026001";
// aluno.Nota = 8;

// Console.WriteLine(aluno.Nome);
// Console.WriteLine(aluno.Matricula);
// Console.WriteLine(aluno.Nota);

///// 2 ///
using exercícios_getset;

// Produto produto = new Produto();

// produto.Nome = "Maçã";
// produto.Preco = 2.99;
// produto.Quantidade = 2;

// Console.WriteLine(produto.Nome);
// Console.WriteLine(produto.Preco);
// Console.WriteLine(produto.Quantidade);

///////// 3 ////////
// Livro livro = new Livro();
// livro.Titulo = "Poltergeist";
// livro.Autor = "James Kahn";
// livro.NumeroPaginas = 272;

// Console.WriteLine(livro.Autor);
// Console.WriteLine(livro.Titulo);
// Console.WriteLine(livro.NumeroPaginas);


/////////// 4 /////////
/// using exercicios_getset;

// ContaBancaria conta = new ContaBancaria();

// conta.NumeroConta = "12345";

// conta.Depositar(1000);
// conta.Sacar(250);

// Console.WriteLine($"Conta: {conta.NumeroConta}");
// Console.WriteLine($"Saldo: R$ {conta.Saldo}");

////////// 5 ///////
// Carro carro = new Carro();

// carro.Marca = "Ford";
// carro.Modelo = "Mustang";
// carro.Ano = 2020;

// Console.WriteLine(carro.Marca);
// Console.WriteLine(carro.Modelo);
// Console.WriteLine(carro.Ano);

////////// 6 ////////
Pessoa pessoa = new Pessoa();

pessoa.Idade = 20;


/////////// 7 /////////////
Retangulo retangulo = new Retangulo();

retangulo.Base = 5;
retangulo.Altura = 3;

Console.WriteLine($"Base: {retangulo.Base}");
Console.WriteLine($"Altura: {retangulo.Altura}");
Console.WriteLine($"Área: {retangulo.CalcularArea()}");

/////// 8 ////
Funcionario funcionario = new Funcionario();

funcionario.Nome = "João";

funcionario.Salario = 3000;
Console.WriteLine(funcionario.Salario);

funcionario.Salario = 4000;
Console.WriteLine(funcionario.Salario);

funcionario.Salario = 2500; 
Console.WriteLine(funcionario.Salario);

/////// 9 //////
Circulo circulo = new Circulo();

circulo.Raio = 5;

Console.WriteLine($"Raio: {circulo.Raio}");
Console.WriteLine($"Diâmetro: {circulo.Diametro}");
Console.WriteLine($"Área: {circulo.Area}");

////////// 10 //////////
Data data = new Data();

data.Ano = 2024;
data.Mes = 2;
data.Dia = 29; 

Console.WriteLine($"{data.Dia}/{data.Mes}/{data.Ano}");

/////// 11 /////////
Temperatura temperatura = new Temperatura();

temperatura.SetCelsius(25);

Console.WriteLine($"Celsius: {temperatura.GetCelsius()}");
Console.WriteLine($"Fahrenheit: {temperatura.GetFahrenheit()}");

///////// 12 //////
 Voo voo = new Voo();

voo.NumeroVoo = "LA123";
voo.Destino = "São Paulo";
voo.Origem = "Porto Alegre";

Console.WriteLine($"Voo: {voo.NumeroVoo}");
Console.WriteLine($"Origem: {voo.Origem}");
Console.WriteLine($"Destino: {voo.Destino}");

///////// 13 /////////
Paciente paciente = new Paciente();

paciente.Nome = "Maria";
paciente.Peso = 65.5;

Console.WriteLine($"Nome: {paciente.Nome}");
Console.WriteLine($"Peso: {paciente.Peso}");

////// 14 //////
Triangulo triangulo = new Triangulo();

triangulo.LadoA = 3;
triangulo.LadoB = 4;
triangulo.LadoC = 5;

Console.WriteLine(triangulo.LadoA);
Console.WriteLine(triangulo.LadoB);
Console.WriteLine(triangulo.LadoC);

////////// 15 /////////
 Imovel imovel = new Imovel();

imovel.SetEndereco("Rua das Flores, 123");
imovel.SetValor(200000);

Console.WriteLine($"Endereço: {imovel.GetEndereco()}");
Console.WriteLine($"Valor: R$ {imovel.GetValor()}");

imovel.AplicarDesconto(10);

Console.WriteLine($"Valor com desconto: R$ {imovel.GetValor()}");

////// 16 ////
Agenda agenda = new Agenda();

agenda.Contato.Nome = "Maria";
agenda.Contato.Telefone = "99999-9999";

Console.WriteLine($"Nome: {agenda.Contato.Nome}");
Console.WriteLine($"Telefone: {agenda.Contato.Telefone}");



////////// 17 ////////
Empresa empresa = new Empresa();
empresa.Nome = "Tech Ltda";

Funcionario f1 = new Funcionario();
f1.Nome = "João";
f1.Salario = 3000;

Funcionario f2 = new Funcionario();
f2.Nome = "Maria";
f2.Salario = 4500;

empresa.AdicionarFuncionario(f1);
empresa.AdicionarFuncionario(f2);

Console.WriteLine($"Empresa: {empresa.Nome}");
Console.WriteLine($"Folha de pagamento: R$ {empresa.FolhaPagamento}");