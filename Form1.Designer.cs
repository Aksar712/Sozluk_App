namespace Sozluk_App
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtKaynak = new System.Windows.Forms.TextBox();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.cmbKaynakDil = new System.Windows.Forms.ComboBox();
            this.cmbHedefDil = new System.Windows.Forms.ComboBox();
            this.btnCevir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtKaynak
            // 
            this.txtKaynak.Location = new System.Drawing.Point(50, 172);
            this.txtKaynak.Name = "txtKaynak";
            this.txtKaynak.Size = new System.Drawing.Size(239, 22);
            this.txtKaynak.TabIndex = 0;
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(407, 172);
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(249, 22);
            this.txtSonuc.TabIndex = 1;
            // 
            // cmbKaynakDil
            // 
            this.cmbKaynakDil.FormattingEnabled = true;
            this.cmbKaynakDil.Location = new System.Drawing.Point(86, 101);
            this.cmbKaynakDil.Name = "cmbKaynakDil";
            this.cmbKaynakDil.Size = new System.Drawing.Size(178, 24);
            this.cmbKaynakDil.TabIndex = 2;
            // 
            // cmbHedefDil
            // 
            this.cmbHedefDil.FormattingEnabled = true;
            this.cmbHedefDil.Location = new System.Drawing.Point(429, 101);
            this.cmbHedefDil.Name = "cmbHedefDil";
            this.cmbHedefDil.Size = new System.Drawing.Size(172, 24);
            this.cmbHedefDil.TabIndex = 3;
            // 
            // btnCevir
            // 
            this.btnCevir.Location = new System.Drawing.Point(255, 262);
            this.btnCevir.Name = "btnCevir";
            this.btnCevir.Size = new System.Drawing.Size(213, 72);
            this.btnCevir.TabIndex = 4;
            this.btnCevir.Text = "Çevir";
            this.btnCevir.UseVisualStyleBackColor = true;
            this.btnCevir.Click += new System.EventHandler(this.btnCevir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(301, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "------>>>>>>>";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(260, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Sözlük uygulamasına hoşgeldiniz \r\n";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCevir);
            this.Controls.Add(this.cmbHedefDil);
            this.Controls.Add(this.cmbKaynakDil);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.txtKaynak);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.ComboBox cmbKaynakDil;
        private System.Windows.Forms.ComboBox cmbHedefDil;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

