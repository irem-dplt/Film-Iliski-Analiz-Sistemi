namespace Film_İlişki_Analiz_Sistemi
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
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.lstFilmler = new System.Windows.Forms.ListBox();
            this.lblFilmAdi = new System.Windows.Forms.Label();
            this.lblYil = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lstOyuncular = new System.Windows.Forms.ListBox();
            this.lstYonetmenler = new System.Windows.Forms.ListBox();
            this.btnJsonOlustur = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(63, 52);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(100, 20);
            this.txtArama.TabIndex = 0;
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(63, 78);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 23);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "button1";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // lstFilmler
            // 
            this.lstFilmler.FormattingEnabled = true;
            this.lstFilmler.Location = new System.Drawing.Point(31, 188);
            this.lstFilmler.Name = "lstFilmler";
            this.lstFilmler.Size = new System.Drawing.Size(185, 147);
            this.lstFilmler.TabIndex = 2;
            this.lstFilmler.SelectedIndexChanged += new System.EventHandler(this.lstFilmler_SelectedIndexChanged_1);
            // 
            // lblFilmAdi
            // 
            this.lblFilmAdi.AutoSize = true;
            this.lblFilmAdi.Location = new System.Drawing.Point(608, 66);
            this.lblFilmAdi.Name = "lblFilmAdi";
            this.lblFilmAdi.Size = new System.Drawing.Size(35, 13);
            this.lblFilmAdi.TabIndex = 3;
            this.lblFilmAdi.Text = "label1";
            // 
            // lblYil
            // 
            this.lblYil.AutoSize = true;
            this.lblYil.Location = new System.Drawing.Point(611, 92);
            this.lblYil.Name = "lblYil";
            this.lblYil.Size = new System.Drawing.Size(35, 13);
            this.lblYil.TabIndex = 4;
            this.lblYil.Text = "label1";
            // 
            // lblSlogan
            // 
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.Location = new System.Drawing.Point(611, 118);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(35, 13);
            this.lblSlogan.TabIndex = 5;
            this.lblSlogan.Text = "label1";
            // 
            // lstOyuncular
            // 
            this.lstOyuncular.FormattingEnabled = true;
            this.lstOyuncular.Location = new System.Drawing.Point(577, 188);
            this.lstOyuncular.Name = "lstOyuncular";
            this.lstOyuncular.Size = new System.Drawing.Size(160, 147);
            this.lstOyuncular.TabIndex = 6;
            // 
            // lstYonetmenler
            // 
            this.lstYonetmenler.FormattingEnabled = true;
            this.lstYonetmenler.Location = new System.Drawing.Point(437, 184);
            this.lstYonetmenler.Name = "lstYonetmenler";
            this.lstYonetmenler.Size = new System.Drawing.Size(120, 160);
            this.lstYonetmenler.TabIndex = 7;
            // 
            // btnJsonOlustur
            // 
            this.btnJsonOlustur.Location = new System.Drawing.Point(645, 384);
            this.btnJsonOlustur.Name = "btnJsonOlustur";
            this.btnJsonOlustur.Size = new System.Drawing.Size(75, 23);
            this.btnJsonOlustur.TabIndex = 8;
            this.btnJsonOlustur.Text = "button1";
            this.btnJsonOlustur.UseVisualStyleBackColor = true;
            this.btnJsonOlustur.Click += new System.EventHandler(this.btnJsonOlustur_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnJsonOlustur);
            this.Controls.Add(this.lstYonetmenler);
            this.Controls.Add(this.lstOyuncular);
            this.Controls.Add(this.lblSlogan);
            this.Controls.Add(this.lblYil);
            this.Controls.Add(this.lblFilmAdi);
            this.Controls.Add(this.lstFilmler);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtArama);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.ListBox lstFilmler;
        private System.Windows.Forms.Label lblFilmAdi;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.ListBox lstOyuncular;
        private System.Windows.Forms.ListBox lstYonetmenler;
        private System.Windows.Forms.Button btnJsonOlustur;
    }
}

