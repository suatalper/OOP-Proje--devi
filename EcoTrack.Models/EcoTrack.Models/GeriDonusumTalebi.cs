using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    public class GeriDonusumTalebi
    {
        private static int _sayac = 0;
        private int Id;

        public int TalepId
        {
            get { return Id; }
        }

        // YENI KONU: Kullanici ve AtikKategorisi nesneleriyle iliski - sana birakildi.


        private float Miktar;

        public float TalepMiktari
        {
            get { return Miktar; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Miktar sifirdan buyuk olmalidir.");
                }
                else
                {
                    Miktar = value;
                }
            }
        }

        private string Birim = string.Empty;

        public string TalepBirimi
        {
            get { return Birim; }
            set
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

        private string Adres = string.Empty;

        public string TalepAdresi
        {
            get { return Adres; }
            set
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

        // YENI KONU: DateTime ile talep tarihi - sana birakildi.


        // YENI KONU: TalepDurumu enum'u ve durum bilgisi - sana birakildi.


        private float Puan;

        public float KazanilanPuan
        {
            get { return Puan; }
        }

        // Bu kurucu simdilik yalnizca daha once kullandigimiz bilgileri aliyor.
        // Nesne iliskilerini, tarihi ve durumu eklediginde kurucuyu da tamamlayacaksin.
        public GeriDonusumTalebi(float miktar, string birim, string adres)
        {
            this.TalepMiktari = miktar;
            this.TalepBirimi = birim;
            this.TalepAdresi = adres;
            Puan = 0f;

            _sayac++;
            Id = _sayac;
        }

        // YENI KONULAR: PuanHesapla, Onayla ve Reddet islemleri - sana birakildi.
        // Baska nesnenin puanekle metodunu cagirma - sana birakildi.

    }
}
