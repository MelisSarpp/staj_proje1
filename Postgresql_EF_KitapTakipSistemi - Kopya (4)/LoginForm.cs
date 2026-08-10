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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "789")
            {
                this.DialogResult = DialogResult.OK; // Bu çok önemli
                this.Close(); // Login form kapanır
            }
            else
            {
                MessageBox.Show("Hatalı giriş!");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}