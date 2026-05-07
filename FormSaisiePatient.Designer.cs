namespace DossierPatients
{
    partial class FormSaisiePatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSaisiePatient));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            TbNom = new TextBox();
            TbPrenom = new TextBox();
            label2 = new Label();
            BtValider = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.patient;
            pictureBox1.Location = new Point(9, 18);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 172);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(202, 31);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 1;
            label1.Text = "Nom :";
            // 
            // TbNom
            // 
            TbNom.Location = new Point(272, 23);
            TbNom.Name = "TbNom";
            TbNom.Size = new Size(392, 29);
            TbNom.TabIndex = 2;
            TbNom.TextChanged += TbNom_TextChanged;
            // 
            // TbPrenom
            // 
            TbPrenom.Location = new Point(272, 74);
            TbPrenom.Name = "TbPrenom";
            TbPrenom.Size = new Size(392, 29);
            TbPrenom.TabIndex = 4;
            TbPrenom.TextChanged += TbPrenom_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 82);
            label2.Name = "label2";
            label2.Size = new Size(72, 21);
            label2.TabIndex = 3;
            label2.Text = "Prénom :";
            // 
            // BtValider
            // 
            BtValider.Enabled = false;
            BtValider.Image = Properties.Resources.check;
            BtValider.Location = new Point(351, 136);
            BtValider.Name = "BtValider";
            BtValider.Size = new Size(111, 54);
            BtValider.TabIndex = 5;
            BtValider.Text = "Valider";
            BtValider.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtValider.UseVisualStyleBackColor = true;
            BtValider.Click += button1_Click;
            // 
            // FormSaisiePatient
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(696, 206);
            Controls.Add(BtValider);
            Controls.Add(TbPrenom);
            Controls.Add(label2);
            Controls.Add(TbNom);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSaisiePatient";
            Text = "Saisie des informations du Patient";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox TbNom;
        private TextBox TbPrenom;
        private Label label2;
        private Button BtValider;
    }
}