using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bevetelekGUI
{
    public partial class frmfomenu : Form
    {
        public frmfomenu()
        {
            InitializeComponent();
        }

        private void napiBevételekFelviteleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmbevetelrogzites frmbevetelrogzites = new frmbevetelrogzites();
            frmbevetelrogzites.ShowDialog();
        }

        private void statisztikaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmstatisztika frmstatisztika = new frmstatisztika();
            frmstatisztika.ShowDialog();
        }

        private void kilépésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
