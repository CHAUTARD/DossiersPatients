namespace DossierPatients
{
    partial class FormRead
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRead));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            TreeView1 = new TreeView();
            LbNom = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ReadPdf;
            pictureBox1.Location = new Point(13, 2);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(65, 87);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(144, 9);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(618, 44);
            label1.TabIndex = 4;
            label1.Text = "Consultation des fichiers PDF";
            // 
            // TreeView1
            // 
            TreeView1.Location = new Point(12, 115);
            TreeView1.Name = "TreeView1";
            TreeView1.Size = new Size(828, 392);
            TreeView1.TabIndex = 8;
            TreeView1.NodeMouseDoubleClick += TreeView1_NodeMouseDoubleClick;
            // 
            // LbNom
            // 
            LbNom.BorderStyle = BorderStyle.Fixed3D;
            LbNom.Location = new Point(274, 64);
            LbNom.Name = "LbNom";
            LbNom.Size = new Size(408, 35);
            LbNom.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 68);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 6;
            label2.Text = "Nom :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(166, 529);
            label3.Name = "label3";
            label3.Size = new Size(468, 21);
            label3.TabIndex = 9;
            label3.Text = "Penser à coller le mot de passe pour pouvoir ouvrir le fichier";
            // 
            // FormRead
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 559);
            Controls.Add(label3);
            Controls.Add(LbNom);
            Controls.Add(label2);
            Controls.Add(TreeView1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FormRead";
            Text = "Consultation des documents d'un patient";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TreeView TreeView1;
        private Label LbNom;
        private Label label2;
        private Label label3;
    }
}