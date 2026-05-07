using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DossierPatients
{
    public partial class FormSaisiePatient : Form
    {
        public string Nom => TbNom.Text;
        public string Prenom => TbPrenom.Text;

        public FormSaisiePatient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbNom.Text) || string.IsNullOrWhiteSpace(TbPrenom.Text))
            {
                MessageBox.Show("Veuillez saisir le nom et le prénom.", "Champs requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
        }

        private void TbNom_TextChanged(object sender, EventArgs e)
        {
            BtValider.Enabled = !string.IsNullOrWhiteSpace(TbNom.Text) &&
                    !string.IsNullOrWhiteSpace(TbPrenom.Text);
        }

        private void TbPrenom_TextChanged(object sender, EventArgs e)
        {
            BtValider.Enabled = !string.IsNullOrWhiteSpace(TbNom.Text) &&
                    !string.IsNullOrWhiteSpace(TbPrenom.Text);
        }
    }
}
