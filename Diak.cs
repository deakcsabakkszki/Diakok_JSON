using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diakok_JSON
{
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
        public String emailcím { get; set; }
        public int zsebpénz { get; set; }
        public String telefonTípus { get; set; }


        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefontípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefontípus;
        }
    }
    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public override string? ToString()
        {
            return vezetéknév + " " + keresztnév;
        }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
    }
}

