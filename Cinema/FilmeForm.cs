using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Cinema
{
    public partial class FilmeForm : Form
    {
        List<Film> lista = new List<Film>();
        private void IncarcaFisier()
        {
            lista.Clear();

            StreamReader streamreader = new StreamReader("Filme.txt");

            streamreader.ReadLine();

            string linie;

            while ((linie = streamreader.ReadLine()) != null)
            {
                if (linie == "")
                {
                    continue;
                }

                lista.Add(new Film(linie));
            }
            streamreader.Close();

            
        }
        public FilmeForm()
        {
            InitializeComponent();

        }


        private void FilmeForm_Load(object sender, EventArgs e)
        {
            IncarcaFisier();
        }

        private void btnAfisare_Click(object sender, EventArgs e)
        {
            
            lstFilme.Items.Clear();
            int nr3D = 0;
            for (int i = 0; i < lista.Count; i++) { 
                lstFilme.Items.Add(lista[i].RandDeLista());
                if (lista[i].in3D == true)
                {
                    nr3D++;
                }
            }
            lblStare.Text = lista.Count + " filme, " + " in 3D";
        }

        private void lstFilme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lstFilme.SelectedIndex != -1)
            {
                int poz=lstFilme.SelectedIndex;
                txtDetalii.Text = lista[poz].Descriere();
            }
        }

        private void txtDetalii_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
