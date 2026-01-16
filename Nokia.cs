using System;

public class Nokia : Celular
{
    public override void InstalarAplicativo(string nomeApp)
    {
        Console.WriteLine($"Instalando {nomeApp} pela Nokia Store");
    }
}
