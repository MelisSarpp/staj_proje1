using System;
using System.Linq;
using System.Windows.Forms;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class Ödüncİslemleri : Form
    {
        Context c = new Context();

        public Ödüncİslemleri()
        {
            InitializeComponent();
        }

        public void Temizle()
        {
            comboBox1.Text = "";
            comboBox2.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now.AddDays(7); // iade tarihi varsayılan 7 gün sonrası
        }

        private void Ödüncİslemleri_Load(object sender, EventArgs e)
        {
            var uyeler = c.Uyeler.Select(u => new { u.AdSoyad }).ToList();
            comboBox1.DisplayMember = "AdSoyad";
            comboBox1.DataSource = uyeler;

            var kitaplar = c.Kitaplar.Select(k => new { k.KitapAdi }).ToList();
            comboBox2.DisplayMember = "KitapAdi";
            comboBox2.DataSource = kitaplar;

            Temizle();

            BtnÖdünc.Visible = false;
            Btnİade.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e) // Kaydet butonu
        {
            string secilenUyeAdSoyad = comboBox1.Text.Trim();
            string secilenKitapAdi = comboBox2.Text.Trim();

            var uye = c.Uyeler.FirstOrDefault(u => u.AdSoyad == secilenUyeAdSoyad);
            if (uye == null)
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

            if (kitap.StokAdedi <= 0)
            {
                MessageBox.Show("Seçtiğiniz kitapta stok bulunmamaktadır.");
                return;
            }

            // Geçmiş tarihler kontrolü
            
            if (dateTimePicker1.Value.Date < DateTime.Now.Date || dateTimePicker2.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Ödünç ve iade tarihleri geçmiş tarihten olamaz.");
                return;
            }
            

            // İade tarihi, ödünç tarihinden küçükse engelle
            if (dateTimePicker2.Value.Date < dateTimePicker1.Value.Date)
            {
                MessageBox.Show("İade tarihi, ödünç tarihinden önce olamaz.");
                return;
            }

            // Aynı üyenin aynı kitabı iade etmeden aldığı kayıt var mı?
            bool hasAktifOdunc = c.Oduncler.Any(o =>
                o.UyeTC == uye.UyeTC &&
                o.KitapId == kitap.KitapId &&
                o.IadeTarihi > DateTime.Now);

            if (hasAktifOdunc)
            {
                MessageBox.Show("Bu üye zaten bu kitabı ödünç almış ve iade etmemiş.");
                return;
            }

            Ödünc odunc = new Ödünc
            {
                UyeTC = uye.UyeTC,
                KitapId = kitap.KitapId,
                OduncTarihi = dateTimePicker1.Value,
                IadeTarihi = dateTimePicker2.Value
            };

            c.Oduncler.Add(odunc);
            kitap.StokAdedi--;
            c.SaveChanges();

            MessageBox.Show("Ödünç işlemi başarıyla yapıldı.");
            Temizle();
        }

        private void button2_Click(object sender, EventArgs e) // Listele butonu
        {
            dataGridView1.DataSource = null;

            var liste = c.Oduncler
                .Select(o => new
                {
                    o.OduncId,
                    UyeAdi = o.Uye.AdSoyad,
                    KitapAdi = o.Kitap.KitapAdi,
                    OduncTarihi = o.OduncTarihi,
                    IadeTarihi = o.IadeTarihi
                }).ToList();

            dataGridView1.DataSource = liste;

            if (dataGridView1.Columns["OduncId"] != null)
                dataGridView1.Columns["OduncId"].Visible = false;
        }

        private void button3_Click(object sender, EventArgs e) // Sil butonu
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenId = (int)dataGridView1.SelectedRows[0].Cells["OduncId"].Value;
                var kayit = c.Oduncler.FirstOrDefault(o => o.OduncId == secilenId);

                if (kayit != null)
                {
                    var kitap = c.Kitaplar.FirstOrDefault(k => k.KitapId == kayit.KitapId);
                    if (kitap != null)
                        kitap.StokAdedi++;

                    c.Oduncler.Remove(kayit);
                    c.SaveChanges();

                    MessageBox.Show("Kayıt silindi.");
                    button2.PerformClick();
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir satır seçin.");
            }
        }
    }
}