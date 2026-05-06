using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class Film : RaamatukoguObjekt
    {
        public int Kestus { get; set; }

        public Film(string pealkiri, int aasta, int kestus)
            : base(pealkiri, aasta)
        {
            Kestus = kestus;
        }

        public override void KuvaInfo()
        {
            Console.WriteLine($"[Film] {Pealkiri}, {Kestus} min, {Ilmumisaasta} - {(KasLaenutatud() ? "Laenutatud" : "Saadaval")}");
        }
    }
}
