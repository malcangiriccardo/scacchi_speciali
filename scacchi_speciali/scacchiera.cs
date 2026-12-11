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
    public partial class scacchiera : Form
    {

        Random dado = new Random();
        public scacchiera()
        {
            InitializeComponent();
        }

        private void btn_dado_Click(object sender, EventArgs e)
        {
            
            int valore = dado.Next(1, 7);

            switch (valore)
            {
                case 1:
                    pcb_dado.Image = Properties.Resources.dice1;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;

                case 2:
                    pcb_dado.Image = Properties.Resources.dice2;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;

                case 3:
                    pcb_dado.Image = Properties.Resources.dice3;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;

                case 4:
                    pcb_dado.Image = Properties.Resources.dice4;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;

                case 5:
                    pcb_dado.Image = Properties.Resources.dice5;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;

                case 6:
                    pcb_dado.Image = Properties.Resources.dice6;
                    lbl_dado.Text = Convert.ToString(valore);
                    break;
            }
            
        }

        private void btn_indietro_Click(object sender, EventArgs e)
        {
            Scelta_giocatori form2 = new Scelta_giocatori();

            this.Hide();

            form2.ShowDialog();

            this.Show();
        }
    }
}
