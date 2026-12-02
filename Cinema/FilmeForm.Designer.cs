namespace Cinema
{
    partial class FilmeForm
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
            this.lstFilme = new System.Windows.Forms.ListBox();
            this.btnAfisare = new System.Windows.Forms.Button();
            this.lblStare = new System.Windows.Forms.Label();
            this.txtDetalii = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lstFilme
            // 
            this.lstFilme.FormattingEnabled = true;
            this.lstFilme.Location = new System.Drawing.Point(431, 79);
            this.lstFilme.Name = "lstFilme";
            this.lstFilme.Size = new System.Drawing.Size(357, 173);
            this.lstFilme.TabIndex = 0;
            this.lstFilme.SelectedIndexChanged += new System.EventHandler(this.lstFilme_SelectedIndexChanged);
            // 
            // btnAfisare
            // 
            this.btnAfisare.Location = new System.Drawing.Point(431, 273);
            this.btnAfisare.Name = "btnAfisare";
            this.btnAfisare.Size = new System.Drawing.Size(132, 34);
            this.btnAfisare.TabIndex = 1;
            this.btnAfisare.Text = "Afisare";
            this.btnAfisare.UseVisualStyleBackColor = true;
            this.btnAfisare.Click += new System.EventHandler(this.btnAfisare_Click);
            // 
            // lblStare
            // 
            this.lblStare.AutoSize = true;
            this.lblStare.Location = new System.Drawing.Point(428, 50);
            this.lblStare.Name = "lblStare";
            this.lblStare.Size = new System.Drawing.Size(0, 13);
            this.lblStare.TabIndex = 2;
            // 
            // txtDetalii
            // 
            this.txtDetalii.Location = new System.Drawing.Point(265, 79);
            this.txtDetalii.Multiline = true;
            this.txtDetalii.Name = "txtDetalii";
            this.txtDetalii.ReadOnly = true;
            this.txtDetalii.Size = new System.Drawing.Size(149, 173);
            this.txtDetalii.TabIndex = 3;
            this.txtDetalii.TextChanged += new System.EventHandler(this.txtDetalii_TextChanged);
            // 
            // FilmeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtDetalii);
            this.Controls.Add(this.lblStare);
            this.Controls.Add(this.btnAfisare);
            this.Controls.Add(this.lstFilme);
            this.Name = "FilmeForm";
            this.Text = "FilmeForm";
            this.Load += new System.EventHandler(this.FilmeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstFilme;
        private System.Windows.Forms.Button btnAfisare;
        private System.Windows.Forms.Label lblStare;
        private System.Windows.Forms.TextBox txtDetalii;
    }
}