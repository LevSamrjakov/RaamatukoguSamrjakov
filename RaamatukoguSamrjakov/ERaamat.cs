using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class ERaamat : RaamatukoguObjekt
    {
        public double FailiSuurus { get; set; }

        public ERaamat(string pealkiri, int aasta, double suurus)
            : base(pealkiri, aasta)
        {
            FailiSuurus = suurus;
        }

        public override void KuvaInfo()
        {
            Console.WriteLine($"[E-raamat] {Pealkiri}, {FailiSuurus} MB, {Ilmumisaasta} - {(KasLaenutatud() ? "Laenutatud" : "Saadaval")}");
        }
    }
}
