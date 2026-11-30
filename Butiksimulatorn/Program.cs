using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;

namespace Butiksimulatorn
{
    public class Program
    {

        public static void Main(string[] args)
        {
            int l = 1;
            float kassa = 1000.0f;
            List<Produkt> lager = new List<Produkt>();
            Produkt Äpple = new Produkt("Äpple", 2.5f, 5.0f, 20);
            lager.Add(Äpple);
            Produkt Mjölk = new Produkt("Mjölk", 10.0f, 15.0f, 10);
            lager.Add(Mjölk);
            Produkt Bröd = new Produkt("Bröd", 15.0f, 25.0f, 5);
            lager.Add(Bröd);

            bool korProgram = true;

            while (korProgram == true)
            {

                
                Console.WriteLine("--- BUTIKSSIMULATOR ---");
                Console.WriteLine("Kassa: " + kassa + " kr");
                Console.WriteLine("1. Visa produkter i lager");
                Console.WriteLine("2. Sälj produkt till kund");
                Console.WriteLine("3. Köp in produkt till lager");
                Console.WriteLine("4. Avsluta");
                Console.WriteLine("Välj ett alternativ: ");

                string svar = Console.ReadLine();
                int produktIndex = 0;
                switch (svar)
                {
                    case ("1"):
                        Console.WriteLine("--- PRODUKTER I LAGER ---");
                        l = 1; foreach (Produkt i in lager)
                        {
                            Console.WriteLine($"[{l++}] {i.Namn} Antal i lager {i.Antal} sälj pris {i.SaljPris}");
                        }
                        break;

                    case ("2"):

                        Produkt valdProdukt = new Produkt("", 0f, 0f, 0);

                        Console.WriteLine("Vilken produkt vill du sälja? Ange siffra:");
                        l = 1;
                        foreach (Produkt i in lager)
                        {

                            Console.WriteLine($"[{l++}] {i.Namn} Antal i lager {i.Antal} sälj pris {i.SaljPris}");
                        }
                        produktIndex = 0;
                        produktIndex =int.Parse(Console.ReadLine())-1;
                        if (produktIndex >= 0 && produktIndex < lager[produktIndex].Antal)
                        {
                            valdProdukt = lager[produktIndex];

                            Console.WriteLine("Hur många " + valdProdukt.Namn + " vill du sälja?");
                            int antalAttSalja = int.Parse(Console.ReadLine());
                            if (antalAttSalja > 0 && antalAttSalja <= valdProdukt.Antal)
                            {
                                float intakt = valdProdukt.SaljPris * antalAttSalja;
                                valdProdukt.Antal -= antalAttSalja;
                                kassa += intakt;
                                Console.WriteLine("Sålde " + antalAttSalja + " st " + valdProdukt.Namn + " för " + intakt + " kr.");
                            }
                            else if (antalAttSalja > valdProdukt.Antal)
                            {
                                Console.WriteLine("Det finns inte tillräckligt många i lager (eller ogiltigt antal).");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Felaktigt produktnummer.");
                        }
                        break;
                    case ("3"):
                        Console.WriteLine("Vilken produkt vill du köpa in? Ange siffra:");
                        l = 1; foreach (Produkt i in lager)
                        {
                            Console.WriteLine($"[{l++}] {i.Namn} Antal i lager {i.Antal} sälj pris {i.KopPris}");
                        }

                        produktIndex = int.Parse(Console.ReadLine())-1;

                        if (produktIndex >= 0 && produktIndex < lager[produktIndex].Antal)
                        {
                            valdProdukt = lager[produktIndex];

                            Console.WriteLine("Hur många " + valdProdukt.Namn + " vill du köpa in?");
                            int antalAttKopa = int.Parse(Console.ReadLine());
                            if (antalAttKopa > 0)
                            {
                                float kostnad = valdProdukt.KopPris * antalAttKopa;
                                if (kostnad <= kassa)
                                {
                                    valdProdukt.Antal += antalAttKopa;
                                    kassa -= kostnad;
                                    Console.WriteLine("Köpte in " + antalAttKopa + " st " + valdProdukt.Namn + " för " + kostnad + " kr.");
                                }
                                else
                                {
                                    Console.WriteLine("Du har inte råd! Det kostar " + kostnad + " kr men du har bara " + kassa + " kr.");
                                }
                            }
                            else { Console.WriteLine("Antalet måste vara minst 1."); }
                        }
                        else
                        {
                            Console.WriteLine("Felaktigt produktnummer.");
                        }
                        break;
                    case ("4"):
                        korProgram = false;
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;

                }


                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
           
        }
    }
}
        class Produkt
        {
            public string Namn;
            public float KopPris;
            public float SaljPris;
            public int Antal;
            public Produkt(string namn, float kopPris, float saljPris, int antal)
            {
                Namn = namn;
                KopPris = kopPris;
                SaljPris = saljPris;
                Antal = antal;
            }
        }
   


