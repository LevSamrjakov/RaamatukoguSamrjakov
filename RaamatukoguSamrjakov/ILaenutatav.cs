using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public interface ILaenutatav
    {
        public void Laenuta();
        public void Tagasta();
        public bool KasLaenutatud();
    }
}
