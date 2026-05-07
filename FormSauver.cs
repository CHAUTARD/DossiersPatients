using System.Windows.Forms;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;

namespace DossierPatients
{
    public partial class FormSauver : Form
    {
        private readonly string _sNomPatient;
        private readonly string _sPrenomPatient;
        private readonly string _sPassword;
        private readonly string _sChemin;
        private readonly string[] _nomsDossiers;
        

        public FormSauver(string sNomPatient, string sPrenomPatient, string sPassword, string sChemin, string[] nomsDossiers)
        {
            _sNomPatient = sNomPatient;
            _sPrenomPatient = sPrenomPatient;
            _sPassword = sPassword;
            _sChemin = sChemin;
            _nomsDossiers = nomsDossiers;

            InitializeComponent();

            // Affiche le nom complet du patient dans le label
            LbNom.Text = _sNomPatient + " " + _sPrenomPatient;

            // Affiche les informations du patient dans les labels
            RadioButton1.Text = _nomsDossiers[0];
            RadioButton2.Text = _nomsDossiers[1];
            RadioButton3.Text = _nomsDossiers[2];
            RadioButton4.Text = _nomsDossiers[3];
            RadioButton5.Text = _nomsDossiers[4];
            RadioButton6.Text = _nomsDossiers[5];
            RadioButton7.Text = _nomsDossiers[6];
        }

        private void BtParcourir_Click(object sender, EventArgs e)
        {
            // 1. Création de la boîte de dialogue
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                // 2. Configuration du titre
                dialog.Title = "Sélectionnez un fichier PDF";
                dialog.Filter = "Fichiers PDF (*.pdf)|*.pdf|Tous les fichiers (*.*)|*.*";
                // Explication du format Filter : "Nom Affiché|Extension|Nom Affiché|Extension"

                // 3. Options supplémentaires
                dialog.CheckFileExists = true; // Empêche de sélectionner un fichier inexistant
                dialog.Multiselect = false;    // Force la sélection d'un seul fichier

                // 4. Ouverture
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // 2. Récupérer le chemin complet
                    string cheminComplet = dialog.FileName;

                    // 3. Extraire UNIQUEMENT le nom du fichier
                    string nomFichier = Path.GetFileName(cheminComplet);

                    // Vérification de l'extension (sécurité supplémentaire)
                    if (nomFichier.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        LbFichier.Text = cheminComplet;
                        LbFichier.Tag = nomFichier; // Stocke le nom du fichier dans la propriété Tag pour une utilisation ultérieure
                        BtSauver.Enabled = RadioButtonChecked(); // Active le bouton de sauvegarde
                    }
                }
                else
                {
                    Console.WriteLine("Annulation de la sélection.");
                }
            }
        }

        private bool RadioButtonChecked()
        {
            var tousLesRadios = new[] { RadioButton1, RadioButton2, RadioButton3, RadioButton4, RadioButton5, RadioButton6, RadioButton7 };
            return tousLesRadios.Any(rb => rb.Checked);
        }

        private void BtSauver_Click(object sender, EventArgs e)
        {
            RadioButton[] tousLesRadios = [RadioButton1, RadioButton2, RadioButton3, RadioButton4, RadioButton5, RadioButton6, RadioButton7];

            // 2. Chercher celui qui est coché (ShouldReturn le premier trouvé ou null)
#pragma warning disable CS8600 // Conversion de littéral ayant une valeur null ou d'une éventuelle valeur null en type non-nullable.
            RadioButton selectionne = tousLesRadios.FirstOrDefault(static rb => rb.Checked);
#pragma warning restore CS8600 // Conversion de littéral ayant une valeur null ou d'une éventuelle valeur null en type non-nullable.

            if (selectionne == null || selectionne.Text == null)
            {
                MessageBox.Show("Aucune option n'est sélectionnée.");
            }
            else
            {
                // Succès : On récupère le texte ou la valeur
                string texteSelectionne = selectionne.Text;

                try
                {
                    string fileInputPath = LbFichier.Text;
                    PdfDocument document = PdfReader.Open(fileInputPath, PdfDocumentOpenMode.Modify);
                    PdfSecuritySettings securitySettings = document.SecuritySettings;

                    //set user password to pdf file
                    securitySettings.UserPassword = _sPassword;

                    //set owner password to pdf file
                    securitySettings.OwnerPassword = "changeOnInstall";

                    securitySettings.PermitAnnotations = false;
                    securitySettings.PermitAssembleDocument = false;
                    securitySettings.PermitExtractContent = false;
                    securitySettings.PermitFormsFill = true;
                    securitySettings.PermitFullQualityPrint = false;
                    securitySettings.PermitModifyDocument = true;
                    securitySettings.PermitPrint = false;

                    //Save password protected file
                    String sChemin = Path.Combine(_sChemin, texteSelectionne, LbFichier.Tag.ToString());
                    document.Save(sChemin);

                    MessageBox.Show("Fichier sauvegardé avec succès dans : " + sChemin);

                    // Effacer le contenu pour exportation d'un nouveau fichier
                    LbFichier.Text = "";
                    RadioButton1.Checked = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                    Console.WriteLine("Erreur : " + ex.Message);
                }
            }
        }
        private class PdfStandardEncryption
        {
            private byte[] bytes1;
            private byte[] bytes2;
            private object aLGORITHM_AES_256;
            private object value;

            public PdfStandardEncryption(byte[] bytes1, byte[] bytes2, object aLGORITHM_AES_256, object value)
            {
                this.bytes1 = bytes1;
                this.bytes2 = bytes2;
                this.aLGORITHM_AES_256 = aLGORITHM_AES_256;
                this.value = value;
            }
        }
    }
}
