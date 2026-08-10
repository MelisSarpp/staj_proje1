using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Postgresql_EF_KitapTakipSistemi.Migrations;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class ÜyeKayıt : Form
    {
        public ÜyeKayıt()
        {
            InitializeComponent();
        }
        Context c = new Context();
        public void Temizle()
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
            private void BtnEkle2_Click(object sender, EventArgs e)
        {
            Üye b = new Üye();
            b.AdSoyad = textBox1.Text.Trim();
            b.Email  = textBox2.Text.Trim();
            c.Uyeler.Add(b);
            c.SaveChanges();
            MessageBox.Show("Girdiğiniz üye eklendi.");
            Temizle();

        }

        private void BtnListele2_Click(object sender, EventArgs e)
        {
            var uyeler = c.Uyeler.Select(u => new { u.Email, u.AdSoyad }).ToList();//c: Veritabanı bağlantısı (Context sınıfından) – yani c.Uyeler ile "Uyeler" tablosuna erişilir.
                                                                                   //u: Uyeler tablosundaki her bir satırı temsil eden geçici bir isim (alias).

            dataGridView1.DataSource= uyeler;

        }

        private void BtnSi2_Click(object sender, EventArgs e)
        {
            string AdSoyad = textBox1.Text;
            var x = c.Uyeler.FirstOrDefault(u => u.AdSoyad == AdSoyad);        // Find metodu sadece primary key de kullanıldıgı için burada farklı bir metod kullandık.
            c.Uyeler.Remove(x);
            c.SaveChanges();
            MessageBox.Show("Girdiğiniz üye silindi");                          //FirstOrDefault gibi LINQ metodları sadece koşul (predicate) kabul eder.
            Temizle();                                                          //Yani içinde koşul olmalı.
        }

        private void BtnGüncelle2_Click(object sender, EventArgs e)
        {
            string adSoyad = textBox1.Text.Trim();
            string yeniMail = textBox2.Text.Trim();

            // Üyeyi AdSoyad'a göre bul
            var uye = c.Uyeler.FirstOrDefault(u => u.AdSoyad == adSoyad);

            if (uye != null)
            {
                if (!string.IsNullOrWhiteSpace(yeniMail))
                {
                    uye.Email = yeniMail;
                    c.SaveChanges();
                    MessageBox.Show("Üyenin maili başarıyla güncellendi.");
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Lütfen geçerli bir mail girin.");
                }
            }
            else
            {
                MessageBox.Show("Üye bulunamadı.");
            }
        }
    }
}
