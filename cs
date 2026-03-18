using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static Queue<string> novbe = new Queue<string>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n1. Istifadeci elave et");
            Console.WriteLine("2. Xidmet goster");
            Console.WriteLine("3. Novbeye bax");
            Console.WriteLine("4. Cixis");
            Console.Write("Seciminizi edin: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    IstifadeciElaveEt();
                    break;
                case "2":
                    XidmetGoster();
                    break;
                case "3":
                    NovbeyeBax();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Yanlis secim!");
                    break;
            }
        }
    }

    static void IstifadeciElaveEt()
    {
        Console.Write("Istifadeci adini daxil edin: ");
        string ad = Console.ReadLine();

        novbe.Enqueue(ad);
        Console.WriteLine($"{ad} novbeye elave olundu.");
    }

    static void XidmetGoster()
    {
        if (novbe.Count == 0)
        {
            Console.WriteLine("Novbede hec kim yoxdur!");
            return;
        }

        string cari = novbe.Dequeue();
        Console.WriteLine($"{cari} xidmet alir...");

    
        Thread.Sleep(2000);

        Console.WriteLine($"{cari} xidmeti bitirdi ve sistemden cixdi.");
    }

    static void NovbeyeBax()
    {
        if (novbe.Count == 0)
        {
            Console.WriteLine("Novbe bosdur.");
            return;
        }

        Console.WriteLine("Novbedeki istifadeciler:");
        foreach (var istifadeci in novbe)
        {
            Console.WriteLine(istifadeci);
        }
    }
}
