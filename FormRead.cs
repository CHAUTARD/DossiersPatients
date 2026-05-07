using System.Diagnostics;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DossierPatients
{
    public partial class FormRead : Form
    {
        private readonly string _sNomPatient;
        private readonly string _sPrenomPatient;
        private readonly string _sPassword;
        private readonly string _sChemin;

        public FormRead(string sNomPatient, string sPrenomPatient, string sPassword, string sChemin)
        {
            _sNomPatient = sNomPatient;
            _sPrenomPatient = sPrenomPatient;
            _sPassword = sPassword;
            _sChemin = sChemin;

            InitializeComponent();

            // Affiche le nom complet du patient dans le label
            LbNom.Text = _sNomPatient + " " + _sPrenomPatient;

            // Charger et tout ouvrir immédiatement
            ChargerEtOuvrirTout(_sChemin); // Changez le chemin ici
        }

        private void ChargerEtOuvrirTout(string rootPath)
        {
            try
            {
                TreeView1.BeginUpdate(); // Bloquer le rafraîchissement visuel pendant le chargement

                TreeNode racine = new TreeNode(rootPath, 0, 1);
                racine.Tag = rootPath;
                TreeView1.Nodes.Add(racine);

                // Charger récursivement TOUS les enfants
                // Note: Cette méthode charge tout en mémoire sans attendre le clic
                ChargerRecursivement(racine, rootPath);

                // Tout déployer
                racine.ExpandAll();

                TreeView1.EndUpdate(); // Débloquer le rafraîchissement
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
                TreeView1.EndUpdate();
            }
        }

        private void ChargerRecursivement(TreeNode node, string path)
        {
            try
            {
                // Charger les dossiers
                string[] dossiers = Directory.GetDirectories(path);
                foreach (string dossier in dossiers)
                {
                    TreeNode nodeDossier = new TreeNode(Path.GetFileName(dossier), 0, 1);
                    nodeDossier.Tag = dossier;
                    node.Nodes.Add(nodeDossier);

                    // Appel récursif pour charger les sous-dossiers immédiatement
                    ChargerRecursivement(nodeDossier, dossier);
                }

                // Charger les fichiers
                string[] fichiers = Directory.GetFiles(path);
                foreach (string fichier in fichiers)
                {
                    int imgIdx = 2; // Index icône fichier
                    if (Path.GetExtension(fichier).ToLower() == ".pdf") imgIdx = 2; // Exemple

                    TreeNode nodeFichier = new TreeNode(Path.GetFileName(fichier), imgIdx, imgIdx);
                    nodeFichier.Tag = fichier;
                    node.Nodes.Add(nodeFichier);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Ignorer les dossiers sans accès
            }
            catch (Exception)
            {
                // Ignorer les autres erreurs
            }
        }

        private void TreeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            // Vérifier si c'est un nœud de fichier
            if (e.Node.Tag != null && e.Node.Tag is string cheminFichier)
            {
                if (System.IO.File.Exists(cheminFichier) && cheminFichier.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    // Copier le mot de passe dans le presse-papiers
                    Clipboard.SetText(_sPassword); 

                    try
                    {
                        // Ouvre le fichier avec l'application par défaut
                        Process.Start(new ProcessStartInfo(cheminFichier)
                        {
                            UseShellExecute = true // Nécessaire pour ouvrir avec l'application associée
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Impossible d'ouvrir le fichier : {ex.Message}");
                    }
                }
            }
        }
    }
}
