using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class TalepRaporu : Rapor
    {
        public override string BaslikGetir()
        {
            return "Geri dönüşüm talepleri";
        }
    }
}
