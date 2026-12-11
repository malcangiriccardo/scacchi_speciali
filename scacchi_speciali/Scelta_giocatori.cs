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
            }
            else
            {
                g1 = false;
            }
        }

        private void txt_giocatore_2_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_giocatore_2.Text))
            {
                g2 = true;
            }
            else
            {
                g2 = false;
            }
        }
    }
}
