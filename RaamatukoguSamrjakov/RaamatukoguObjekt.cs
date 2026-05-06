using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public abstract class RaamatukoguObjekt : ILaenutatav
    {
        public string Pealkiri { get; set; }
        public int Ilmumisaasta { get; set; }
        protected bool onLaenutatud;

        public RaamatukoguObjekt(string pealkiri, int ilmumisaasta)
        {
            if (string.IsNullOrWhiteSpace(pealkiri))
                throw new ArgumentException("Pealkiri ei tohi olla tühi!");

            if (ilmumisaasta < 0 || ilmumisaasta > DateTime.Now.Year)
                throw new ArgumentException("Vigane ilmumisaasta!");

            Pealkiri = pealkiri;
            Ilmumisaasta = ilmumisaasta;
            onLaenutatud = false;
        }

        public virtual void Laenuta()
        {
            if (onLaenutatud)
            {
                Console.WriteLine("Objekt on juba laenutatud!");
                return;
            }

            onLaenutatud = true;
            Console.WriteLine("Edukalt laenutatud.");
        }

        public virtual void Tagasta()
        {
            if (!onLaenutatud)
            {
                Console.WriteLine("Objekt ei olnud laenutatud.");
                return;
            }

            onLaenutatud = false;
            Console.WriteLine("Edukalt tagastatud.");
        }

        public bool KasLaenutatud()
        {
            return onLaenutatud;
        }

        public virtual void KuvaInfo()
        {
            string staatus = onLaenutatud ? "Laenutatud" : "Saadaval";
            Console.WriteLine($"{Pealkiri} ({Ilmumisaasta}) - {staatus}");
        }
    }
}
