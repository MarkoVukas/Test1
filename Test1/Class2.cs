using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1
{
    public class knjiga
    {
        public string naslov {  get; set; }
        public string autor { get; set; }
        public string zanr { get; set; }
        public int godina_izdanja { get; set; }
        public int br_stranica  { get; set; }
        public int dostupnost {  get; set; }


        public knjiga()
        {
            Console.WriteLine("Unesi naslov knjige: ");
            naslov = Console.ReadLine();
            Console.WriteLine("Unesi autora knjige: ");
            autor = Console.ReadLine();
            Console.WriteLine("Unesi znar knjige: ");
            zanr = Console.ReadLine();
            Console.WriteLine("Unesi godinu izdanja  knjige: ");
            int.Parse(Console.ReadLine());
            Console.WriteLine("Unesi broj stranica knjige knjige: ");
            int.Parse(Console.ReadLine());
            Console.WriteLine("Unesi dostupnost knjige: ");
            int.Parse(Console.ReadLine());
        }
    }
}
