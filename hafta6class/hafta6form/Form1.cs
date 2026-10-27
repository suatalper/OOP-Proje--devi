using hafta6class;

namespace hafta6form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        List<yakup_durmus> ogrenciler = new List<yakup_durmus>();
        private void button1_Click(object sender, EventArgs e)
        {
            yakup_durmus entity = new yakup_durmus();
            entity.isim = textBox1.Text;
            entity.soyisim = textBox2.Text;
            entity.ogrno = int.Parse(textBox3.Text);

            ogrenciler.Add(entity);
        }
    }
}
