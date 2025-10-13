using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1
{
    public class osoba
    {
        public string ime {  get; set; } 
        public string prezime { get; set; }
        public int kontaktBroj { get; set; }
        public int clanska_iskaznica {  get; set; } 

       
        public osoba()
        {
            Console.WriteLine("Unesite ime osobe:");
            ime = Console.ReadLine();
            Console.WriteLine("Unesite prezime osobe:");
            prezime = Console.ReadLine();
            Console.WriteLine("Unesite kontakbroj: ");
            int.Parse(Console.ReadLine());
            Console.WriteLine("Unesite clansku_iskaznicu:");
            int.Parse(Console.ReadLine()) ;

        }
    }

   
}

