using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class AtikKategorisi
    {
        #region 1 - Alanlar

        private static int _sayac = 0;
        private int Id;
        private string Ad = string.Empty;
        private string Birim = string.Empty;
        private float BirimBasinaPuan;
        #endregion

        #region 2 - Özellikler (property)

        public int KatagoreiID
        {
            get
            {
                return Id;
            }
        }

        public string isim
        {
            get
            {
                return Ad;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ad alanı boş olamaz");
                }

                Ad = value.Trim();
            }
        }

        public string _Birim
        {
            get
            {
                return Birim;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Birim boş olamaz.");
                }
                else if (value.Trim().ToUpper() == "KG" || value.Trim().ToUpper() == "ADET")
                {
                    Birim = value.Trim().ToLower();
                }
                else
                {
                    throw new ArgumentException("Sadece kg veya adet girilebilir.");
                }
            }
        }

        public float _BirimBaınaPuan
        {
            get
            {
                return BirimBasinaPuan;
            }

            set
            {
                if (!float.IsFinite(value) || value < 0)
                {
                    throw new ArgumentException("Puan geçerli ve sıfır veya daha büyük olmalıdır.");
                }
                else
                {
                    BirimBasinaPuan = value;
                }
            }
        }

        #endregion

        #region 3 - Kurucu metot

        public AtikKategorisi(string isim, string birim, float BirimBasinaPuan)
        {
            this.isim = isim;
            this._Birim = birim;
            this._BirimBaınaPuan = BirimBasinaPuan;
            _sayac++;
            Id = _sayac;
        }

        #endregion
    }
}
