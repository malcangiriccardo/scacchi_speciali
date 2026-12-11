using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace scacchi_speciali
{
    public partial class Scelta_giocatori : Form
    {
        public Scelta_giocatori()
        {
            InitializeComponent();
        }
        bool g1, g2;
        private void txt_giocatore_1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_giocatore_1.Text))
            {
                g1 = true;

                Dati_condivisi.giocatore_1 = txt_giocatore_1.Text;
            }
            else
            {
                g1 = false;
            }

            if (g1 && g2)
            {
                btn_inizia.Enabled = true;
            }
            else
            {
                btn_inizia.Enabled = false;
            }
        }

        private void btn_inizia_Click(object sender, EventArgs e)
        {
            scacchiera form1 = new scacchiera();

            this.Hide();

            form1.ShowDialog();

            this.Show();
        }

        private void txt_giocatore_2_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_giocatore_2.Text))
            {
                g2 = true;

                Dati_condivisi.giocatore_2 = txt_giocatore_2.Text;
            }
            else
            {
                g2 = false;
            }

            if (g1 && g2)
            {
                btn_inizia.Enabled = true;
            }
            else
            {
                btn_inizia.Enabled = false;
            } 
        }
    }
}
