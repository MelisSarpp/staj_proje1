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
    public partial class İadeİslemleri : Form
    {
        public İadeİslemleri()
        {
            InitializeComponent();
        }
        Context c =new Context();
        public void Temizle()
        {
            comboBox1.Text = "";
            comboBox2.Text = "";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string uyeAd = comboBox1.Text.Trim();
            string kitapAd = comboBox2.Text.Trim();

            var uye = c.Uyeler.FirstOrDefault(u => u.AdSoyad == uyeAd);
            var kitap = c.Kitaplar.FirstOrDefault(k => k.KitapAdi == kitapAd);

            if (uye == null || kitap == null)
            {
                MessageBox.Show("Üye veya kitap geçersiz.");
                return;
            }

            // Ödünç kaydını bul: En son alınan, hâlâ iade edilmemiş
            var odunc = c.Oduncler
                .Include("Kitap")
                .Where(o => o.UyeTC == uye.UyeTC && o.KitapId == kitap.KitapId)
                .OrderByDescending(o => o.OduncTarihi)
                .FirstOrDefault();

            if (odunc == null)
            {
                MessageBox.Show("İade edilecek ödünç kaydı bulunamadı.");
                return;
            }
            /*
            // Gecikme kontrolü
            if (DateTime.Now > odunc.IadeTarihi)
            {
                int gecikmeGun = (DateTime.Now - odunc.IadeTarihi).Days;
                int ceza = gecikmeGun * 200;
                MessageBox.Show($"İade gecikti. Ceza: {ceza} TL");
            }
            else
            {
                MessageBox.Show("Kitap zamanında iade edildi.");
            }
            */
            // Kitap stoğunu artır
            odunc.Kitap.StokAdedi++;

            // Kayıt sil
            c.Oduncler.Remove(odunc);
            c.SaveChanges();

            MessageBox.Show("İade işlemi tamamlandı.");
            Temizle();
        }

        private void İadeİslemleri_Load(object sender, EventArgs e)
        {
            // Üyeleri veritabanından çekiyoruz
            var uyeler = c.Uyeler.Select(u => new
            {
                u.AdSoyad
            }).ToList();

            comboBox1.DisplayMember = "AdSoyad";  // Görünecek isim

            comboBox1.DataSource = uyeler;


            // Kitapları veritabanından çekiyoruz
            var kitaplar = c.Kitaplar.Select(k => new
            {

                k.KitapAdi
            }).ToList();

            comboBox2.DisplayMember = "KitapAdi";

            comboBox2.DataSource = kitaplar;

            Temizle();
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
