using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class AtikKategorisi
    {
        private static int _sayac = 0;
        private int Id;

        public int KatagoreiID
        {
            get { return Id; }
        }
        private string Ad;

        public string isim { 
            get { return Ad; }
            set {
                if (Ad != value) { 
                    Ad = value.Trim();
                }
                else
                {
                    throw new ArgumentException("Ad alanı boş olamaz");
                }
            }
        }
        private string Birim;

        public string _Birim {
            get { return Birim; }
            set { 
                if (value.ToUpper() == "KG" || value.ToUpper() == "ADET") {
                    Birim = value;
                }
                else
                {
                    throw new ArgumentException("Sadece Kg veya Adet Girilebilri");
                }
            }                
        }
        private float BirimBasinaPuan;
        public float _BirimBaınaPuan {
            get { return BirimBasinaPuan; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Puan Negatif Olamaz");
                }
                else
                {
                    BirimBasinaPuan = value;
                }
            }
        }

        public AtikKategorisi(string isim , string birim ,float BirimBasinaPuan)
        {
            this.isim = isim.Trim();
            this._Birim = birim;
            this._BirimBaınaPuan = BirimBasinaPuan;

            _sayac++;
            Id = _sayac;
        }
    }
}
