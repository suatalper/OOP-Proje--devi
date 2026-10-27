namespace hafta6class
{
    public class yakup_durmus
    {
        public string isim {
            get { return isim; }
            set { isim = value.ToUpper(); }
        }
        public string soyisim { get; set; }
        public int ogrno { get; set; }
        public int yas { get; set; }

        public yakup_durmus ()
        {
            this.yas = 20;
        }
    }
}
