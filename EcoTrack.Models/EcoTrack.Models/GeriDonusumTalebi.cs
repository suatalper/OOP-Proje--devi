using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class GeriDonusumTalebi : IDegerlendirilebilir
    {
        #region 1 - Alanlar

        private static int _sayac = 0;
        private int Id;
        private Kullanici _kullanici;
        private AtikKategorisi _kategori;
        private float Miktar;
        private string Birim = string.Empty;
        private string Adres = string.Empty;
        private DateTime _talepTarihi;
        private TalepDurumu _TalepDurumu;
        private float Puan;
        #endregion

        #region 2 - Özellikler (property)

        public int TalepId
        {
            get
            {
                return Id;
            }
        }

        public Kullanici TalepSahibi
        {
            get
            {
                return _kullanici;
            }
        }

        public AtikKategorisi TalepAtikKategorisi
        {
            get
            {
                return _kategori;
            }
        }

        public float TalepMiktari
        {
            get
            {
                return Miktar;
            }

            private set
            {
                if (!float.IsFinite(value) || value <= 0)
                {
                    throw new ArgumentException("Miktar sifirdan buyuk olmalidir.");
                }
                else
                {
                    Miktar = value;
                }
            }
        }

        public string TalepBirimi
        {
            get
            {
                return Birim;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Birim bos olamaz.");
                }
                else if (value.Trim().ToUpper() == "KG" || value.Trim().ToUpper() == "ADET")
                {
                    Birim = value.Trim().ToLower();
                }
                else
                {
                    throw new ArgumentException("Birim kg veya adet olmalidir.");
                }
            }
        }

        public string TalepAdresi
        {
            get
            {
                return Adres;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Adres bos olamaz.");
                }
                else
                {
                    Adres = value.Trim();
                }
            }
        }

        public DateTime TalepTarihi
        {
            get
            {
                return _talepTarihi;
            }

            private set
            {
                if (value > DateTime.Now)
                {
                    throw new ArgumentException("Talep tarihi bugunden buyuk olamaz.");
                }
                else
                {
                    _talepTarihi = value;
                }
            }
        }

        public TalepDurumu _TalepDurunu
        {
            get
            {
                return _TalepDurumu;
            }

            private set
            {
                _TalepDurumu = value;
            }
        }

        public float KazanilanPuan
        {
            get
            {
                return Puan;
            }
        }

        public string TalepAlimZamani { get; }
        public string TalepNotu { get; }

        #endregion

        #region 3 - Kurucu metot

        public GeriDonusumTalebi(Kullanici kullanici, AtikKategorisi atikKategorisi, float miktar, string birim, string adres, string alimZamani = "", string not = "")
        {
            if (kullanici == null)
            {
                throw new ArgumentException("Kullanıcı nesnesi boş olamaz.");
            }

            if (atikKategorisi == null)
            {
                throw new ArgumentException("Kategori nesnesi boş olamaz.");
            }

            _kullanici = kullanici;
            _kategori = atikKategorisi;
            this.TalepMiktari = miktar;
            this.TalepBirimi = birim;
            this.TalepAdresi = adres;
            TalepAlimZamani = alimZamani.Trim();
            TalepNotu = not.Trim();
            if (TalepBirimi != atikKategorisi._Birim)
            {
                throw new ArgumentException("Talebin birimi kategori birimiyle aynı olmalıdır.");
            }

            if (TalepBirimi == "adet" && miktar % 1 != 0)
            {
                throw new ArgumentException("Adet birimindeki miktar tam sayı olmalıdır.");
            }

            puanHesapla();
            this.TalepTarihi = DateTime.Now;
            this._TalepDurumu = TalepDurumu.Beklemede;
            Puan = 0f;
            _sayac++;
            Id = _sayac;
        }

        #endregion

        #region 4 - Metotlar

        public float puanHesapla()
        {
            float hesaplananPuan = TalepMiktari * TalepAtikKategorisi._BirimBaınaPuan;
            if (!float.IsFinite(hesaplananPuan))
            {
                throw new ArgumentException("Miktar veya birim puanı çok büyük.");
            }

            return hesaplananPuan;
        }

        public void Onayla()
        {
            if (_TalepDurumu != TalepDurumu.Beklemede)
            {
                throw new InvalidOperationException("Yalnızca bekleyen talepler onaylanabilir.");
            }

            float kazanilanPuan = puanHesapla();
            if (kazanilanPuan > 0)
            {
                TalepSahibi.puanekle(kazanilanPuan);
            }

            Puan = kazanilanPuan;
            _TalepDurunu = TalepDurumu.Onaylandi;
        }

        public void Reddet()
        {
            if (_TalepDurumu != TalepDurumu.Beklemede)
            {
                throw new InvalidOperationException("Yalnızca bekleyen talepler reddedilebilir.");
            }

            _TalepDurunu = TalepDurumu.Reddedildi;
        }

        #endregion

        #region 5 - Durum seçenekleri (enum)

        public enum TalepDurumu
        {
            Beklemede,
            Onaylandi,
            Reddedildi
        }

        #endregion
    }
}
