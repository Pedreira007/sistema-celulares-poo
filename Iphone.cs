using System;

public class Iphone : Celular
{
    public override void InstalarAplicativo(string nomeApp)
    {
        Console.WriteLine($"Instalando {nomeApp} pela App Store");
    }
}
