using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class Raamat : RaamatukoguObjekt
    {
        public string Autor { get; set; }

        public Raamat(string pealkiri, int aasta, string autor)
            : base(pealkiri, aasta)
        {
            Autor = autor;
        }

        public override void KuvaInfo()
        {
            Console.WriteLine($"[Raamat] {Pealkiri}, Autor: {Autor}, {Ilmumisaasta} - {(KasLaenutatud() ? "Laenutatud" : "Saadaval")}");
        }
    }
}
