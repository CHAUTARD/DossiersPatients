namespace DossierPatients
{
    partial class FormSauver
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSauver));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            LbNom = new Label();
            RadioButton5 = new RadioButton();
            RadioButton6 = new RadioButton();
            RadioButton7 = new RadioButton();
            groupBox1 = new GroupBox();
            RadioButton1 = new RadioButton();
            RadioButton2 = new RadioButton();
            RadioButton4 = new RadioButton();
            RadioButton3 = new RadioButton();
            folderBrowserDialog1 = new FolderBrowserDialog();
            label4 = new Label();
            BtParcourir = new Button();
            LbFichier = new Label();
            BtSauver = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.sauvegarde;
            pictureBox1.Location = new Point(13, 20);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(72, 70);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(170, 20);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(496, 44);
            label1.TabIndex = 3;
            label1.Text = "Sauver un document PDF";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(186, 82);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 4;
            label2.Text = "Nom :";
            // 
            // LbNom
            // 
            LbNom.BorderStyle = BorderStyle.Fixed3D;
            LbNom.Location = new Point(258, 80);
            LbNom.Name = "LbNom";
            LbNom.Size = new Size(408, 35);
            LbNom.TabIndex = 5;
            // 
            // RadioButton5
            // 
            RadioButton5.AutoSize = true;
            RadioButton5.Location = new Point(6, 155);
            RadioButton5.Name = "RadioButton5";
            RadioButton5.Size = new Size(119, 25);
            RadioButton5.TabIndex = 10;
            RadioButton5.Text = "radioButton5";
            RadioButton5.UseVisualStyleBackColor = true;
            // 
            // RadioButton6
            // 
            RadioButton6.AutoSize = true;
            RadioButton6.Location = new Point(6, 186);
            RadioButton6.Name = "RadioButton6";
            RadioButton6.Size = new Size(119, 25);
            RadioButton6.TabIndex = 11;
            RadioButton6.Text = "radioButton6";
            RadioButton6.UseVisualStyleBackColor = true;
            // 
            // RadioButton7
            // 
            RadioButton7.AutoSize = true;
            RadioButton7.Location = new Point(6, 217);
            RadioButton7.Name = "RadioButton7";
            RadioButton7.Size = new Size(119, 25);
            RadioButton7.TabIndex = 12;
            RadioButton7.Text = "radioButton7";
            RadioButton7.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(RadioButton6);
            groupBox1.Controls.Add(RadioButton7);
            groupBox1.Controls.Add(RadioButton1);
            groupBox1.Controls.Add(RadioButton5);
            groupBox1.Controls.Add(RadioButton2);
            groupBox1.Controls.Add(RadioButton4);
            groupBox1.Controls.Add(RadioButton3);
            groupBox1.Location = new Point(33, 142);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(322, 268);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Type de fichier";
            // 
            // RadioButton1
            // 
            RadioButton1.AutoSize = true;
            RadioButton1.Checked = true;
            RadioButton1.Location = new Point(6, 31);
            RadioButton1.Name = "RadioButton1";
            RadioButton1.Size = new Size(119, 25);
            RadioButton1.TabIndex = 6;
            RadioButton1.TabStop = true;
            RadioButton1.Text = "radioButton1";
            RadioButton1.UseVisualStyleBackColor = true;
            // 
            // RadioButton2
            // 
            RadioButton2.AutoSize = true;
            RadioButton2.Location = new Point(6, 62);
            RadioButton2.Name = "RadioButton2";
            RadioButton2.Size = new Size(119, 25);
            RadioButton2.TabIndex = 7;
            RadioButton2.Text = "radioButton2";
            RadioButton2.UseVisualStyleBackColor = true;
            // 
            // RadioButton4
            // 
            RadioButton4.AutoSize = true;
            RadioButton4.Location = new Point(6, 124);
            RadioButton4.Name = "RadioButton4";
            RadioButton4.Size = new Size(119, 25);
            RadioButton4.TabIndex = 9;
            RadioButton4.Text = "radioButton4";
            RadioButton4.UseVisualStyleBackColor = true;
            // 
            // RadioButton3
            // 
            RadioButton3.AutoSize = true;
            RadioButton3.Location = new Point(6, 93);
            RadioButton3.Name = "RadioButton3";
            RadioButton3.Size = new Size(119, 25);
            RadioButton3.TabIndex = 8;
            RadioButton3.Text = "radioButton3";
            RadioButton3.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(412, 185);
            label4.Name = "label4";
            label4.Size = new Size(137, 21);
            label4.TabIndex = 14;
            label4.Text = "Fichier à exporter :";
            // 
            // BtParcourir
            // 
            BtParcourir.Image = Properties.Resources.FindFile;
            BtParcourir.Location = new Point(583, 142);
            BtParcourir.Name = "BtParcourir";
            BtParcourir.Size = new Size(93, 106);
            BtParcourir.TabIndex = 15;
            BtParcourir.Text = "Parcourir";
            BtParcourir.TextImageRelation = TextImageRelation.ImageAboveText;
            BtParcourir.UseVisualStyleBackColor = true;
            BtParcourir.Click += BtParcourir_Click;
            // 
            // LbFichier
            // 
            LbFichier.BorderStyle = BorderStyle.Fixed3D;
            LbFichier.Location = new Point(373, 266);
            LbFichier.Name = "LbFichier";
            LbFichier.Size = new Size(403, 41);
            LbFichier.TabIndex = 16;
            // 
            // BtSauver
            // 
            BtSauver.Enabled = false;
            BtSauver.Image = Properties.Resources.SaveFile;
            BtSauver.ImageAlign = ContentAlignment.MiddleLeft;
            BtSauver.Location = new Point(513, 332);
            BtSauver.Name = "BtSauver";
            BtSauver.Size = new Size(133, 78);
            BtSauver.TabIndex = 17;
            BtSauver.Text = "&Sauver";
            BtSauver.TextAlign = ContentAlignment.MiddleRight;
            BtSauver.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtSauver.UseVisualStyleBackColor = true;
            BtSauver.Click += BtSauver_Click;
            // 
            // FormSauver
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 425);
            Controls.Add(BtSauver);
            Controls.Add(LbFichier);
            Controls.Add(BtParcourir);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(LbNom);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "FormSauver";
            Text = "Sauver un fichier PDF patient";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label LbNom;

        private GroupBox groupBox1;
        private RadioButton RadioButton1;
        private RadioButton RadioButton2;
        private RadioButton RadioButton3;
        private RadioButton RadioButton4;
        private RadioButton RadioButton5;
        private RadioButton RadioButton6;
        private RadioButton RadioButton7;
        private FolderBrowserDialog folderBrowserDialog1;
        private Label label4;
        private Button BtParcourir;
        private Label LbFichier;
        private Button BtSauver;
    }
}