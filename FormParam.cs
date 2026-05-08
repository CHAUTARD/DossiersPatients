namespace DossierPatients
{
    public partial class FormParam : Form
    {
        public FormParam()
        {
            InitializeComponent();
        }

        private void BtValider_Click(object sender, EventArgs e)
        {
            // Stocke les valeurs des TextBox dans les variables statiques de Form1
            string sDisque = CbDisque.Text;

            // Sauvegarde les paramètres dans un fichier de configuration
            Properties.Settings.Default.Disque = sDisque;
            Properties.Settings.Default.Save();

            // Met à jour les variables statiques de Form1
            Form1._sDisque = sDisque;

            // Ferme le formulaire de paramètres
            this.Close();
        }
    }
}
