using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class Raporsayfasi : Form
    {
        public Raporsayfasi()
        {
            InitializeComponent();

             // Form load olayını bağladık
            this.Load += Raporsayfasi_Load;
        }

        private void Raporsayfasi_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("En Çok Okunan Kitaplar");
            comboBox1.Items.Add("En Aktif Üyeler");
            comboBox1.Items.Add("İadesi Geciken Kitaplar");
            comboBox1.Items.Add("Ödünçte Olan Kitaplar");

            comboBox1.SelectedIndex = 0; // İlk seçenek seçili olsun

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = true; // Çoklu seçim aktif

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir rapor seçiniz.");
                return;
            }

            string secim = comboBox1.SelectedItem.ToString();

            using (var db = new Context())
            {
                if (secim == "En Çok Okunan Kitaplar")
                {
                    var veri = db.Oduncler
                        .GroupBy(x => x.KitapId)
                        .OrderByDescending(g => g.Count())
                        .Select(g => new
                        {
                            KitapAdi = g.FirstOrDefault().Kitap.KitapAdi,
                            OkunmaSayisi = g.Count()
                        })
                        .Take(5)
                        .ToList();

                    dataGridView1.DataSource = veri;
                }
                else if (secim == "En Aktif Üyeler")
                {
                    var veri = db.Oduncler
                        .GroupBy(x => x.UyeTC)
                        .OrderByDescending(g => g.Count())
                        .Select(g => new
                        {
                            UyeAdi = g.FirstOrDefault().Uye.AdSoyad,
                            AldigiKitapSayisi = g.Count()
                        })
                        .Take(5)
                        .ToList();

                    dataGridView1.DataSource = veri;
                }
                else if (secim == "İadesi Geciken Kitaplar")
                {
                    var iadesiGeciken = db.Oduncler
                        .Where(x => x.IadeTarihi < DateTime.Now)
                        .Select(x => new
                        {
                            //x.UyeTC,
                            UyeAdi = x.Uye.AdSoyad,
                            Email = x.Uye.Email,
                            KitapAdi = x.Kitap.KitapAdi,
                            IadeTarihi = x.IadeTarihi
                        })
                        .ToList();

                    dataGridView1.DataSource = iadesiGeciken;
                }
                else if (secim == "Ödünçte Olan Kitaplar")
                {
                    var veri = db.Oduncler
                        .Where(x => x.IadeTarihi > DateTime.Now)
                        .Select(x => new
                        {
                            UyeAdi = x.Uye.AdSoyad,
                            KitapAdi = x.Kitap.KitapAdi,
                            VerilisTarihi = x.OduncTarihi,
                            TeslimTarihi = x.IadeTarihi
                        })
                        .ToList();

                    dataGridView1.DataSource = veri;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir satır seçiniz.");
                return;
            }

            HashSet<string> gonderilenMailler = new HashSet<string>();

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                try
                {
                    string email = row.Cells["Email"].Value.ToString();

                    if (gonderilenMailler.Contains(email))
                        continue;

                    string uyeAdi = row.Cells["UyeAdi"].Value.ToString();
                    string kitapAdi = row.Cells["KitapAdi"].Value.ToString();
                    DateTime iadeTarihi = Convert.ToDateTime(row.Cells["IadeTarihi"].Value);

                    SendMail(email, uyeAdi, kitapAdi, iadeTarihi);

                    gonderilenMailler.Add(email);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Mail gönderilirken hata: {ex.Message}");
                }
            }

            MessageBox.Show("Seçilen üyelere mailler gönderildi.");
        }

        // Gmail SMTP ile mail gönderme fonksiyonu
        private void SendMail(string toEmail, string uyeAdi, string kitapAdi, DateTime iadeTarihi)
        {
            string fromEmail = "seningmailadresin@gmail.com"; // Buraya kendi gmail adresini yaz
            string fromPassword = "oeccjnrytsoqnooyo"; // Buraya aldığın 16 haneli uygulama şifreni yaz

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = "Kitap İade Hatırlatma";
            mail.Body = $"Sayın {uyeAdi},\n\n" +
                        $"{kitapAdi} adlı kitabınızın iade tarihi {iadeTarihi.ToShortDateString()} tarihinde geçmiştir. Lütfen kitabınızı en kısa sürede iade ediniz.\n\n" +
                        "Teşekkürler.";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("yarenmelis2000@gmail.com", "oecc jnry tsoq noyo");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
    }
}