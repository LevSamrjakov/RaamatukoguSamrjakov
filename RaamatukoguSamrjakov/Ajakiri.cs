using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class Ajakiri : RaamatukoguObjekt
    {
        public int Number { get; set; }

        public Ajakiri(string pealkiri, int aasta, int number)
            : base(pealkiri, aasta)
        {
            Number = number;
        }

        public override void KuvaInfo()
        {
            Console.WriteLine($"[Ajakiri] {Pealkiri}, Nr: {Number}, {Ilmumisaasta} - {(KasLaenutatud() ? "Laenutatud" : "Saadaval")}");
        }
    }
}
