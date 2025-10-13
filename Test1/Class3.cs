using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1
{
    public class knjiznica
    {
        public int br_clanovi {  get; set; }
        public int br_knjiga {  get; set; }
        public string ime_Knjiznice { get; set; }
        public string adresa_Knjiznice { get; set; }
        public List<knjiga> lstKnjiga { get; set; }
        public List<osoba> lstOsoba { get; set; }



        public knjiznica()
        {
            Console.WriteLine("Unesi broj clanova u knjiznici:");
            br_clanovi = int.Parse(Console.ReadLine());
            Console.WriteLine("Unesi broj knjiga u knjiznici:");
            br_knjiga = int.Parse(Console.ReadLine());
            Console.WriteLine("Unesi ime knjiznice:");
            ime_Knjiznice = Console.ReadLine();
            Console.WriteLine("Unesi adresu knjiznice knjiznici:");
            adresa_Knjiznice = Console.ReadLine();
            for(int i = 0; i <br_clanovi; i++)
            {
                osoba o = new osoba();
                lstOsoba.Add(o);
            }
            for (int j = 0; j < br_knjiga; j++)
            {
                knjiga k = new knjiga();
                lstKnjiga.Add(k);
            }


        }
        public void Ukloniti(knjiga n)
        {
            knjiga k = null;
            foreach(knjiga z in lstKnjiga)
            {
             
              if(z.naslov == n.naslov)
                {
                    k = z;
                    break;
                }
            }
            if (k == null)
            {
                Console.WriteLine("Knjiga nije pronadena");
            }
            else
            {
                lstKnjiga.Remove(k);
            }
        }
        public string Najdebljaa()
        {
            knjiga max = lstKnjiga[0];
            foreach (knjiga k in lstKnjiga)
            {
                if(k.br_stranica > max.br_stranica)
                {
                    max = k;
                }
            }
            return max.naslov;
        }
        public double Prosjek()
        {
            int suma = 0;
            foreach(knjiga k in lstKnjiga)
            {
                suma += k.br_stranica;
            }
            return (double)suma / lstKnjiga.Count;
        }
        public void Dostupnost(knjiga n)
        {
            foreach(knjiga k in lstKnjiga)
            {
                if(k.zanr == n.zanr)
                {
                    if(k.dostupnost == 1)
                    {
                        Console.WriteLine("Knjiga je dostupna");
                    }
                    else
                    {
                        Console.WriteLine("Knjiga nije dostupna");
                    }
                }
            }
        }
        
    }
}
