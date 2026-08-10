using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;

namespace Postgresql_EF_KitapTakipSistemi
{
    public partial class Raporsayfasi : Form
    {
        private Context db = new Context();
        Dictionary<int, bool> cezaOdemeDurumu = new Dictionary<int, bool>();

        public Raporsayfasi()
        {
            InitializeComponent();
            this.Load += Raporsayfasi_Load;
        }

        private void Raporsayfasi_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("En Çok Okunan Kitaplar");
            comboBox1.Items.Add("En Aktif Üyeler");
            comboBox1.Items.Add("İadesi Geciken Kitaplar");
            comboBox1.Items.Add("Ödünçte Olan Kitaplar");

            comboBox1.SelectedIndex = 0;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;

            ListeleIadesiGecikenKitaplar();
        }

        void ListeleIadesiGecikenKitaplar()
        {
            var iadesiGecikenHam = db.Oduncler
                .Include(x => x.Kitap)
                .Include(x => x.Uye)
                .Where(x => DbFunctions.TruncateTime(x.IadeTarihi) < DbFunctions.TruncateTime(DateTime.Now))
                .ToList();

            var iadesiGeciken = iadesiGecikenHam
                .Select(x => new
                {
                    x.OduncId,
                    UyeAdi = x.Uye.AdSoyad,
                    Email = x.Uye.Email,
                    KitapAdi = x.Kitap.KitapAdi,
                    IadeTarihi = x.IadeTarihi,
                    CezaTutari = (!cezaOdemeDurumu.ContainsKey(x.OduncId) || !cezaOdemeDurumu[x.OduncId])
                        ? (int)(DateTime.Now - x.IadeTarihi).TotalDays * 200
                        : 0,
                    Durum = (cezaOdemeDurumu.ContainsKey(x.OduncId) && cezaOdemeDurumu[x.OduncId])
                        ? "Ceza Ödendi"
                        : "Ceza Ödenmedi"
                })
                .ToList();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = iadesiGeciken;

            if (dataGridView1.Columns["OduncId"] != null)
                dataGridView1.Columns["OduncId"].Visible = false;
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
                    ListeleIadesiGecikenKitaplar();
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

        private void SendMail(string toEmail, string uyeAdi, string kitapAdi, DateTime iadeTarihi)
        {
            string fromEmail = "seningmailadresin@gmail.com"; // Kendi mail adresin
            string fromPassword = "oeccjnrytsoqnooyo";       // Uygulama şifren

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = "Kitap İade Hatırlatma";
            mail.Body = $"Sayın {uyeAdi},\n\n" +
                        $"{kitapAdi} adlı kitabınızın iade tarihi {iadeTarihi.ToShortDateString()} tarihinde geçmiştir. Lütfen kitabınızı en kısa sürede iade ediniz.\n\n" +
                        "Teşekkürler.";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("yarenmelis2000", "oecc jnry tsoq noyo");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int oduncId = (int)dataGridView1.CurrentRow.Cells["OduncId"].Value;

            // Ceza ödendi olarak işaretle
            cezaOdemeDurumu[oduncId] = true;

            // Listeyi yenile
            ListeleIadesiGecikenKitaplar();
        }
    }
}