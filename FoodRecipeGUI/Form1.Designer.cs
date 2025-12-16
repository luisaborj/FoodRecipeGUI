namespace FoodRecipeGUI
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.cmbRegion = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbxViands = new System.Windows.Forms.ListBox();
            this.txtRecipe = new System.Windows.Forms.Label();
            this.txbxRecipe = new System.Windows.Forms.RichTextBox();
            this.lblLink = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.Location = new System.Drawing.Point(153, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Region";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbRegion
            // 
            this.cmbRegion.FormattingEnabled = true;
            this.cmbRegion.IntegralHeight = false;
            this.cmbRegion.ItemHeight = 16;
            this.cmbRegion.Location = new System.Drawing.Point(406, 95);
            this.cmbRegion.Name = "cmbRegion";
            this.cmbRegion.Size = new System.Drawing.Size(154, 24);
            this.cmbRegion.TabIndex = 1;
            this.cmbRegion.SelectedIndexChanged += new System.EventHandler(this.cmbRegion_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(179, 183);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Viand List";
            // 
            // lbxViands
            // 
            this.lbxViands.FormattingEnabled = true;
            this.lbxViands.ItemHeight = 16;
            this.lbxViands.Location = new System.Drawing.Point(393, 176);
            this.lbxViands.Name = "lbxViands";
            this.lbxViands.Size = new System.Drawing.Size(167, 36);
            this.lbxViands.TabIndex = 3;
            this.lbxViands.SelectedIndexChanged += new System.EventHandler(this.lbxVIands_SelectedIndexChanged);
            // 
            // txtRecipe
            // 
            this.txtRecipe.AutoSize = true;
            this.txtRecipe.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.txtRecipe.Location = new System.Drawing.Point(315, 282);
            this.txtRecipe.Name = "txtRecipe";
            this.txtRecipe.Size = new System.Drawing.Size(92, 29);
            this.txtRecipe.TabIndex = 4;
            this.txtRecipe.Text = "Recipe";
            this.txtRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecipe.Click += new System.EventHandler(this.label3_Click);
            // 
            // txbxRecipe
            // 
            this.txbxRecipe.Location = new System.Drawing.Point(217, 326);
            this.txbxRecipe.Name = "txbxRecipe";
            this.txbxRecipe.Size = new System.Drawing.Size(293, 134);
            this.txbxRecipe.TabIndex = 5;
            this.txbxRecipe.Text = "";
            this.txbxRecipe.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // lblLink
            // 
            this.lblLink.AutoSize = true;
            this.lblLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblLink.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblLink.Location = new System.Drawing.Point(167, 488);
            this.lblLink.Name = "lblLink";
            this.lblLink.Size = new System.Drawing.Size(146, 20);
            this.lblLink.TabIndex = 6;
            this.lblLink.TabStop = true;
            this.lblLink.Text = "LINK  OF VIANDS";
            this.lblLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1089, 577);
            this.Controls.Add(this.lblLink);
            this.Controls.Add(this.txbxRecipe);
            this.Controls.Add(this.txtRecipe);
            this.Controls.Add(this.lbxViands);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbRegion);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbRegion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbxViands;
        private System.Windows.Forms.Label txtRecipe;
        private System.Windows.Forms.RichTextBox txbxRecipe;
        private System.Windows.Forms.LinkLabel lblLink;
    }
}

