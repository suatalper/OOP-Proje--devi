using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace EcoTrack.Models
{
    public class Kullanici
    {
        private int Id;

        private static int _sonid = 0 ;
        
        public int KullancıID
        {
            get { return Id; }
        }

        private string Ad;
        
        public string isim
        {
            get { return Ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ad boş olamaz ");
                }
                else
                {
                   Ad = value.Trim();
                }
            }
        }

        private string Soyad;

        public string soyisim
        {
            get { return Soyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Soyad alanı boş olamaz ");
                }
                else
                {
                    Soyad = value.Trim();
                }
            }
        }

        private string Eposta;

        public string eposta
        {
            get { return Eposta; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("E-Posta alanı boş olamaz");
                }
                else if (! new EmailAddressAttribute().IsValid(value.Trim()))
                {
                    throw new ArgumentException("Geçerli bir E-Posta adresi giriniz");
                }
                else
                {
                    Eposta = value.Trim();
                }
            }
        }

        private string Sifre;

        public string _sifre
        {
            get {return Sifre; }
            set {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Şifre alanı boş olamaz ");
                }
                else if (value.Any(char.IsWhiteSpace))
                {
                    throw new ArgumentException("Şifre Boşluk içeremez");
                }
                else
                {
                    Sifre = value;
                }
            }
        }

        private string Rol;
        private float ToplamPuan;

        public string KullanciRolu
        {
            get { return Rol; }
        }

        public float kullanciPuani
        { 
           get { return ToplamPuan; }      
        }

        public void puanekle(float puan)
        {
            if (puan <= 0)
            {
                throw new ArgumentException("Elenecek puan 0 veya 0 dan küçük olamaz");
            }
            else
            {
                ToplamPuan += puan;
            }
        }


        public Kullanici(string isim, string soyisim, string eposta, string sifre)
        {
            this.isim = isim;
            this.soyisim = soyisim;
            this.eposta = eposta;
            this._sifre = sifre;
            Rol = "Kullanıcı";
            ToplamPuan = 0f;

            _sonid++;
            Id = _sonid;
        }

    }
}
