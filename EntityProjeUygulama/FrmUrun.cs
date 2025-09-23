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

namespace EntityProjeUygulama
{
    public partial class FrmUrun : Form
    {
        public FrmUrun()
        {
            InitializeComponent();
        }
        DbEntityUrunEntities db = new DbEntityUrunEntities();
        private void btnlistele_Click(object sender, EventArgs e)
        {
            var urun = db.TBLURUN.ToList();
            dataGridView1.DataSource = (from x in db.TBLURUN
                                        select new
                                        {
                                            x.URUNID,
                                            x.URUNAD,
                                            x.MARKA,
                                            x.STOK,
                                            x.DURUM,
                                            x.TBLKATEGORI.AD
                                        }).ToList();
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            TBLURUN t = new TBLURUN();

            t.URUNAD = txtad.Text;
            t.MARKA = txtmarka.Text;
            t.STOK = short.Parse(txtstok.Text);
            t.KATEGORI = int.Parse(cmbkategori.SelectedValue.ToString());
            t.FİYAT = decimal.Parse(txtfiyat.Text);
            t.DURUM = true;
            db.TBLURUN.Add(t);
            db.SaveChanges();
            MessageBox.Show("veri ekleme işlemi başarılı bir şekilde yapıldı");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtad.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtmarka.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtstok.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtfiyat.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtdurum.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            cmbkategori.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            int X = Convert.ToInt32(txtid.Text);
            var URUN = db.TBLURUN.Find(X);
            db.TBLURUN.Remove(URUN);
            db.SaveChanges();
            MessageBox.Show("silme işlemi başarılı", "OK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btngüncelle_Click(object sender, EventArgs e)
        {
            int X = Convert.ToInt32(txtid.Text);
            var URUN = db.TBLURUN.Find(X);
            URUN.URUNAD = txtad.Text;
            URUN.MARKA = txtmarka.Text;
            URUN.STOK = short.Parse(txtstok.Text);
            URUN.FİYAT = decimal.Parse(txtfiyat.Text);
            db.SaveChanges();
            MessageBox.Show("güncelleme başarılı");
        }

        private void FrmUrun_Load(object sender, EventArgs e)
        {
            var kategori = (from x in db.TBLKATEGORI
                            select new
                            {
                                x.ID,
                                x.AD
                            }
                            ).ToList();

            cmbkategori.ValueMember = "ID";
            cmbkategori.DisplayMember = "AD";
            cmbkategori.DataSource = kategori;

        }
    }
}
