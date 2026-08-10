using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class KitapKayıt : Form
    {
        public KitapKayıt()
        {
            InitializeComponent();
        }
        Context c = new Context();
        public void Temizle()
        {
            TxtKitapAdi.Text = "";
            TxtYazarAdi.Text = "";
            numericUpDown1.Value = numericUpDown1.Minimum; // veya istediğin varsayılan değer girersin(Ben stok tekrar 0 adüşsün diye minumum kullandım.)
            TxtKitapId.Text = "";
        }

        private void KitapKayıt_Load(object sender, EventArgs e)
        {

        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            Kitap b = new Kitap();                // Doğru entity sınıf adı
            b.KitapAdi = TxtKitapAdi.Text.Trim(); // Doğru textbox ismi
            b.YazarAdi= TxtYazarAdi.Text.Trim();
            b.StokAdedi = (int)numericUpDown1.Value;
            c.Kitaplar.Add(b);
            c.SaveChanges();
            MessageBox.Show("Girdiğiniz kitap eklendi");
            Temizle();

        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int KitapId = int.Parse(TxtKitapId.Text);
            var x = c.Kitaplar.Find(KitapId); //****Find metodu sadece primary key için kullanılır
            c.Kitaplar.Remove(x);
            c.SaveChanges();
            MessageBox.Show("Girdiğiniz kitap silindi");
            Temizle();

        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            var degerler = c.Kitaplar.OrderBy(x => x.KitapId).ToList();
            dataGridView1.DataSource = degerler;
        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            int KitapId = int.Parse(TxtKitapId.Text);
            var x = c.Kitaplar.Find(KitapId);

            if (!string.IsNullOrWhiteSpace(TxtKitapAdi.Text))  //*** Eğer TxtKitapAdi textbox'ının içi boş değilse
                x.KitapAdi = TxtKitapAdi.Text.Trim();          //(yani sadece boşluk, tab ya da tamamen boş değilse) koşul sağlanır.


            if (!string.IsNullOrWhiteSpace(TxtYazarAdi.Text))
                x.YazarAdi = TxtYazarAdi.Text.Trim();

            // numericUpDown1.Value zaten sayı, isteğe bağlı kontrol
            x.StokAdedi = (int)numericUpDown1.Value;

            c.SaveChanges();
            MessageBox.Show("Girdiğiniz kitap güncellendi.");
            Temizle();
        }
    }
}
