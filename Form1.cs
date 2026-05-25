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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Filmek
{
    public partial class Form1 : Form
    {
        List<Filmek> filmek = new List<Filmek>();
        public Form1()
        {
            InitializeComponent();
        }

        private void kilépésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonBetoltes_Click(object sender, EventArgs e)
        {

            string[] sorok = File.ReadAllLines("filmek.txt");

            for (int i = 1; i < sorok.Length; i++)
            {
                Filmek film = new Filmek(sorok[i]);

                filmek.Add(film);

                listBox1.Items.Add(film.Cim);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            Filmek film = filmek[index];

            textBoxCim.Text = film.Cim;
            textBoxRendezo.Text = film.Rendezo;
            textBoxMufaj.Text = film.Mufaj;
            textBoxEv.Text = film.Ev.ToString();
            textBoxErtekeles.Text = film.Ertekeles.ToString();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton1.Checked)
            {
                int db = filmek.Count(f => f.Ev < 1970);
                label1.Text = "1970 előtt készült filmek száma: " + db;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                int db = filmek.Count(f => f.Ev >= 1970);
                label1.Text = "1970-től készült filmek száma: " + db;
            }
        }
    }
}

    
    
    

