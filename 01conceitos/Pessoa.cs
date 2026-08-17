class Pessoa
{
    public string? Nome;//no c# atributo é com letra maiuscula, a ? serve quando não declaro o valor do atributo
    public int Idade;

    public void Apresentacao()
    {
        Console.WriteLine($"Oi eu sou o {Nome} e tenho {Idade}");
    }

    public string VerificarIdade()
    {
        return Idade >= 18 ? "Maior de idade" : "Menos de idade"; 
    }
}