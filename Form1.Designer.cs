namespace DossierPatients
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            BtParametre = new Button();
            label1 = new Label();
            label2 = new Label();
            TbNumero = new TextBox();
            LbNomPrenom = new Label();
            BtFind = new Button();
            TbReturn = new TextBox();
            LbCopyRight = new Label();
            LbClipboard = new Label();
            BtClipboard = new Button();
            label3 = new Label();
            BtConsultation = new Button();
            BtSauver = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.dossier_medical;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(334, 364);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // BtParametre
            // 
            BtParametre.Image = Properties.Resources.parametre;
            BtParametre.Location = new Point(903, 3);
            BtParametre.Margin = new Padding(4);
            BtParametre.Name = "BtParametre";
            BtParametre.Size = new Size(111, 100);
            BtParametre.TabIndex = 1;
            BtParametre.Text = "Paramètres";
            BtParametre.TextImageRelation = TextImageRelation.ImageAboveText;
            BtParametre.UseVisualStyleBackColor = true;
            BtParametre.Click += BtParametre_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(434, 17);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(333, 44);
            label1.TabIndex = 2;
            label1.Text = "Dossier patient";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(363, 113);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(28, 21);
            label2.TabIndex = 3;
            label2.Text = "N°";
            // 
            // TbNumero
            // 
            TbNumero.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TbNumero.Location = new Point(392, 113);
            TbNumero.Margin = new Padding(4);
            TbNumero.MaxLength = 6;
            TbNumero.Name = "TbNumero";
            TbNumero.Size = new Size(105, 29);
            TbNumero.TabIndex = 1;
            TbNumero.TextChanged += TbNumero_TextChanged;
            TbNumero.KeyPress += TbNumero_KeyPress;
            // 
            // LbNomPrenom
            // 
            LbNomPrenom.BorderStyle = BorderStyle.Fixed3D;
            LbNomPrenom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LbNomPrenom.Location = new Point(507, 111);
            LbNomPrenom.Margin = new Padding(4, 0, 4, 0);
            LbNomPrenom.Name = "LbNomPrenom";
            LbNomPrenom.Size = new Size(507, 41);
            LbNomPrenom.TabIndex = 5;
            // 
            // BtFind
            // 
            BtFind.Enabled = false;
            BtFind.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtFind.Image = Properties.Resources.loupe;
            BtFind.Location = new Point(363, 169);
            BtFind.Margin = new Padding(4);
            BtFind.Name = "BtFind";
            BtFind.Size = new Size(161, 57);
            BtFind.TabIndex = 6;
            BtFind.Text = "&Rechercher";
            BtFind.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(BtFind, "Rechercher et créer le patient s'il nexiste pas !");
            BtFind.UseVisualStyleBackColor = true;
            BtFind.Click += BtFind_Click;
            // 
            // TbReturn
            // 
            TbReturn.Location = new Point(365, 250);
            TbReturn.Multiline = true;
            TbReturn.Name = "TbReturn";
            TbReturn.ReadOnly = true;
            TbReturn.Size = new Size(649, 354);
            TbReturn.TabIndex = 7;
            // 
            // LbCopyRight
            // 
            LbCopyRight.AutoSize = true;
            LbCopyRight.Location = new Point(12, 583);
            LbCopyRight.Name = "LbCopyRight";
            LbCopyRight.Size = new Size(79, 21);
            LbCopyRight.TabIndex = 8;
            LbCopyRight.Text = "Copyright";
            // 
            // LbClipboard
            // 
            LbClipboard.BorderStyle = BorderStyle.Fixed3D;
            LbClipboard.Location = new Point(12, 414);
            LbClipboard.Name = "LbClipboard";
            LbClipboard.Size = new Size(240, 36);
            LbClipboard.TabIndex = 10;
            // 
            // BtClipboard
            // 
            BtClipboard.AutoSize = true;
            BtClipboard.Image = Properties.Resources.clipboard;
            BtClipboard.Location = new Point(262, 390);
            BtClipboard.Name = "BtClipboard";
            BtClipboard.Size = new Size(75, 70);
            BtClipboard.TabIndex = 11;
            toolTip1.SetToolTip(BtClipboard, "Copier le mot de passe dans le presse papier");
            BtClipboard.UseVisualStyleBackColor = true;
            BtClipboard.Click += BtClipboard_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 393);
            label3.Name = "label3";
            label3.Size = new Size(194, 21);
            label3.TabIndex = 12;
            label3.Text = "Mot de passe pour les PDF";
            // 
            // BtConsultation
            // 
            BtConsultation.Enabled = false;
            BtConsultation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtConsultation.Image = Properties.Resources.consultation;
            BtConsultation.Location = new Point(673, 169);
            BtConsultation.Margin = new Padding(4);
            BtConsultation.Name = "BtConsultation";
            BtConsultation.Size = new Size(161, 74);
            BtConsultation.TabIndex = 13;
            BtConsultation.Text = "&Consulter";
            BtConsultation.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtConsultation.UseVisualStyleBackColor = true;
            BtConsultation.Click += BtConsultation_Click;
            // 
            // BtSauver
            // 
            BtSauver.Enabled = false;
            BtSauver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtSauver.Image = Properties.Resources.sauvegarde;
            BtSauver.Location = new Point(853, 169);
            BtSauver.Margin = new Padding(4);
            BtSauver.Name = "BtSauver";
            BtSauver.Size = new Size(161, 74);
            BtSauver.TabIndex = 14;
            BtSauver.Text = "&Sauver";
            BtSauver.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(BtSauver, "Ajouter les différants PDF aux dossiers du patient");
            BtSauver.UseVisualStyleBackColor = true;
            BtSauver.Click += BtSauver_Click;
            // 
            // Form1
            // 
            AcceptButton = BtFind;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 612);
            Controls.Add(BtSauver);
            Controls.Add(BtConsultation);
            Controls.Add(label3);
            Controls.Add(BtClipboard);
            Controls.Add(LbClipboard);
            Controls.Add(LbCopyRight);
            Controls.Add(TbReturn);
            Controls.Add(BtFind);
            Controls.Add(LbNomPrenom);
            Controls.Add(TbNumero);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BtParametre);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Dossier des patients";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button BtParametre;
        private Label label1;
        private Label label2;
        private TextBox TbNumero;
        private Label LbNomPrenom;
        private Button BtFind;
        private TextBox TbReturn;
        private Label LbCopyRight;
        private Label LbClipboard;
        private Button BtClipboard;
        private Label label3;
        private Button BtConsultation;
        private Button BtSauver;
        private ToolTip toolTip1;
    }
}
