namespace DossierPatients
{
    partial class FormParam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormParam));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            CbDisque = new ComboBox();
            BtValider = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.parametre;
            pictureBox1.Location = new Point(15, 17);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(72, 70);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(183, 17);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(329, 44);
            label1.TabIndex = 3;
            label1.Text = "Les paramètres";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 94);
            label2.Name = "label2";
            label2.Size = new Size(275, 21);
            label2.TabIndex = 4;
            label2.Text = "Disque pour les données des patients :";
            // 
            // CbDisque
            // 
            CbDisque.FormattingEnabled = true;
            CbDisque.Items.AddRange(new object[] { "C:", "D:", "E:", "F:", "G:", "H:", "I:", "J:", "K:", "L:", "M:", "N:", "O:", "P:", "Q:", "R:", "S:", "T:", "U:", "V:", "W:", "X:", "Y:", "Z:" });
            CbDisque.Location = new Point(422, 91);
            CbDisque.Name = "CbDisque";
            CbDisque.Size = new Size(121, 29);
            CbDisque.TabIndex = 5;
            CbDisque.Text = "F:";
            // 
            // BtValider
            // 
            BtValider.Image = Properties.Resources.check;
            BtValider.Location = new Point(223, 289);
            BtValider.Name = "BtValider";
            BtValider.Size = new Size(131, 47);
            BtValider.TabIndex = 6;
            BtValider.Text = "&Valider";
            BtValider.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtValider.UseVisualStyleBackColor = true;
            BtValider.Click += BtValider_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 363);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(615, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(378, 17);
            toolStripStatusLabel1.Text = "Les images de ce site son issu de Magnific. https://www.magnific.com";
            // 
            // FormParam
            // 
            AcceptButton = BtValider;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(615, 385);
            Controls.Add(statusStrip1);
            Controls.Add(BtValider);
            Controls.Add(CbDisque);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormParam";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paramètres";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private ComboBox CbDisque;
        private Button BtValider;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}