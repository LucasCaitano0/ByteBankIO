using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

partial class Program
{
    static void UsarStreamDeEntrada()
    {
        using (var fluxoDeEntrada = Console.OpenStandardInput())
        using (var fs = new FileStream("entradaConsole.txt", FileMode.Create))
        {
            var buffer = new byte[1024];

           
            while (true)
            {
                var byteslidos = fluxoDeEntrada.Read(buffer, 0, 1024);
                fs.Write(buffer, 0, byteslidos);
                fs.Flush(); // Força a escrita do buffer para o arquivo
                Console.WriteLine($"Bytes lidos: {byteslidos}");
            }
            
        }
    }
}
