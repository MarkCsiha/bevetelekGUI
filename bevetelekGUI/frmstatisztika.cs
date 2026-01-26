using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bevetelekGUI
{
    public partial class frmstatisztika : Form
    {
        public void adatbetoltes()
        {
            int osszestetel = 0;
            int osszeg = 0;
            dgadatok.Rows.Clear();
            FileStream fs = new FileStream("bevetelek.csv", FileMode.Open);
            StreamReader sr = new StreamReader(fs);
            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine();
                string[] adat = sor.Split(';');
                dgadatok.Rows.Add(adat);
                osszestetel++;
                osszeg = osszeg + Convert.ToInt32(adat[1]);
            }
                lbtetelszam.Text = lbtetelszam.Text + " " + osszestetel.ToString();
                lbosszeg.Text = lbosszeg.Text + " " + osszeg.ToString();
                sr.Close();
                fs.Close();

          
        }
        public frmstatisztika()
        {
            InitializeComponent();
            List<string> honapoklista = new List<string>() { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            foreach (var h in honapoklista)
            {
                cbhonap.Items.Add(h);
            }
        }

        private void frmstatisztika_Load(object sender, EventArgs e)
        {
            adatbetoltes();
            rbosszes.Checked = true;
            lbhonap.Visible = false;
            cbhonap.Visible = false;
        }

        private void rbhavi_CheckedChanged(object sender, EventArgs e)
        {
            lbhonap.Visible = true;
            cbhonap.Visible = true;
        }
    }
}
