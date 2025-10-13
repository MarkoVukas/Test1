namespace Test1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<knjiznica> lstKnjiznica = new List<knjiznica>();
            Console.Write("Unesi broj knjiznica: ");
            int br_knjiznica = int.Parse(Console.ReadLine());
            for(int i = 0; i < br_knjiznica; i++)
            {
                knjiznica n = new knjiznica();
                lstKnjiznica.Add(n);
            }
            foreach(knjiznica n in lstKnjiznica)
            {
                Console.WriteLine("Broj knjiga: {0}, broj clanova: {1}", n.br_knjiga, n.br_clanovi);    
            }
            knjiznica knjiznica1= new knjiznica();
            knjiznica knjiznica2= new knjiznica();
            knjiznica1.Najdebljaa();
            knjiznica2.Najdebljaa();
            knjiga k = new knjiga();
            knjiznica1.Dostupnost(k);
            knjiznica1.Ukloniti(k);
            knjiznica1.Prosjek();
            knjiznica2.Dostupnost(k);
            foreach(knjiznica n in lstKnjiznica)
            {
                n.Dostupnost(k);
            }
            

            Console.ReadKey();
        }
    }
}
