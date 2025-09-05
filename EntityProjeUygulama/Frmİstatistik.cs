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
    public partial class Frmİstatistik : Form
    {
        public Frmİstatistik()
        {
            InitializeComponent();
        }

       DbEntityUrunEntities db = new DbEntityUrunEntities();

        private void Frmİstatistik_Load(object sender, EventArgs e)
        {
            lblkategori.Text = db.TBLKATEGORI.Count().ToString();
            lblürün.Text = db.TBLURUN.Count().ToString();
            lblmüşteri.Text = db.TBLMUSTERI.Count(x =>x.DURUM == true).ToString();
            lblpasif.Text = db.TBLMUSTERI.Count(x =>x.DURUM == false).ToString();
            lblstok.Text = db.TBLURUN.Sum(x => x.STOK).ToString();
            lblyüksekfiyat.Text = (from x in db.TBLURUN orderby x.FİYAT descending select x.URUNAD).FirstOrDefault();
            lbldüşükfiyat.Text = (from x in db.TBLURUN orderby x.FİYAT ascending select x.URUNAD).FirstOrDefault();
            lblkasatutar.Text = db.TBLSATIS.Sum(X =>X.FIYAT).ToString() + " TL ";
            lblbeyazeşya.Text = db.TBLURUN.Count(x =>x.KATEGORI == 1).ToString();
            label23.Text = db.TBLURUN.Count(x =>x.URUNAD == "BUZDOLABI").ToString();
            lblşehir.Text = (from x in db.TBLMUSTERI select x.SEHIR).Distinct().Count().ToString();
            lblmaxmarka.Text = db.MARKAGETİR().FirstOrDefault();
        }
    }
}
