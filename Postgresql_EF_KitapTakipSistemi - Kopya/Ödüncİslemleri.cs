using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class Ödüncİslemleri : Form
    {
        public Ödüncİslemleri()
        {
            InitializeComponent();
        }
        Context c = new Context();
        public void Temizle()
        {
            comboBox1.Text = "";
            comboBox2.Text = "";
            dateTimePicker1.Text = "";
            dateTimePicker2.Text = "";
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Ödüncİslemleri_Load(object sender, EventArgs e)
        {
            // Üyeleri veritabanından çekiyoruz
            var uyeler = c.Uyeler.Select(u => new
            {u.AdSoyad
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
            BtnÖdünc.Visible = false;
            Btnİade.Visible = false;
        }





        private void button1_Click(object sender, EventArgs e)
            // KAYDET BUTONU KODLARI
        {
            string secilenUyeAdSoyad = comboBox1.Text.Trim();
            string secilenKitapAdi = comboBox2.Text.Trim();

            var uye = c.Uyeler.FirstOrDefault(u => u.AdSoyad == secilenUyeAdSoyad);//**var, değişkenin tipini otomatik olarak belirler.
            if (uye == null)                     //FirstorDefault;Senin seçtiğin isme karşılık gelen kişiyi (veritabanındaki) bulur ve döner.
            {
                MessageBox.Show("Lütfen geçerli bir üye seçin.");
                return;
            }

            var kitap = c.Kitaplar.FirstOrDefault(k => k.KitapAdi == secilenKitapAdi);
            if (kitap == null)
            {
                MessageBox.Show("Lütfen geçerli bir kitap seçin.");
                return;
            }
            //  Stok kontrolü buraya!
            if (kitap.StokAdedi <= 0)
            {
                MessageBox.Show("Seçtiğiniz kitapta stok bulunmamaktadır.");
                return;
            }

            // Aynı kitabı zaten almış mı?
            bool has = c.Oduncler.Any(o => o.UyeTC == uye.UyeTC && o.KitapId == kitap.KitapId && o.IadeTarihi > DateTime.Now);
            if (has)
            {
                MessageBox.Show("Bu üye zaten bu kitabı ödünç almış.");
                return;
            }

            // Yeni ödünç kaydı
            Ödünc odunc = new Ödünc
            {
                UyeTC = uye.UyeTC,
                KitapId = kitap.KitapId,
                OduncTarihi = dateTimePicker1.Value,
                IadeTarihi = dateTimePicker2.Value
            };

            c.Oduncler.Add(odunc);
            kitap.StokAdedi--; // 📉 stok azaltılıyor
            c.SaveChanges();

            MessageBox.Show("Ödünç işlemi başarıyla yapıldı.");
            Temizle();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var oduncListe = c.Oduncler
        .Select(o => new
        {
            UyeAdi = o.Uye.AdSoyad,
            KitapAdi = o.Kitap.KitapAdi,
            OduncTarihi = o.OduncTarihi,
            IadeTarihi = o.IadeTarihi
        }).ToList();

            dataGridView1.DataSource = oduncListe;
        }

        private void button2_Click(object sender, EventArgs e)
            // LİSTELE BUTONU KODLARI
        {
            dataGridView1.DataSource = null;  // Önce DataSource'u temizle

            var liste = c.Oduncler
                .Include("Uye")
                .Include("Kitap")
                .Select(o => new
                {
                    o.OduncId,  // Benzersiz ID eklendi
                    UyeAdi = o.Uye.AdSoyad,
                    KitapAdi = o.Kitap.KitapAdi,
                    OduncTarihi = o.OduncTarihi,
                    IadeTarihi = o.IadeTarihi
                })
                .ToList();  //  Distinct kaldırıldı çünkü anonim tiplerde düzgün çalışmaz

            dataGridView1.DataSource = liste;

            //  ID sütunu görünmesin dersen:
            dataGridView1.Columns["OduncId"].Visible = false;


        }

        private void button3_Click(object sender, EventArgs e)
           // SİL BUTONU KODLARI
        {
             if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenId = (int)dataGridView1.SelectedRows[0].Cells["OduncId"].Value;

                var kayit = c.Oduncler.FirstOrDefault(o => o.OduncId == secilenId);

                if (kayit != null)
                {
                    c.Oduncler.Remove(kayit);
                    c.SaveChanges();
                    MessageBox.Show("Kayıt silindi.");

                    // Listeyi yenile
                    button2.PerformClick();  // Veya listeleme metodunu çağır
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir satır seçin.");
            }
        }

        /*private void BtnÖdünc_Click(object sender, EventArgs e)
        {
            string uye = comboBox1.Text;
            string kitap = comboBox2.Text;

            var u = c.Uyeler.FirstOrDefault(x => x.AdSoyad == uye);
            var k = c.Kitaplar.FirstOrDefault(x => x.KitapAdi == kitap);
            if (u == null || k == null)
            {
                MessageBox.Show("Üye veya kitap seçiminiz geçersiz.");
                return;
            }

            bool has = c.Oduncler.Any(o => o.UyeTC == u.UyeTC && o.KitapId == k.KitapId && o.IadeTarihi > DateTime.Now);
            if (has)
            {
                MessageBox.Show("Bu üye şu anda zaten aynı kitabı ödünç almış!");
                return;
            }

            Ödünc oKayit = new Ödünc
            {
                UyeTC = u.UyeTC,
                KitapId = k.KitapId,
                OduncTarihi = dateTimePicker1.Value,
                IadeTarihi = dateTimePicker2.Value
            };

            c.Oduncler.Add(oKayit);
            k.StokAdedi--;
            c.SaveChanges();

            MessageBox.Show("Ödünç alma işlemi tamamlandı.");
        }

        private void Btnİade_Click(object sender, EventArgs e)
        {
            string uye = comboBox1.Text;
            string kitap = comboBox2.Text;
            DateTime iade = dateTimePicker2.Value;

            var u = c.Uyeler.FirstOrDefault(x => x.AdSoyad == uye);
            var k = c.Kitaplar.FirstOrDefault(x => x.KitapAdi == kitap);
            if (u == null || k == null)
            {
                MessageBox.Show("Üye veya kitap seçimi yapınız.");
                return;
            }

            var oKayit = c.Oduncler.FirstOrDefault(o =>
                o.UyeTC == u.UyeTC && o.KitapId == k.KitapId && o.IadeTarihi >= iade);

            if (oKayit == null)
            {
                MessageBox.Show("Geçerli bir ödünç kaydı bulunamadı.");
                return;
            }

            if (iade > oKayit.IadeTarihi)
            {
                int ceza = (int)(iade - oKayit.IadeTarihi).TotalDays * 5;
                MessageBox.Show($"İade gecikti, ceza {ceza} TL");
            }

            oKayit.IadeTarihi = iade;
            k.StokAdedi++;
            c.SaveChanges();

            MessageBox.Show("İade işlemi yapıldı.");
        */

    }
}
