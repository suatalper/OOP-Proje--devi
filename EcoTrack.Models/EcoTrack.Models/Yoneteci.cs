using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class Yoneteci : Kullanici
    {
        public Yoneteci(string ad, string soyad, string eposta, string sifre) : base(ad, soyad, eposta, sifre)
        {
            KullanciRolu = "Yonetici";
        }

        public void TalepOnayla(GeriDonusumTalebi talep)
        {
            if (talep == null)
            {
                throw new ArgumentNullException(nameof(talep));
            }

            talep.Onayla();
        }

        public void TalepReddet(GeriDonusumTalebi talep)
        {
            if (talep == null)
            {
                throw new ArgumentNullException(nameof(talep));
            }

            talep.Reddet();
        }
    }
}
