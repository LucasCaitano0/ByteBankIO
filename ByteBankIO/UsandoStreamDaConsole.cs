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
        {
            var buffer = new byte[1024];

            var byteslidos = fluxoDeEntrada.Read(buffer, 0, 1024);

            Console.WriteLine($"Bytes lidos: {byteslidos}");
        }
    }
}
