using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diakok_JSON
{
    public class Nev{
        public String keresztnev {  get; set; }
        public String vezeteknek { get; set; }

        public Nev(string keresztnev, string vezeteknek)
        {
            this.keresztnev = keresztnev;
            this.vezeteknek = vezeteknek;
        }
    }
    public class Diak
    {
        /*{
        "név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
        "telefonszám": "+36301234567",
        "emailcím": "anna.nagy@example.com",
        "zsebpénz": 5000,
        "telefonTípus": "android"
    }*/
        public Nev név { get; set; }
        public String telefonszám { get; set; }
        public String emailcím {get;set;}
        public int zsebpénz { get;set;}
        public String telefonTípus { get;set;}

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }
}
