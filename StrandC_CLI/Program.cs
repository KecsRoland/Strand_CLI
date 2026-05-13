namespace StrandC_CLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Furdo> Strandok = new List<Furdo>();
            string[] adatok = File.ReadAllLines("strandadatok.txt");

            for (int i = 1; i < adatok.Length; i++)
            {
                Strandok.Add(new Furdo(adatok[i]));
            }

            //7. feladat 
            Console.WriteLine($"Fürdők száma: {Strandok.Count()}");
            //8.feldat
            double atlag = Strandok.Average(f => f.Ar);
            Console.WriteLine($"Átlagos ár: {atlag:F1}");
            //9.feladat
            Furdo leghidegebb = Strandok.MinBy(h => h.Vizhofok);
            Console.WriteLine($"Leghidegebb fürdő: {leghidegebb.Nev}");
            //10.feldat
            Console.WriteLine("Adja meg a fürdő nevét:");
            string fnev = Console.ReadLine();

            Furdo bekert = Strandok.FirstOrDefault(n => n.Nev == fnev);
             
            Console.WriteLine($"Települes:{bekert.Telepules()} IRSZ:{bekert.IRSZ()}");
        }
    }
}
