using System;

public abstract class Celular
{
    public string Numero { get; set; }
    public string Modelo { get; set; }
    public string Marca { get; set; }

    public void Ligar()
    {
        Console.WriteLine("Ligando...");
    }

    public void ReceberLigacao()
    {
        Console.WriteLine("Recebendo ligação...");
    }

    public abstract void InstalarAplicativo(string nomeApp);
}
