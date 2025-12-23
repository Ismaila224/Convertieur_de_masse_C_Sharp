using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Convertieur_d_unité
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //La liste des choix possible pour l'unité de depart 
            cmbValeur1.Items.Add("Kg");
            cmbValeur1.Items.Add("g");
            cmbValeur1.Items.Add("t");
            cmbValeur1.Items.Add("(Mg)");
            //La liste des choix possible pour l'unité finale
            cmbValeur2.Items.Add("g");
            cmbValeur2.Items.Add("Kg");
            cmbValeur2.Items.Add("t");
            cmbValeur2.Items.Add("(Mg)");
            //Permmet à l'utilisateur de choisir que parmis les choix disponible, l'empecher de saisir le choix
            cmbValeur1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbValeur2.DropDownStyle = ComboBoxStyle.DropDownList;
            //Permet d'afficher un choix par defaux et qui est le premier choix
            cmbValeur1.SelectedIndex = 0;
            cmbValeur2.SelectedIndex = 0;
           
            
        }
        //Méthode de conversion
        private void convertir()
        {
            if (txtSaisie.Text != "")
            {
                
                if (cmbValeur1.SelectedIndex == 0 && cmbValeur2.SelectedIndex == 0)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 * 1000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 0 && cmbValeur2.SelectedIndex == 1)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 0 && cmbValeur2.SelectedIndex == 2)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / 1000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 0 && cmbValeur2.SelectedIndex == 3)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / 1000000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 1 && cmbValeur2.SelectedIndex == 0)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 1 && cmbValeur2.SelectedIndex == 1)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / 1000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 1 && cmbValeur2.SelectedIndex == 2)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / 1000000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 1 && cmbValeur2.SelectedIndex == 3)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 * 1000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 2 && cmbValeur2.SelectedIndex == 0)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 * 1000 * 1000;
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 2 && cmbValeur2.SelectedIndex == 1)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 * 1000;
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 2 && cmbValeur2.SelectedIndex == 2)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1;
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 2 && cmbValeur2.SelectedIndex == 3)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 * 1000 * 1000 * 1000;
                    txtResultat.Text = result.ToString();
                }
                else if (cmbValeur1.SelectedIndex == 3 && cmbValeur2.SelectedIndex == 0)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / 1000;
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 3 && cmbValeur2.SelectedIndex == 1)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / (1000 * 1000);
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 3 && cmbValeur2.SelectedIndex == 2)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1 / (1000 * 1000 * 1000);
                    txtResultat.Text = result.ToString();

                }
                else if (cmbValeur1.SelectedIndex == 3 && cmbValeur2.SelectedIndex == 3)
                {
                    double val1 = double.Parse(txtSaisie.Text);
                    double result = val1;
                    txtResultat.Text = result.ToString();
                }
            }
            else {
                    txtResultat.Text = "0"; 
                  }
        }

        //Évènement déclenché lors du changement de l'unité de depart
        private void cmbValeur1_SelectedIndexChanged(object sender, EventArgs e)
        {
            convertir();
        }
        //Évènement déclenché lors du changement de l'unité finale
        private void cmbValeur2_SelectedIndexChanged(object sender, EventArgs e)
        {
            convertir();
        }
        //Évènement déclenché lors de la saisie de la valeur à convertir
        private void txtSaisie_TextChanged(object sender, EventArgs e)
        {
            convertir();
        }
        //Évènement déclenché lors du clic sur le bouton quitter
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
