using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Nokia nokia = new Nokia("11999999999", "Nokia 3310", "1234567890", 32);
Iphone iphone = new Iphone("11988888888", "iPhone 13", "0987654321", 128);

Console.WriteLine("Testando Nokia:");
nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("Snake");

Console.WriteLine();

Console.WriteLine("Testando iPhone:");
iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");