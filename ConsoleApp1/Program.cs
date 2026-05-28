using System;

namespace kalkulatorrabatu;

{
    public interface IRAbat
    {
        double Oblicz(double kwota);
    }

    public class BRakrabatu : IRAbat
    {
        public double Oblicz(double kwota) => kwota;
    }

    public class rabatprocentowy : IRAbat
    {
        public double Oblicz(double kwota) => kwota*0.90;
        }

    public class stalyRabat:IRAbat{
        public double Oblicz(double kwota)
        {
            double wynik = kwota -20;
            return wynik < 0 ? 0 : wynik;
            
        } 
}
    class Program
    {
        static void Main(string[] args)
        {
            double cenawejsciowa = PObierzcene();
            wyswietlwynik();
            int wybor = pobierzwybor();
            IRAbat rabat = wybierzrabat(wybor);
            double cenakoncowa = rabat.Oblicz(cenawejsciowa);
            wyswietlwynik(cenakoncowa);
            
            
        }

        static double PObierzcene()
        {
            while (true)
            {
                Console.Write("podajceneprodukru");
                if (double.TryParse(Console.ReadLine(), out double cena) && cena >= 0)
                    return cena;
                Console.WriteLine("bladpodajpoprawnaliczbedodatnia");
                
                    
                
            }
        }

        static void wyswietlmenu()
        {
            Console.WriteLine("\n wybierzrodzajrabatu");
            Console.WriteLine("1-brakrabatu");
            Console.WriteLine("2-rabat10%");
            Console.WriteLine("3-rabat20zlotych");
        }

        static IRAbat wybierzrabat(int wybor)
        {
            return wybor switch
            {
                1 => new BRakrabatu(),
                2 => new rabatprocentowy(),
                3 => new stalyRabat(),
                _ => new BRakrabatu()
            };
        }

        static int pobierzwybor()
        {
            while (true)
            {
                Console.Write("twojwybor");
                if (int.TryParse(Console.ReadLine(), out int wybor)&& wybor >=1&&wybor<=3)
                    return wybor;
                Console.WriteLine("bladwybierzopce1-3");
            }
        }

        static void wyswietlwynik(double cena)
        {
            Console.WriteLine($"\n cena po zastosowaniu rabatu wynosi {cena:F2}");
             Console.WriteLine("nacisznidowolnyklawiszabyzakonczyc");
             Console.ReadKey();

        }
    }
}