using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bevetelekGUI
{
    public partial class frmbevetelrogzites : Form
    {
        public frmbevetelrogzites()
        {
            InitializeComponent();
            dtdatum.Text = DateTime.Now.ToString("yyyy.MM.dd");
        }

        private void btmentes_Click(object sender, EventArgs e)
        {
            if (txosszeg.TextLength == 0)
            {
                MessageBox.Show("Adja meg az összeget!");
                txosszeg.Focus();
            }
            else
            {
                if (File.Exists("bevetelek.csv"))
                {
                    FileStream fs = new FileStream("bevetelek.csv", FileMode.Append);
                    StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
                    sw.WriteLine(dtdatum.Value.ToString() + ";" + txosszeg.Text);
                    MessageBox.Show("Sikeres fájl létrehozás!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    FileStream fs = new FileStream("bevetelek.csv", FileMode.Create);
                    StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
                    sw.WriteLine(dtdatum.Text + ";" + txosszeg.Text);
                    MessageBox.Show("Sikeres mentés!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    sw.Close();
                    fs.Close();
                }
            }
        }

        private void frmbevetelrogzites_Load(object sender, EventArgs e)
        {
            DateTime datum = DateTime.Now;
            dtdatum.Value = datum;
        }

        private void btelvet_Click(object sender, EventArgs e)
        {
            DialogResult uzenet = new DialogResult();
            uzenet = MessageBox.Show("Biztosan elveti?", "Kérdés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (uzenet == DialogResult.Yes)
            {
                dtdatum.Text = DateTime.Now.ToString("yyyy.MM.dd");
                txosszeg.Clear();
            }
        }

        private void txosszeg_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int szam = Convert.ToInt32(txosszeg.Text);
            }
            catch
            {
                MessageBox.Show("Csak számot adhat meg!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txosszeg.Clear();
                txosszeg.Focus();
            }
        }
    }
}
