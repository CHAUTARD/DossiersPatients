using System.Reflection;
using System.Security.Cryptography;

namespace DossierPatients
{
    public partial class Form1 : Form
    {
        // Constante pour le nom du fichier de données du patient
        const string FicEncode = "patient_data.enc";

        // Liste des noms de dossiers à créer pour chaque patient
        public static readonly string[] _nomsDossiers =
        [
            "Autres",
            "Bon_de_Livraison",
            "Compte_rendu",
            "Devis",
            "Questionnaire_Médical",
            "Ordonnance",
            "Stérilisation"
        ];

        // Variables pour stocker les informations du patient
        public static string _sNomPatient = "xXx";
        private static string sPrenomPatient = "xXx";

        // Variable pour stocker le chemin d'accès au dossier du patient
        public static string _Chemin = "xXx";
        internal static string _sDisque = Properties.Settings.Default.Disque;

        public static string SPrenomPatient { get => sPrenomPatient; set => sPrenomPatient = value; }

        public Form1()
        {
            InitializeComponent();

            // Récupérer la version de l'application
            LbCopyRight.Text = $"© Patrick CHAUTARD 2026 - Version {Assembly.GetExecutingAssembly().GetName().Version}";
        }

        private void TbNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Autorise uniquement les chiffres et les touches de contrôle (comme Backspace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore le caractère
            }
        }

        private void BtFind_Click(object sender, EventArgs e)
        {
            // Formate le numéro pour qu'il ait toujours 6 chiffres, en ajoutant des zéros au début si nécessaire
            string? chaine = TbNumero.Text;
            chaine = int.Parse(chaine).ToString("D6");

            // Affiche la chaîne formatée dans la TextBox
            TbNumero.Text = chaine;

            // Découpage de la chaîne en trois parties
            string? partie1 = chaine.Substring(0, 2); // "00"
            string? partie2 = chaine.Substring(2, 2); // "00"
            string? partie3 = chaine.Substring(4, 2); // "42"

            // Efface le contenu de la TextBox de retour
            TbReturn.Clear();

            // Création du répertoire de base s'il n'existe pas
            _Chemin = Path.Combine(_sDisque, "Dossiers_Patients");
            if (!Directory.Exists(_Chemin))
            {
                Directory.CreateDirectory(_Chemin);
                TbReturn.Text = $"Le répertoire de base '{_Chemin}' a été créé." + Environment.NewLine;
            }

            // Construction du chemin d'accès au dossier
            _Chemin = Path.Combine(
                _sDisque,
                "Dossiers_Patients",
                partie1,
                partie2,
                partie3);

            TbReturn.Text += $"Chemin recherché : {_Chemin}" + Environment.NewLine;

            if (Directory.Exists(_Chemin))
            {
                TbReturn.Text += " Le répertoire " + _Chemin + " existe." + Environment.NewLine;
            }
            else
            {
                TbReturn.Text += " Le répertoire n'existe pas." + Environment.NewLine;

                _Chemin = Path.Combine(_sDisque, "Dossiers_Patients", partie1);
                if (!Directory.Exists(_Chemin))
                {
                    Directory.CreateDirectory(_Chemin);
                    TbReturn.Text += $"Le répertoire '{_Chemin}' a été créé." + Environment.NewLine;
                }

                _Chemin = Path.Combine(_Chemin, partie2);
                if (!Directory.Exists(_Chemin))
                {
                    Directory.CreateDirectory(_Chemin);
                    TbReturn.Text += $"Le répertoire '{_Chemin}' a été créé." + Environment.NewLine;
                }

                _Chemin = Path.Combine(_Chemin, partie3);
                if (!Directory.Exists(_Chemin))
                {
                    Directory.CreateDirectory(_Chemin);
                    TbReturn.Text += $"Le répertoire '{_Chemin}' a été créé." + Environment.NewLine;

                    // Demande du nom du patient
                    FormSaisiePatient formSaisiePatient = new FormSaisiePatient();
                    if (formSaisiePatient.ShowDialog() == DialogResult.OK)
                    {
                        _sNomPatient = formSaisiePatient.Nom;
                        SPrenomPatient = formSaisiePatient.Prenom;

                        // Création du fichier de base avec le nom et prénom du patient
                        string? cheminFichier = Path.Combine(_Chemin, FicEncode);

                        // Ecriture des informations du patient dans le fichier
                        // Chiffrer
                        string? sPassword = GenererMotDePassePDF();

                        SecureFile.EncryptPatientData(_sNomPatient, SPrenomPatient, sPassword, cheminFichier);

                        TbReturn.Text += $"Le fichier '{cheminFichier}' a été créé avec les informations du patient." + Environment.NewLine;
                    }

                    // Création du fichier de base
                    CreerSousRepertoires(_Chemin);
                }
            }

            // Récupérer les données du patient et les afficher
            string[] str = GetPatientData();

            if (str[0] != "ERREUR !")
            {
                LbClipboard.Text = str[2];
                Clipboard.SetText(str[2]);

                // Active les boutons de consultation et de sauvegarde
                BtSauver.Enabled = BtConsultation.Enabled = true;
            }
        }

        public static string GenererMotDePassePDF(int longueur = 12)
        {
            const string? caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
            byte[] data = new byte[longueur];
            RandomNumberGenerator.Fill(data);

            char[] resultat = new char[longueur];
            for (int i = 0; i < longueur; i++)
            {
                resultat[i] = caracteres[data[i] % caracteres.Length];
            }
            return new string(resultat);
        }

        private static void CreerSousRepertoires(string cheminParent)
        {
            foreach (string nom in _nomsDossiers)
            {
                string? chemin = Path.Combine(cheminParent, nom);
                if (!Directory.Exists(chemin))
                {
                    Directory.CreateDirectory(chemin);
                }
            }
        }

        private void TbNumero_TextChanged(object sender, EventArgs e)
        {
            // Active ou désactive le bouton selon que la TextBox contient du texte
            if (string.IsNullOrEmpty(TbNumero.Text))
            {
                BtSauver.Enabled = BtConsultation.Enabled = BtFind.Enabled = false;
            }
            else
            {
                BtFind.Enabled = true;
            }
        }

        private string[] GetPatientData()
        {
            string? chemin = Path.Combine(_Chemin, FicEncode);

            if (File.Exists(chemin))
            {
                // Déchiffrer les données du patient
                string[] str = SecureFile.DecryptPatientData(chemin);

                // Afficher les données du patient dans les labels
                _sNomPatient = str[0];
                SPrenomPatient = str[1];
                LbNomPrenom.Text = _sNomPatient + " " + SPrenomPatient;

                return str;
            }
            else
            {
                return ["ERREUR !"];
            }
        }

        private void BtClipboard_Click(object sender, EventArgs e)
        {
            // Copie le texte dans le presse-papier
            if (!string.IsNullOrEmpty(LbClipboard.Text))
                Clipboard.SetText(LbClipboard.Text);
        }

        // Implémentation de la consultation des données du patient
        private void BtConsultation_Click(object sender, EventArgs e)
        {
            FormRead formRead = new FormRead(_sNomPatient, SPrenomPatient, LbClipboard.Text, _Chemin);

            formRead.ShowDialog();
        }

        // Implémentation de la sauvegarde des données du patient
        private void BtSauver_Click(object sender, EventArgs e)
        {
            // Implémentation de la sauvegarde des données du patient
            FormSauver formSauver = new FormSauver(_sNomPatient, SPrenomPatient, LbClipboard.Text, _Chemin, _nomsDossiers);

            formSauver.ShowDialog();
        }

        private void BtParametre_Click(object sender, EventArgs e)
        {
            FormParam formParam = new FormParam();
            formParam.ShowDialog();
        }
    }
}
