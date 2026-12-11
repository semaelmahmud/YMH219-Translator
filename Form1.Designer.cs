namespace YMH219_Translator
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
            lblKaynak = new Label();
            cmbKaynakDil = new ComboBox();
            lblHedef = new Label();
            cmbHedefDil = new ComboBox();
            txtKaynakMetin = new TextBox();
            btnCevir = new Button();
            txtSonuc = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblKaynak
            // 
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(12, 15);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(66, 15);
            lblKaynak.TabIndex = 0;
            lblKaynak.Text = "Kaynak dil:";
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(90, 12);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(180, 23);
            cmbKaynakDil.TabIndex = 1;
            // 
            // lblHedef
            // 
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(300, 15);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(60, 15);
            lblHedef.TabIndex = 2;
            lblHedef.Text = "Hedef dil:";
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(380, 12);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(186, 23);
            cmbHedefDil.TabIndex = 3;
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynakMetin.Location = new Point(12, 50);
            txtKaynakMetin.MaxLength = 500;
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.PlaceholderText = "Çevrilecek metni buraya yazın...";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(554, 130);
            txtKaynakMetin.TabIndex = 4;
            // 
            // btnCevir
            // 
            btnCevir.Anchor = AnchorStyles.Top;
            btnCevir.Location = new Point(234, 192);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(110, 32);
            btnCevir.TabIndex = 5;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // txtSonuc
            // 
            txtSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSonuc.Location = new Point(12, 236);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.PlaceholderText = "Çeviri sonucu burada görünecek";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(554, 130);
            txtSonuc.TabIndex = 6;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 378);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(36, 15);
            lblDurum.TabIndex = 7;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AcceptButton = btnCevir;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 405);
            Controls.Add(lblDurum);
            Controls.Add(txtSonuc);
            Controls.Add(btnCevir);
            Controls.Add(txtKaynakMetin);
            Controls.Add(cmbHedefDil);
            Controls.Add(lblHedef);
            Controls.Add(cmbKaynakDil);
            Controls.Add(lblKaynak);
            MinimumSize = new Size(594, 444);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Çeviri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynakDil;
        private Label lblHedef;
        private ComboBox cmbHedefDil;
        private TextBox txtKaynakMetin;
        private Button btnCevir;
        private TextBox txtSonuc;
        private Label lblDurum;
    }
}
