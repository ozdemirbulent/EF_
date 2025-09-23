using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntityProjeUygulama
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        DbEntityUrunEntities db = new DbEntityUrunEntities();
        private void button1_Click(object sender, EventArgs e)
        {

             var sorgu = (from x in db.TBLADMİN
                          where x.KULLANICI == textBox1.Text && x.SİFRE
                          == textBox2.Text
                          select x);
            
        /*    var result = db.TBLADMİN.Where(x => x.KULLANICI == textBox1.Text && x.SİFRE == textBox2.Text).ToList();*/

            if (sorgu.Any())
            {
                FrmAnaForm frm = new FrmAnaForm();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş Yaptınız Lütfen Doğru Verileri Giriniz.");
            }
        }
    }
}
