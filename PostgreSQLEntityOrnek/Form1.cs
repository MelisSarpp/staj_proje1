using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PostgreSQLEntityOrnek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Context c = new Context();//Context sınıfı senin DbContext'indir. İçinde tabloların tanımlıdır.
        private void BtnListele_Click(object sender, EventArgs e)
        {
            
            var degerler=c.Birims.OrderBy(x=>x.birimid).ToList();//Birims tablosundaki tüm kayıtları çek anlamına gelir.
                               //.ToList() sayesinde veritabanından veriler çekilir ve bir List<Birim> haline gelir.
                               // order by ile birimid ye göre sıralama yapması sağlandı.
            dataGridView1.DataSource = degerler;

            //******** Bu kodda Arka planda EF şu SQL'i gönderir: SELECT* FROM Birim; 


        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            Birim b=new Birim();
            b.birimad = Txtbirimadı.Text;
            c.Birims.Add(b);
            c.SaveChanges();
            MessageBox.Show("Birim eklendi");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = int.Parse(TxtBirimid.Text);
            var x = c.Birims.Find(id);//Bulunan değeri x'e atar.(x ilgili id'deki bütün satırı tutuyor.)
            c.Birims.Remove(x);//Bulduğu x değerini siler.
            c.SaveChanges() ;//Değişiklikleri kaydeder.
            MessageBox.Show("Birim başarılı bir şekilde silindi.");
        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            int id=int.Parse(TxtBirimid.Text);
            var x=c.Birims.Find(id);
            x.birimad = Txtbirimadı.Text;
            c.SaveChanges();
            MessageBox.Show("Birim başarılı bir şekilde güncellendi.");

        }
    }
}
