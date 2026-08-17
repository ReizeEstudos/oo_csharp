Pessoa pessoa = new Pessoa();

pessoa.Nome = "Dyhego";
pessoa.Idade = 35;

//pessoa.Apresentacao();

Pessoa pessoa2 = new();
pessoa2.Nome = "Jailson";
//pessoa2.Apresentacao();

Pessoa pessoa3 = new()
{
    Nome = "Paulo Guina",
    Idade = 45
};

string retorno = pessoa3.VerificarIdade();
Console.WriteLine(retorno);