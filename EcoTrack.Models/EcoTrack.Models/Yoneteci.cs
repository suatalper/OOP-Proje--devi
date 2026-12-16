using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public sealed class Yoneteci : Kullanici
    {
        public Yoneteci(string ad, string soyad, string eposta, string sifre) : base(ad, soyad, eposta, sifre)
        {
            KullanciRolu = "Yonetici";
        }

        public void TalepOnayla(IDegerlendirilebilir talep)
        {
            if (talep == null)
            {
                throw new ArgumentNullException(nameof(talep));
            }

            talep.Onayla();
        }

        public void TalepReddet(IDegerlendirilebilir talep)
        {
            if (talep == null)
            {
                throw new ArgumentNullException(nameof(talep));
            }

            talep.Reddet();
        }

        public string AdSoyadGetir() { 
           return TamAdGetir();
        }
        
        public override string KendiniTanit()
        {
            return $"Ben {AdSoyadGetir()}, bir yöneticiyim.";
        }
    }
}
