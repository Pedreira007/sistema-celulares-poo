using System;

class Program
{
    static void Main(string[] args)
    {
        Celular iphone = new Iphone
        {
            Numero = "99999-0000",
            Marca = "Apple",
            Modelo = "iPhone 14"
        };

        Celular nokia = new Nokia
        {
            Numero = "88888-0000",
            Marca = "Nokia",
            Modelo = "Nokia Tijolão"
        };

        iphone.Ligar();
        iphone.InstalarAplicativo("WhatsApp");

        Console.WriteLine();

        nokia.ReceberLigacao();
        nokia.InstalarAplicativo("Snake");
    }
}
