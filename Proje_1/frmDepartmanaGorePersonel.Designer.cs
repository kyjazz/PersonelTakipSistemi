namespace Proje_1
{
    partial class frmDepartmanaGorePersonel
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
            this.comboDepartmanGetir = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblToplamKayit = new System.Windows.Forms.Label();
            this.lblToplamMaas = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboDepartmanGetir
            // 
            this.comboDepartmanGetir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboDepartmanGetir.FormattingEnabled = true;
            this.comboDepartmanGetir.Location = new System.Drawing.Point(26, 53);
            this.comboDepartmanGetir.Name = "comboDepartmanGetir";
            this.comboDepartmanGetir.Size = new System.Drawing.Size(187, 26);
            this.comboDepartmanGetir.TabIndex = 0;
            this.comboDepartmanGetir.SelectedIndexChanged += new System.EventHandler(this.comboDepartmanGetir_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 85);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1144, 291);
            this.dataGridView1.TabIndex = 1;
            // 
            // lblToplamKayit
            // 
            this.lblToplamKayit.AutoSize = true;
            this.lblToplamKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKayit.ForeColor = System.Drawing.SystemColors.Control;
            this.lblToplamKayit.Location = new System.Drawing.Point(23, 379);
            this.lblToplamKayit.Name = "lblToplamKayit";
            this.lblToplamKayit.Size = new System.Drawing.Size(94, 18);
            this.lblToplamKayit.TabIndex = 2;
            this.lblToplamKayit.Text = "Toplam Kayıt";
            // 
            // lblToplamMaas
            // 
            this.lblToplamMaas.AutoSize = true;
            this.lblToplamMaas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamMaas.ForeColor = System.Drawing.SystemColors.Control;
            this.lblToplamMaas.Location = new System.Drawing.Point(23, 411);
            this.lblToplamMaas.Name = "lblToplamMaas";
            this.lblToplamMaas.Size = new System.Drawing.Size(99, 18);
            this.lblToplamMaas.TabIndex = 3;
            this.lblToplamMaas.Text = "Toplam Maas";
            // 
            // frmDepartmanaGorePersonel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(1141, 450);
            this.Controls.Add(this.lblToplamMaas);
            this.Controls.Add(this.lblToplamKayit);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboDepartmanGetir);
            this.Name = "frmDepartmanaGorePersonel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Departmana Göre Personeller";
            this.Load += new System.EventHandler(this.frmDepartmanaGorePersonel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboDepartmanGetir;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblToplamKayit;
        private System.Windows.Forms.Label lblToplamMaas;
    }
}