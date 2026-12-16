using ByteBankIO;
using System.Text;

partial class Program
{
    static void Main(string[] args)
    {

        UsarStreamDeEntrada();

        Console.ReadLine();

        //var caminhoNovoArquivo = "TestaEscrita.txt";
        //using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
        //using (var escritor = new StreamWriter(fluxoDeArquivo))
        //{
        //    escritor.WriteLine(true);
        //    escritor.WriteLine(false);
        //    escritor.WriteLine(454545454);
        //}
        //Console.WriteLine("Aplicação finalizada.");

        //Console.ReadLine();

        //var enderecoDoArquivo = "contas.txt";
        //using(var fluxoDoArquivo = new FileStream(enderecoDoArquivo, FileMode.Open))
        //{
        //    var leitor = new StreamReader(fluxoDoArquivo);
        //    while (!leitor.EndOfStream)
        //    {
        //        var linha = leitor.ReadLine();
        //        var contaCorrente = ConverterStringParaContaCorrente(linha);

        //        var msg = $"{contaCorrente.Titular.Nome} : Conta {contaCorrente.Numero} Agência {contaCorrente.Agencia} Saldo {contaCorrente.Saldo} Titular {contaCorrente.Titular.Nome}";
        //        Console.WriteLine(msg);
        //    }
        //    leitor.Close();
        //}
        //Console.ReadLine();
    }

    //static ContaCorrente ConverterStringParaContaCorrente(string linha)
    //{
    //    // 375,4644,2483.13,Jonetan
    //    var campos = linha.Split(',');

    //    var agencia = campos[0];
    //    var numero = campos[1];
    //    var saldo = campos[2].Replace('.', ',');
    //    var nomeTitular = campos[3];

    //    var agenciaComInt = int.Parse(agencia);
    //    var numeroComInt = int.Parse(numero);
    //    var saldoComDouble = double.Parse(saldo);

    //    var titular = new Cliente();
    //    titular.Nome = nomeTitular;

    //    var resultado = new ContaCorrente(agenciaComInt, numeroComInt);
    //    resultado.Depositar(saldoComDouble);
    //    resultado.Titular = titular;
         
    //    return resultado;
    //}

}