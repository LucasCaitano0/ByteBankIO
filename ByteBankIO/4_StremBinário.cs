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

    static void LeituraBinaria()
    {
        using (var fs = new FileStream("contaCorrente.txt", FileMode.Open))
        using (var leitor = new BinaryReader(fs))
        {
            var numero = leitor.ReadInt32();
            var agencia = leitor.ReadInt32();
            var saldo = leitor.ReadDouble();
            var titular = leitor.ReadString();
            Console.WriteLine($"Número: {numero}");
            Console.WriteLine($"Agência: {agencia}");
            Console.WriteLine($"Saldo: {saldo}");
            Console.WriteLine($"Titular: {titular}");
        }
    }
}
