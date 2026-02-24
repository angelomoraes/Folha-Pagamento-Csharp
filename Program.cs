using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace folhaPagamento
{
    internal class Program
    {
        static void Main(string[] args)
        {

            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

            string resposta;

            do
            {
                Console.Clear();

                Console.WriteLine("---FOLHA DE PAGAMENTO---");

                Console.Write("Digite o Nome: ");
                string nome = Console.ReadLine();

                decimal salarioBruto = 0;

                while (salarioBruto <= 0)
                {
                    Console.Write("Digite o Salário Bruto: ");
                    if (!decimal.TryParse(Console.ReadLine(), out salarioBruto) || salarioBruto <=0)
                    {
                        Console.WriteLine("Erro! O salário deve ser positivo e maior que zero, digite novamente...\n");
                        salarioBruto = 0;
                    }
                }

                Console.WriteLine("\n... processando ... \n");

                decimal descontoINSS = CalculoINSS(salarioBruto);
                decimal descontoIRRF = CalculoIRPF(salarioBruto, descontoINSS);

                decimal salarioLiquido = salarioBruto - descontoINSS - descontoIRRF;

                ViewHolerite(nome, salarioBruto, descontoINSS, descontoIRRF, salarioLiquido);

                Console.Write("\n> Novo cálculo? [S/N]: ");
                resposta = Console.ReadLine().ToUpper();

            } while(resposta == "S");
        }
        
        static decimal CalculoINSS(decimal salarioBruto)
        {
            if (salarioBruto <= 1300.00m)
                return salarioBruto * 0.075m;
            else if (salarioBruto <= 2500.00m)
                return salarioBruto * 0.09m;
            else if (salarioBruto <= 3900.00m)
                return salarioBruto * 0.12m;
            else 
                return salarioBruto * 0.14m;
        }

        static decimal CalculoIRPF(decimal salarioBruto, decimal descontoINSS)
        { 
            decimal baseCalculo = salarioBruto - descontoINSS;
            if (baseCalculo <= 1900.00m)
                return 0.00m;
            else 
                return baseCalculo * 0.075m;
        }

        static void ViewHolerite(string nome, decimal bruto, decimal inss, decimal irrf, decimal liquido)
        {
            Console.WriteLine("===================================");
            Console.WriteLine($"FOLHA: {nome.ToUpper()}");
            Console.WriteLine($"(+) Salário Bruto: {bruto.ToString("C")}");
            Console.WriteLine($"(-) Desconto INSS: {inss.ToString("C")}");
            Console.WriteLine($"(-) Desconto IRRF: {irrf.ToString("C")}");
            Console.WriteLine("===================================");
            Console.WriteLine($"(=) Salário Líquido: {liquido.ToString("C")}");

        }
    }
}
