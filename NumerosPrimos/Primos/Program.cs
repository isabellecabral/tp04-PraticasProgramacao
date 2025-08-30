using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;


namespace Primos
{
    class Program
    {
        public static void meuMetodo(String id, int z, int final)
        {
            DateTime inicio, fim;
            int k = 0;

            inicio = DateTime.Now;
            for (int i = z; i < final; ++i)
                if (isPrimo(i)) ++k;
            fim = DateTime.Now;
            Console.WriteLine(id + "Acabou!!");
            Console.WriteLine("Foram encontrados " + k + " numeros primos.");
            Console.WriteLine("Começou em: " + inicio);
            Console.WriteLine("Terminou em: " + fim);

            Console.WriteLine("Tempo = " + (fim - inicio));
        }

      

        public static bool isPrimo(int x)
        {
            int f = x/2 + 1;
            for (int i=2;i<f;++i)
                if (x%i == 0) return false;
            return true;
        }

        static void Main(string[] args)
        {

            Thread mythread;
            Thread mythread2;


            mythread = new Thread(() => meuMetodo("t1", 1,700000));
            mythread2 = new Thread(() => meuMetodo("t2",700000, 1000000));

            mythread.Start();
            mythread2.Start();



            Console.ReadKey();
        }

    }
}
