using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace PostgreUrunProje
{
    public partial class FrmUrun : Form
    {
        public FrmUrun()
        {
            InitializeComponent();
        }
        NpgsqlConnection baglanti= new NpgsqlConnection("server=localHost; port=5432;Database=dburunler;user Id=postgres;password=789");

        private void FrmUrun_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            NpgsqlDataAdapter da=new NpgsqlDataAdapter("select*from kategoriler",baglanti);
            DataTable dt=new DataTable();
            da.Fill(dt);
            comboBox1.DisplayMember = "kategoriad";// DisplayMember comboBox ın içinde ne gorunecegini gösterir.
            comboBox1.ValueMember = "kategoriid";
            comboBox1.DataSource= dt;
            baglanti.Close();
        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            string sorgu = "Select * from urunler";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sorgu, baglanti);
            DataSet ds=new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0] ;  
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            //TxtAd.Text=comboBox1.SelectedValue.ToString();
            baglanti.Open();
            NpgsqlCommand komut = new NpgsqlCommand("insert into urunler(urunid,urunad,stok,alisfiyat,satisfiyat,gorsel,kategori) values(@p1,@p2,@p3,@p4,@p5,@p6,@p7)",baglanti);
            komut.Parameters.AddWithValue("@p1",int.Parse( TxtId.Text));
            komut.Parameters.AddWithValue("@p2", TxtAd.Text);
            komut.Parameters.AddWithValue("@p3", int.Parse(numericUpDown1.Value.ToString()));//stok da bunu kullandık 
            komut.Parameters.AddWithValue("@p4", double.Parse(TxtAlisFiyat.Text));
            komut.Parameters.AddWithValue("@p5", double.Parse(TxtSatisFiyat.Text));
            komut.Parameters.AddWithValue("@p6", TxtGorsel.Text);
            komut.Parameters.AddWithValue("@p7", int.Parse(comboBox1.SelectedValue.ToString()));
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Ürün kaydı başarılı bir şekilde gerçekleşti.","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);//bu sekilde yapmak daha profesyonel acıklayıcıdır.
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            NpgsqlCommand komut2 = new NpgsqlCommand("delete from urunler where urunid=@p1", baglanti);
            komut2.Parameters.AddWithValue("@p1",int.Parse(TxtId.Text));
            komut2.ExecuteNonQuery();// Değişikleri yansıtır.
            baglanti.Close();
            MessageBox.Show("Ürün silme işlemi başarılı bir sekilde gerçekleşti","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Stop);

        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            NpgsqlCommand komut3 = new NpgsqlCommand("update urunler set urunad=@p1,stok=@p2,alisfiyat=@p3 where urunid=@p4", baglanti);
            komut3.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut3.Parameters.AddWithValue("@p2", int.Parse(numericUpDown1.Value.ToString()));
            komut3.Parameters.AddWithValue("@p3", double.Parse(TxtAlisFiyat.Text));
            komut3.Parameters.AddWithValue("@p4", int.Parse(TxtId.Text));
            komut3.ExecuteNonQuery();
            MessageBox.Show("Ürün güncelleme başarılı bir şekilde gerçekleşti.","Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);// warning ekrana onemli bir sey oldugunu uyarı seklinde verir.--Ok ise tamam butonu gösterilmesini sağlar.
            baglanti.Close();

        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            NpgsqlCommand komut4 = new NpgsqlCommand("select * from urunlistesi", baglanti);//view in ismini yazdık(urunlistesi).
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(komut4);
            DataSet dt=new DataSet();
            da.Fill(dt);
            dataGridView1.DataSource = dt.Tables[0];
            baglanti.Close();
            /*listeleme gibidir sadece 2 tabloyu birlestirdik normalde listele de  kategori olarak gorunuyordu suan diğer tablodan kategori adı cekıyor.
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(komut4);
               → Veritabanı sorgusunu çalıştırmak için aracı oluşturur.

              DataSet dt = new DataSet();
             → Verileri içinde tutacak boş veri kümesi oluşturur.

              da.Fill(dt);
             → Sorgu sonucunu dt içine doldurur.

             dataGridView1.DataSource = dt.Tables[0];
             → Verileri tablo olarak ekrana(DataGridView) gösterir.*/
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            // Parametreli sorgu ile id’ye göre arama
            NpgsqlCommand komut = new NpgsqlCommand("SELECT * FROM urunler WHERE urunid = @p1", baglanti);
            komut.Parameters.AddWithValue("@p1", int.Parse(TxtId.Text));  // TxtId’ye aramak istediğin id’yi yazıyorsun

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;  // Sonuçları DataGridView’de göster
            baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
