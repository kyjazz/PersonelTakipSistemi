namespace Proje_1
{
    partial class frmAnaSayfa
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAnaSayfa));
            this.btnDepartmanlar = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.btnPersonelListele = new System.Windows.Forms.Button();
            this.btnMaasZamlari = new System.Windows.Forms.Button();
            this.btnPrim = new System.Windows.Forms.Button();
            this.btnMesaiEkle = new System.Windows.Forms.Button();
            this.btnMesailer = new System.Windows.Forms.Button();
            this.btnizinHareketListele = new System.Windows.Forms.Button();
            this.panelislemler = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.panelFormlar = new System.Windows.Forms.Panel();
            this.panelislemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDepartmanlar
            // 
            this.btnDepartmanlar.FlatAppearance.BorderSize = 0;
            this.btnDepartmanlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepartmanlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDepartmanlar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDepartmanlar.ImageKey = "department.png";
            this.btnDepartmanlar.ImageList = this.ımageList1;
            this.btnDepartmanlar.Location = new System.Drawing.Point(4, 48);
            this.btnDepartmanlar.Name = "btnDepartmanlar";
            this.btnDepartmanlar.Size = new System.Drawing.Size(193, 43);
            this.btnDepartmanlar.TabIndex = 0;
            this.btnDepartmanlar.Text = "Departmanlar Sayfası";
            this.btnDepartmanlar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDepartmanlar.UseVisualStyleBackColor = true;
            this.btnDepartmanlar.Click += new System.EventHandler(this.btnDepartmanlar_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "department.png");
            this.ımageList1.Images.SetKeyName(1, "add-user-group-woman-man.png");
            this.ımageList1.Images.SetKeyName(2, "align-right.png");
            this.ımageList1.Images.SetKeyName(3, "cash-in-hand (1).png");
            this.ımageList1.Images.SetKeyName(4, "time-card.png");
            this.ımageList1.Images.SetKeyName(5, "every-three-hours.png");
            this.ımageList1.Images.SetKeyName(6, "money.png");
            this.ımageList1.Images.SetKeyName(7, "menu.png");
            this.ımageList1.Images.SetKeyName(8, "leave.png");
            this.ımageList1.Images.SetKeyName(9, "white.png");
            this.ımageList1.Images.SetKeyName(10, "bullish.png");
            this.ımageList1.Images.SetKeyName(11, "240_F_204256859_J6dhyG3GwnHkxZ5l1UgrGtlNIDgMcQBl.jpg");
            this.ımageList1.Images.SetKeyName(12, "4856011.png");
            this.ımageList1.Images.SetKeyName(13, "1-menu.png");
            this.ımageList1.Images.SetKeyName(14, "2.png");
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.FlatAppearance.BorderSize = 0;
            this.btnPersonelEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelEkle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPersonelEkle.ImageKey = "2.png";
            this.btnPersonelEkle.ImageList = this.ımageList1;
            this.btnPersonelEkle.Location = new System.Drawing.Point(4, 110);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(193, 43);
            this.btnPersonelEkle.TabIndex = 0;
            this.btnPersonelEkle.Text = "Personel Ekleme Sayfası";
            this.btnPersonelEkle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPersonelEkle.UseVisualStyleBackColor = true;
            this.btnPersonelEkle.Click += new System.EventHandler(this.btnPersonelEkle_Click);
            // 
            // btnPersonelListele
            // 
            this.btnPersonelListele.FlatAppearance.BorderSize = 0;
            this.btnPersonelListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelListele.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelListele.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPersonelListele.ImageKey = "align-right.png";
            this.btnPersonelListele.ImageList = this.ımageList1;
            this.btnPersonelListele.Location = new System.Drawing.Point(4, 172);
            this.btnPersonelListele.Name = "btnPersonelListele";
            this.btnPersonelListele.Size = new System.Drawing.Size(193, 43);
            this.btnPersonelListele.TabIndex = 0;
            this.btnPersonelListele.Text = "Personel İşlemleri";
            this.btnPersonelListele.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPersonelListele.UseVisualStyleBackColor = true;
            this.btnPersonelListele.Click += new System.EventHandler(this.btnPersonelListele_Click);
            // 
            // btnMaasZamlari
            // 
            this.btnMaasZamlari.FlatAppearance.BorderSize = 0;
            this.btnMaasZamlari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaasZamlari.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMaasZamlari.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMaasZamlari.ImageKey = "bullish.png";
            this.btnMaasZamlari.ImageList = this.ımageList1;
            this.btnMaasZamlari.Location = new System.Drawing.Point(4, 234);
            this.btnMaasZamlari.Name = "btnMaasZamlari";
            this.btnMaasZamlari.Size = new System.Drawing.Size(193, 44);
            this.btnMaasZamlari.TabIndex = 0;
            this.btnMaasZamlari.Text = "Maaş Zamları";
            this.btnMaasZamlari.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMaasZamlari.UseVisualStyleBackColor = true;
            this.btnMaasZamlari.Click += new System.EventHandler(this.btnMaasZamlari_Click);
            // 
            // btnPrim
            // 
            this.btnPrim.FlatAppearance.BorderSize = 0;
            this.btnPrim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrim.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPrim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrim.ImageKey = "money.png";
            this.btnPrim.ImageList = this.ımageList1;
            this.btnPrim.Location = new System.Drawing.Point(4, 421);
            this.btnPrim.Name = "btnPrim";
            this.btnPrim.Size = new System.Drawing.Size(193, 43);
            this.btnPrim.TabIndex = 1;
            this.btnPrim.Text = "Primler";
            this.btnPrim.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrim.UseVisualStyleBackColor = true;
            this.btnPrim.Click += new System.EventHandler(this.btnPrim_Click);
            // 
            // btnMesaiEkle
            // 
            this.btnMesaiEkle.FlatAppearance.BorderSize = 0;
            this.btnMesaiEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesaiEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMesaiEkle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMesaiEkle.ImageKey = "time-card.png";
            this.btnMesaiEkle.ImageList = this.ımageList1;
            this.btnMesaiEkle.Location = new System.Drawing.Point(4, 297);
            this.btnMesaiEkle.Name = "btnMesaiEkle";
            this.btnMesaiEkle.Size = new System.Drawing.Size(193, 43);
            this.btnMesaiEkle.TabIndex = 2;
            this.btnMesaiEkle.Text = "Mesai Ekle";
            this.btnMesaiEkle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMesaiEkle.UseVisualStyleBackColor = true;
            this.btnMesaiEkle.Click += new System.EventHandler(this.btnMesaiEkle_Click);
            // 
            // btnMesailer
            // 
            this.btnMesailer.FlatAppearance.BorderSize = 0;
            this.btnMesailer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesailer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMesailer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMesailer.ImageKey = "every-three-hours.png";
            this.btnMesailer.ImageList = this.ımageList1;
            this.btnMesailer.Location = new System.Drawing.Point(4, 359);
            this.btnMesailer.Name = "btnMesailer";
            this.btnMesailer.Size = new System.Drawing.Size(193, 43);
            this.btnMesailer.TabIndex = 3;
            this.btnMesailer.Text = "Mesailer";
            this.btnMesailer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMesailer.UseVisualStyleBackColor = true;
            this.btnMesailer.Click += new System.EventHandler(this.btnMesailer_Click);
            // 
            // btnizinHareketListele
            // 
            this.btnizinHareketListele.FlatAppearance.BorderSize = 0;
            this.btnizinHareketListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnizinHareketListele.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnizinHareketListele.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnizinHareketListele.ImageKey = "leave.png";
            this.btnizinHareketListele.ImageList = this.ımageList1;
            this.btnizinHareketListele.Location = new System.Drawing.Point(4, 483);
            this.btnizinHareketListele.Name = "btnizinHareketListele";
            this.btnizinHareketListele.Size = new System.Drawing.Size(193, 40);
            this.btnizinHareketListele.TabIndex = 5;
            this.btnizinHareketListele.Text = "İzin Hareketleri";
            this.btnizinHareketListele.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnizinHareketListele.UseVisualStyleBackColor = true;
            this.btnizinHareketListele.Click += new System.EventHandler(this.btnizinHareketListele_Click);
            // 
            // panelislemler
            // 
            this.panelislemler.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panelislemler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelislemler.Controls.Add(this.btnMenu);
            this.panelislemler.Controls.Add(this.btnDepartmanlar);
            this.panelislemler.Controls.Add(this.btnizinHareketListele);
            this.panelislemler.Controls.Add(this.btnPersonelEkle);
            this.panelislemler.Controls.Add(this.btnMesaiEkle);
            this.panelislemler.Controls.Add(this.btnMesailer);
            this.panelislemler.Controls.Add(this.btnPrim);
            this.panelislemler.Controls.Add(this.btnPersonelListele);
            this.panelislemler.Controls.Add(this.btnMaasZamlari);
            this.panelislemler.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelislemler.ForeColor = System.Drawing.SystemColors.Control;
            this.panelislemler.Location = new System.Drawing.Point(0, 0);
            this.panelislemler.Name = "panelislemler";
            this.panelislemler.Size = new System.Drawing.Size(204, 544);
            this.panelislemler.TabIndex = 6;
            this.panelislemler.Paint += new System.Windows.Forms.PaintEventHandler(this.panelislemler_Paint);
            // 
            // btnMenu
            // 
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenu.ImageKey = "1-menu.png";
            this.btnMenu.ImageList = this.ımageList1;
            this.btnMenu.Location = new System.Drawing.Point(4, 3);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(184, 39);
            this.btnMenu.TabIndex = 6;
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // panelFormlar
            // 
            this.panelFormlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFormlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFormlar.Location = new System.Drawing.Point(204, 0);
            this.panelFormlar.Name = "panelFormlar";
            this.panelFormlar.Size = new System.Drawing.Size(1022, 544);
            this.panelFormlar.TabIndex = 7;
            // 
            // frmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1226, 544);
            this.Controls.Add(this.panelFormlar);
            this.Controls.Add(this.panelislemler);
            this.Name = "frmAnaSayfa";
            this.Text = "Personel Takip Sistemi";
            this.Load += new System.EventHandler(this.frmAnaSayfa_Load);
            this.panelislemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDepartmanlar;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.Button btnPersonelListele;
        private System.Windows.Forms.Button btnMaasZamlari;
        private System.Windows.Forms.Button btnPrim;
        private System.Windows.Forms.Button btnMesaiEkle;
        private System.Windows.Forms.Button btnMesailer;
        private System.Windows.Forms.Button btnizinHareketListele;
        private System.Windows.Forms.Panel panelislemler;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Panel panelFormlar;
        private System.Windows.Forms.ImageList ımageList1;
    }
}

