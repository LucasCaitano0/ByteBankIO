using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

partial class Program
{
    static void EscritaBinaria()
    {
        using (var fs = new FileStream("contaCorrente.txt", FileMode.Create))
        using (var escritor = new BinaryWriter(fs))
        {
            escritor.Write(456); // Número da conta
            escritor.Write(8745); // Agência
            escritor.Write(4782.40); // Saldo
            escritor.Write("Pedro Silva"); // Titular
        }
    }
}
