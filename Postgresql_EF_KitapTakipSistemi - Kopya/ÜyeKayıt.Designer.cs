namespace Postgresql_EF_KitapTakipSistemi
{
    partial class ÜyeKayıt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BtnListele2 = new System.Windows.Forms.Button();
            this.BtnSi2 = new System.Windows.Forms.Button();
            this.BtnEkle2 = new System.Windows.Forms.Button();
            this.BtnGüncelle2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnListele2
            // 
            this.BtnListele2.Location = new System.Drawing.Point(393, 93);
            this.BtnListele2.Name = "BtnListele2";
            this.BtnListele2.Size = new System.Drawing.Size(133, 43);
            this.BtnListele2.TabIndex = 9;
            this.BtnListele2.Text = "Listele";
            this.BtnListele2.UseVisualStyleBackColor = true;
            this.BtnListele2.Click += new System.EventHandler(this.BtnListele2_Click);
            // 
            // BtnSi2
            // 
            this.BtnSi2.Location = new System.Drawing.Point(557, 22);
            this.BtnSi2.Name = "BtnSi2";
            this.BtnSi2.Size = new System.Drawing.Size(133, 43);
            this.BtnSi2.TabIndex = 10;
            this.BtnSi2.Text = "Sil";
            this.BtnSi2.UseVisualStyleBackColor = true;
            this.BtnSi2.Click += new System.EventHandler(this.BtnSi2_Click);
            // 
            // BtnEkle2
            // 
            this.BtnEkle2.Location = new System.Drawing.Point(393, 22);
            this.BtnEkle2.Name = "BtnEkle2";
            this.BtnEkle2.Size = new System.Drawing.Size(133, 43);
            this.BtnEkle2.TabIndex = 11;
            this.BtnEkle2.Text = "Ekle";
            this.BtnEkle2.UseVisualStyleBackColor = true;
            this.BtnEkle2.Click += new System.EventHandler(this.BtnEkle2_Click);
            // 
            // BtnGüncelle2
            // 
            this.BtnGüncelle2.Location = new System.Drawing.Point(557, 93);
            this.BtnGüncelle2.Name = "BtnGüncelle2";
            this.BtnGüncelle2.Size = new System.Drawing.Size(133, 43);
            this.BtnGüncelle2.TabIndex = 12;
            this.BtnGüncelle2.Text = "Güncelle";
            this.BtnGüncelle2.UseVisualStyleBackColor = true;
            this.BtnGüncelle2.Click += new System.EventHandler(this.BtnGüncelle2_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 249);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(776, 172);
            this.dataGridView1.TabIndex = 13;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(128, 32);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(162, 22);
            this.textBox1.TabIndex = 14;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(128, 75);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(162, 22);
            this.textBox2.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "Üye Adı Soyadı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "E-Posta:";
            // 
            // ÜyeKayıt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.BtnGüncelle2);
            this.Controls.Add(this.BtnEkle2);
            this.Controls.Add(this.BtnSi2);
            this.Controls.Add(this.BtnListele2);
            this.Name = "ÜyeKayıt";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnListele2;
        private System.Windows.Forms.Button BtnSi2;
        private System.Windows.Forms.Button BtnEkle2;
        private System.Windows.Forms.Button BtnGüncelle2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}