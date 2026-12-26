using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models
{
    public class Kullanici
    {
        #region 1 - Alanlar

        private int Id;
        private static int _sonid = 0;
        private string Ad = string.Empty;
        private string Soyad = string.Empty;
        private string Eposta = string.Empty;
        private string Sifre = string.Empty;
        private string Rol = string.Empty;
        private float ToplamPuan;
        #endregion

        #region 2 - Özellikler (property)

        public int KullancıID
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
                    throw new ArgumentException("Ad boş olamaz ");
                }
                else
                {
                    Ad = value.Trim();
                }
            }
        }

        public string soyisim
        {
            get
            {
                return Soyad;
            }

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

        public string eposta
        {
            get
            {
                return Eposta;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("E-Posta alanı boş olamaz");
                }
                else if (!new EmailAddressAttribute().IsValid(value.Trim()))
                {
                    throw new ArgumentException("Geçerli bir E-Posta adresi giriniz");
                }
                else
                {
                    Eposta = value.Trim();
                }
            }
        }

        private string _sifre
        {
            get
            {
                return Sifre;
            }

            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Şifre alanı boş olamaz ");
                }
                else if (value.Any(char.IsWhiteSpace))
                {
                    throw new ArgumentException("Şifre Boşluk içeremez");
                }
                else if (value.Length < 8 || !value.Any(char.IsLetter) || !value.Any(char.IsDigit))
                {
                    throw new ArgumentException("Şifre en az 8 karakter, bir harf ve bir rakam içermelidir.");
                }
                else
                {
                    Sifre = value;
                }
            }
        }

        public string KullanciRolu
        {
            get
            {
                return Rol;
            }
            set
            { 
                Rol = value;
            }
        }

        public float kullanciPuani
        {
            get
            {
                return ToplamPuan;
            }
        }

        public string Telefon { get; }

        #endregion

        #region 3 - Kurucu metot

        public Kullanici(string isim, string soyisim, string eposta, string sifre, string telefon = "")
        {
            this.isim = isim;
            this.soyisim = soyisim;
            this.eposta = eposta;
            this._sifre = sifre;
            Telefon = telefon.Trim();
            Rol = "Kullanıcı";
            ToplamPuan = 0f;
            _sonid++;
            Id = _sonid;
        }

        #endregion

        #region 4 - Metotlar

        public void puanekle(float puan)
        {
            if (!float.IsFinite(puan) || puan <= 0)
            {
                throw new ArgumentException("Eklenecek puan geçerli ve sıfırdan büyük olmalıdır.");
            }
            else
            {
                float yeniToplam = ToplamPuan + puan;
                if (!float.IsFinite(yeniToplam))
                {
                    throw new ArgumentException("Toplam puan çok büyük.");
                }

                ToplamPuan = yeniToplam;
            }
        }

        public bool SifreDogrula(string sifre)
        {
            return Sifre == sifre;
        }

        #endregion


        protected string TamAdGetir()
        {
            string tamAd = $"{isim} {soyisim}";
            return tamAd;
        }

        public virtual string KendiniTanit()
        {
            return "Ben bir kullanıcıyım.";
        }

    }
}
