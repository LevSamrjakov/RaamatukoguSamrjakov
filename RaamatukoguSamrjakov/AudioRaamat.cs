using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class AudioRaamat : RaamatukoguObjekt
    {
        public double Kestus { get; set; }

        public AudioRaamat(string pealkiri, int aasta, double kestus)
            : base(pealkiri, aasta)
        {
            Kestus = kestus;
        }

        public override void KuvaInfo()
        {
            Console.WriteLine($"[Audioraamat] {Pealkiri}, {Kestus} h, {Ilmumisaasta} - {(KasLaenutatud() ? "Laenutatud" : "Saadaval")}");
        }
    }
}
