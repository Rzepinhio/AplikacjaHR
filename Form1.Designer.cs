namespace ListaKlientow
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.buttonDodajPracownika = new System.Windows.Forms.Button();
            this.panelMainMenu = new System.Windows.Forms.Panel();
            this.listBoxWszyscyPracownicy = new System.Windows.Forms.ListBox();
            this.buttonZamknij = new System.Windows.Forms.Button();
            this.buttonZarzadzajPracownikiem = new System.Windows.Forms.Button();
            this.panelDodawaniePracownika = new System.Windows.Forms.Panel();
            this.textBoxNazwiskoPracownika = new System.Windows.Forms.TextBox();
            this.labelNazwisko = new System.Windows.Forms.Label();
            this.buttonCofnij = new System.Windows.Forms.Button();
            this.buttonResetuj = new System.Windows.Forms.Button();
            this.buttonDodaj = new System.Windows.Forms.Button();
            this.labelDodawanie = new System.Windows.Forms.Label();
            this.textBoxImiePracownika = new System.Windows.Forms.TextBox();
            this.labelDodaj = new System.Windows.Forms.Label();
            this.labelImie = new System.Windows.Forms.Label();
            this.panelZarzadzaniePracownikiem = new System.Windows.Forms.Panel();
            this.listBoxZarzadzanyPracownikLogi = new System.Windows.Forms.ListBox();
            this.buttonZarzadzaniePracownikiemCofnij = new System.Windows.Forms.Button();
            this.buttonOdpoczywaj = new System.Windows.Forms.Button();
            this.buttonZacznijPracowac = new System.Windows.Forms.Button();
            this.buttonKliknijChip = new System.Windows.Forms.Button();
            this.groupBoxPracownik = new System.Windows.Forms.GroupBox();
            this.labelZarzadzanyPracownikZatrudniony = new System.Windows.Forms.Label();
            this.labelZarzadzanyPracownikStanowisko = new System.Windows.Forms.Label();
            this.labelZarzadzanyPracownikNazwisko = new System.Windows.Forms.Label();
            this.labelZarzadzanyPracownikImie = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.buttonDegraduj = new System.Windows.Forms.Button();
            this.buttonAwansuj = new System.Windows.Forms.Button();
            this.buttonZwolnij = new System.Windows.Forms.Button();
            this.labelZarzadzajPracownikiem = new System.Windows.Forms.Label();
            this.listBoxStanowisko = new System.Windows.Forms.ListBox();
            this.panelMainMenu.SuspendLayout();
            this.panelDodawaniePracownika.SuspendLayout();
            this.panelZarzadzaniePracownikiem.SuspendLayout();
            this.groupBoxPracownik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(247, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Załoga NetWise";
            // 
            // buttonDodajPracownika
            // 
            this.buttonDodajPracownika.Location = new System.Drawing.Point(225, 142);
            this.buttonDodajPracownika.Name = "buttonDodajPracownika";
            this.buttonDodajPracownika.Size = new System.Drawing.Size(150, 60);
            this.buttonDodajPracownika.TabIndex = 5;
            this.buttonDodajPracownika.Text = "Dodaj pracownika";
            this.buttonDodajPracownika.UseVisualStyleBackColor = true;
            this.buttonDodajPracownika.Click += new System.EventHandler(this.buttonDodajPracownika_Click);
            // 
            // panelMainMenu
            // 
            this.panelMainMenu.Controls.Add(this.listBoxWszyscyPracownicy);
            this.panelMainMenu.Controls.Add(this.buttonZamknij);
            this.panelMainMenu.Controls.Add(this.buttonZarzadzajPracownikiem);
            this.panelMainMenu.Controls.Add(this.buttonDodajPracownika);
            this.panelMainMenu.Controls.Add(this.label1);
            this.panelMainMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMainMenu.Name = "panelMainMenu";
            this.panelMainMenu.Size = new System.Drawing.Size(800, 450);
            this.panelMainMenu.TabIndex = 6;
            // 
            // listBoxWszyscyPracownicy
            // 
            this.listBoxWszyscyPracownicy.FormattingEnabled = true;
            this.listBoxWszyscyPracownicy.Location = new System.Drawing.Point(96, 245);
            this.listBoxWszyscyPracownicy.Name = "listBoxWszyscyPracownicy";
            this.listBoxWszyscyPracownicy.Size = new System.Drawing.Size(600, 173);
            this.listBoxWszyscyPracownicy.TabIndex = 9;
            // 
            // buttonZamknij
            // 
            this.buttonZamknij.Location = new System.Drawing.Point(638, 17);
            this.buttonZamknij.Name = "buttonZamknij";
            this.buttonZamknij.Size = new System.Drawing.Size(150, 33);
            this.buttonZamknij.TabIndex = 7;
            this.buttonZamknij.Text = "Zamknij";
            this.buttonZamknij.UseVisualStyleBackColor = true;
            // 
            // buttonZarzadzajPracownikiem
            // 
            this.buttonZarzadzajPracownikiem.Location = new System.Drawing.Point(437, 142);
            this.buttonZarzadzajPracownikiem.Name = "buttonZarzadzajPracownikiem";
            this.buttonZarzadzajPracownikiem.Size = new System.Drawing.Size(150, 60);
            this.buttonZarzadzajPracownikiem.TabIndex = 6;
            this.buttonZarzadzajPracownikiem.Text = "Zarzadzaj pracownikiem";
            this.buttonZarzadzajPracownikiem.UseVisualStyleBackColor = true;
            this.buttonZarzadzajPracownikiem.Click += new System.EventHandler(this.buttonZarzadzajPracownikiem_Click);
            // 
            // panelDodawaniePracownika
            // 
            this.panelDodawaniePracownika.Controls.Add(this.listBoxStanowisko);
            this.panelDodawaniePracownika.Controls.Add(this.textBoxNazwiskoPracownika);
            this.panelDodawaniePracownika.Controls.Add(this.labelNazwisko);
            this.panelDodawaniePracownika.Controls.Add(this.buttonCofnij);
            this.panelDodawaniePracownika.Controls.Add(this.buttonResetuj);
            this.panelDodawaniePracownika.Controls.Add(this.buttonDodaj);
            this.panelDodawaniePracownika.Controls.Add(this.labelDodawanie);
            this.panelDodawaniePracownika.Controls.Add(this.textBoxImiePracownika);
            this.panelDodawaniePracownika.Controls.Add(this.labelDodaj);
            this.panelDodawaniePracownika.Controls.Add(this.labelImie);
            this.panelDodawaniePracownika.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDodawaniePracownika.Location = new System.Drawing.Point(0, 0);
            this.panelDodawaniePracownika.Name = "panelDodawaniePracownika";
            this.panelDodawaniePracownika.Size = new System.Drawing.Size(800, 450);
            this.panelDodawaniePracownika.TabIndex = 9;
            // 
            // textBoxNazwiskoPracownika
            // 
            this.textBoxNazwiskoPracownika.Location = new System.Drawing.Point(162, 163);
            this.textBoxNazwiskoPracownika.Name = "textBoxNazwiskoPracownika";
            this.textBoxNazwiskoPracownika.Size = new System.Drawing.Size(196, 20);
            this.textBoxNazwiskoPracownika.TabIndex = 9;
            // 
            // labelNazwisko
            // 
            this.labelNazwisko.AutoSize = true;
            this.labelNazwisko.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelNazwisko.Location = new System.Drawing.Point(159, 142);
            this.labelNazwisko.Name = "labelNazwisko";
            this.labelNazwisko.Size = new System.Drawing.Size(67, 17);
            this.labelNazwisko.TabIndex = 8;
            this.labelNazwisko.Text = "Nazwisko";
            // 
            // buttonCofnij
            // 
            this.buttonCofnij.Location = new System.Drawing.Point(3, 8);
            this.buttonCofnij.Name = "buttonCofnij";
            this.buttonCofnij.Size = new System.Drawing.Size(150, 33);
            this.buttonCofnij.TabIndex = 7;
            this.buttonCofnij.Text = "Menu";
            this.buttonCofnij.UseVisualStyleBackColor = true;
            this.buttonCofnij.Click += new System.EventHandler(this.buttonCofnij_Click);
            // 
            // buttonResetuj
            // 
            this.buttonResetuj.Location = new System.Drawing.Point(162, 274);
            this.buttonResetuj.Name = "buttonResetuj";
            this.buttonResetuj.Size = new System.Drawing.Size(150, 60);
            this.buttonResetuj.TabIndex = 6;
            this.buttonResetuj.Text = "Wyczysc";
            this.buttonResetuj.UseVisualStyleBackColor = true;
            // 
            // buttonDodaj
            // 
            this.buttonDodaj.Location = new System.Drawing.Point(162, 208);
            this.buttonDodaj.Name = "buttonDodaj";
            this.buttonDodaj.Size = new System.Drawing.Size(150, 60);
            this.buttonDodaj.TabIndex = 5;
            this.buttonDodaj.Text = "Dodaj pracownika";
            this.buttonDodaj.UseVisualStyleBackColor = true;
            this.buttonDodaj.Click += new System.EventHandler(this.buttonDodaj_Click);
            // 
            // labelDodawanie
            // 
            this.labelDodawanie.AutoSize = true;
            this.labelDodawanie.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelDodawanie.Location = new System.Drawing.Point(218, 8);
            this.labelDodawanie.Name = "labelDodawanie";
            this.labelDodawanie.Size = new System.Drawing.Size(369, 37);
            this.labelDodawanie.TabIndex = 1;
            this.labelDodawanie.Text = "Dodawanie pracownika";
            // 
            // textBoxImiePracownika
            // 
            this.textBoxImiePracownika.Location = new System.Drawing.Point(162, 103);
            this.textBoxImiePracownika.Name = "textBoxImiePracownika";
            this.textBoxImiePracownika.Size = new System.Drawing.Size(196, 20);
            this.textBoxImiePracownika.TabIndex = 4;
            // 
            // labelDodaj
            // 
            this.labelDodaj.AutoSize = true;
            this.labelDodaj.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelDodaj.Location = new System.Drawing.Point(157, 56);
            this.labelDodaj.Name = "labelDodaj";
            this.labelDodaj.Size = new System.Drawing.Size(201, 26);
            this.labelDodaj.TabIndex = 2;
            this.labelDodaj.Text = "Dodaj pracownika";
            // 
            // labelImie
            // 
            this.labelImie.AutoSize = true;
            this.labelImie.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelImie.Location = new System.Drawing.Point(159, 82);
            this.labelImie.Name = "labelImie";
            this.labelImie.Size = new System.Drawing.Size(33, 17);
            this.labelImie.TabIndex = 3;
            this.labelImie.Text = "Imie";
            // 
            // panelZarzadzaniePracownikiem
            // 
            this.panelZarzadzaniePracownikiem.Controls.Add(this.listBoxZarzadzanyPracownikLogi);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonZarzadzaniePracownikiemCofnij);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonOdpoczywaj);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonZacznijPracowac);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonKliknijChip);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.groupBoxPracownik);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonDegraduj);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonAwansuj);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.buttonZwolnij);
            this.panelZarzadzaniePracownikiem.Controls.Add(this.labelZarzadzajPracownikiem);
            this.panelZarzadzaniePracownikiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelZarzadzaniePracownikiem.Location = new System.Drawing.Point(0, 0);
            this.panelZarzadzaniePracownikiem.Name = "panelZarzadzaniePracownikiem";
            this.panelZarzadzaniePracownikiem.Size = new System.Drawing.Size(800, 450);
            this.panelZarzadzaniePracownikiem.TabIndex = 9;
            this.panelZarzadzaniePracownikiem.Visible = false;
            // 
            // listBoxZarzadzanyPracownikLogi
            // 
            this.listBoxZarzadzanyPracownikLogi.FormattingEnabled = true;
            this.listBoxZarzadzanyPracownikLogi.Location = new System.Drawing.Point(96, 245);
            this.listBoxZarzadzanyPracownikLogi.Name = "listBoxZarzadzanyPracownikLogi";
            this.listBoxZarzadzanyPracownikLogi.Size = new System.Drawing.Size(491, 147);
            this.listBoxZarzadzanyPracownikLogi.TabIndex = 15;
            // 
            // buttonZarzadzaniePracownikiemCofnij
            // 
            this.buttonZarzadzaniePracownikiemCofnij.Location = new System.Drawing.Point(3, 12);
            this.buttonZarzadzaniePracownikiemCofnij.Name = "buttonZarzadzaniePracownikiemCofnij";
            this.buttonZarzadzaniePracownikiemCofnij.Size = new System.Drawing.Size(150, 30);
            this.buttonZarzadzaniePracownikiemCofnij.TabIndex = 14;
            this.buttonZarzadzaniePracownikiemCofnij.Text = "Menu";
            this.buttonZarzadzaniePracownikiemCofnij.UseVisualStyleBackColor = true;
            this.buttonZarzadzaniePracownikiemCofnij.Click += new System.EventHandler(this.buttonZarzadzaniePracownikiemCofnij_Click);
            // 
            // buttonOdpoczywaj
            // 
            this.buttonOdpoczywaj.Location = new System.Drawing.Point(490, 408);
            this.buttonOdpoczywaj.Name = "buttonOdpoczywaj";
            this.buttonOdpoczywaj.Size = new System.Drawing.Size(150, 30);
            this.buttonOdpoczywaj.TabIndex = 13;
            this.buttonOdpoczywaj.Text = "Odpoczywaj";
            this.buttonOdpoczywaj.UseVisualStyleBackColor = true;
            this.buttonOdpoczywaj.Click += new System.EventHandler(this.buttonOdpoczywaj_Click);
            // 
            // buttonZacznijPracowac
            // 
            this.buttonZacznijPracowac.Location = new System.Drawing.Point(334, 408);
            this.buttonZacznijPracowac.Name = "buttonZacznijPracowac";
            this.buttonZacznijPracowac.Size = new System.Drawing.Size(150, 30);
            this.buttonZacznijPracowac.TabIndex = 12;
            this.buttonZacznijPracowac.Text = "ZacznijPracowac";
            this.buttonZacznijPracowac.UseVisualStyleBackColor = true;
            this.buttonZacznijPracowac.Click += new System.EventHandler(this.buttonZacznijPracowac_Click);
            // 
            // buttonKliknijChip
            // 
            this.buttonKliknijChip.Location = new System.Drawing.Point(178, 407);
            this.buttonKliknijChip.Name = "buttonKliknijChip";
            this.buttonKliknijChip.Size = new System.Drawing.Size(150, 30);
            this.buttonKliknijChip.TabIndex = 11;
            this.buttonKliknijChip.Text = "Kliknij chip";
            this.buttonKliknijChip.UseVisualStyleBackColor = true;
            this.buttonKliknijChip.Click += new System.EventHandler(this.buttonKliknijChip_Click);
            // 
            // groupBoxPracownik
            // 
            this.groupBoxPracownik.Controls.Add(this.labelZarzadzanyPracownikZatrudniony);
            this.groupBoxPracownik.Controls.Add(this.labelZarzadzanyPracownikStanowisko);
            this.groupBoxPracownik.Controls.Add(this.labelZarzadzanyPracownikNazwisko);
            this.groupBoxPracownik.Controls.Add(this.labelZarzadzanyPracownikImie);
            this.groupBoxPracownik.Controls.Add(this.pictureBox1);
            this.groupBoxPracownik.Location = new System.Drawing.Point(96, 48);
            this.groupBoxPracownik.Name = "groupBoxPracownik";
            this.groupBoxPracownik.Size = new System.Drawing.Size(491, 193);
            this.groupBoxPracownik.TabIndex = 9;
            this.groupBoxPracownik.TabStop = false;
            this.groupBoxPracownik.Text = "Pracownik";
            // 
            // labelZarzadzanyPracownikZatrudniony
            // 
            this.labelZarzadzanyPracownikZatrudniony.AutoSize = true;
            this.labelZarzadzanyPracownikZatrudniony.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelZarzadzanyPracownikZatrudniony.Location = new System.Drawing.Point(153, 130);
            this.labelZarzadzanyPracownikZatrudniony.Name = "labelZarzadzanyPracownikZatrudniony";
            this.labelZarzadzanyPracownikZatrudniony.Size = new System.Drawing.Size(115, 24);
            this.labelZarzadzanyPracownikZatrudniony.TabIndex = 13;
            this.labelZarzadzanyPracownikZatrudniony.Text = "Zatrudniony:";
            // 
            // labelZarzadzanyPracownikStanowisko
            // 
            this.labelZarzadzanyPracownikStanowisko.AutoSize = true;
            this.labelZarzadzanyPracownikStanowisko.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelZarzadzanyPracownikStanowisko.Location = new System.Drawing.Point(153, 94);
            this.labelZarzadzanyPracownikStanowisko.Name = "labelZarzadzanyPracownikStanowisko";
            this.labelZarzadzanyPracownikStanowisko.Size = new System.Drawing.Size(105, 24);
            this.labelZarzadzanyPracownikStanowisko.TabIndex = 12;
            this.labelZarzadzanyPracownikStanowisko.Text = "Stanowisko";
            // 
            // labelZarzadzanyPracownikNazwisko
            // 
            this.labelZarzadzanyPracownikNazwisko.AutoSize = true;
            this.labelZarzadzanyPracownikNazwisko.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelZarzadzanyPracownikNazwisko.Location = new System.Drawing.Point(153, 57);
            this.labelZarzadzanyPracownikNazwisko.Name = "labelZarzadzanyPracownikNazwisko";
            this.labelZarzadzanyPracownikNazwisko.Size = new System.Drawing.Size(90, 24);
            this.labelZarzadzanyPracownikNazwisko.TabIndex = 11;
            this.labelZarzadzanyPracownikNazwisko.Text = "Nazwisko";
            // 
            // labelZarzadzanyPracownikImie
            // 
            this.labelZarzadzanyPracownikImie.AutoSize = true;
            this.labelZarzadzanyPracownikImie.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelZarzadzanyPracownikImie.Location = new System.Drawing.Point(153, 20);
            this.labelZarzadzanyPracownikImie.Name = "labelZarzadzanyPracownikImie";
            this.labelZarzadzanyPracownikImie.Size = new System.Drawing.Size(45, 24);
            this.labelZarzadzanyPracownikImie.TabIndex = 10;
            this.labelZarzadzanyPracownikImie.Text = "Imie";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(7, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(123, 146);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // buttonDegraduj
            // 
            this.buttonDegraduj.Location = new System.Drawing.Point(638, 196);
            this.buttonDegraduj.Name = "buttonDegraduj";
            this.buttonDegraduj.Size = new System.Drawing.Size(150, 45);
            this.buttonDegraduj.TabIndex = 8;
            this.buttonDegraduj.Text = "Degraduj";
            this.buttonDegraduj.UseVisualStyleBackColor = true;
            this.buttonDegraduj.Click += new System.EventHandler(this.buttonDegraduj_Click);
            // 
            // buttonAwansuj
            // 
            this.buttonAwansuj.Location = new System.Drawing.Point(638, 121);
            this.buttonAwansuj.Name = "buttonAwansuj";
            this.buttonAwansuj.Size = new System.Drawing.Size(150, 45);
            this.buttonAwansuj.TabIndex = 7;
            this.buttonAwansuj.Text = "Awansuj";
            this.buttonAwansuj.UseVisualStyleBackColor = true;
            this.buttonAwansuj.Click += new System.EventHandler(this.buttonAwansuj_Click);
            // 
            // buttonZwolnij
            // 
            this.buttonZwolnij.Location = new System.Drawing.Point(638, 56);
            this.buttonZwolnij.Name = "buttonZwolnij";
            this.buttonZwolnij.Size = new System.Drawing.Size(150, 45);
            this.buttonZwolnij.TabIndex = 6;
            this.buttonZwolnij.Text = "Zwolnij pracownika";
            this.buttonZwolnij.UseVisualStyleBackColor = true;
            this.buttonZwolnij.Click += new System.EventHandler(this.buttonZwolnij_Click);
            // 
            // labelZarzadzajPracownikiem
            // 
            this.labelZarzadzajPracownikiem.AutoSize = true;
            this.labelZarzadzajPracownikiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelZarzadzajPracownikiem.Location = new System.Drawing.Point(187, 9);
            this.labelZarzadzajPracownikiem.Name = "labelZarzadzajPracownikiem";
            this.labelZarzadzajPracownikiem.Size = new System.Drawing.Size(400, 29);
            this.labelZarzadzajPracownikiem.TabIndex = 1;
            this.labelZarzadzajPracownikiem.Text = "Zarzadzaj pracownikiem NetWise";
            // 
            // listBoxStanowisko
            // 
            this.listBoxStanowisko.FormattingEnabled = true;
            this.listBoxStanowisko.Location = new System.Drawing.Point(437, 82);
            this.listBoxStanowisko.Name = "listBoxStanowisko";
            this.listBoxStanowisko.Size = new System.Drawing.Size(150, 251);
            this.listBoxStanowisko.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelDodawaniePracownika);
            this.Controls.Add(this.panelZarzadzaniePracownikiem);
            this.Controls.Add(this.panelMainMenu);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panelMainMenu.ResumeLayout(false);
            this.panelMainMenu.PerformLayout();
            this.panelDodawaniePracownika.ResumeLayout(false);
            this.panelDodawaniePracownika.PerformLayout();
            this.panelZarzadzaniePracownikiem.ResumeLayout(false);
            this.panelZarzadzaniePracownikiem.PerformLayout();
            this.groupBoxPracownik.ResumeLayout(false);
            this.groupBoxPracownik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonDodajPracownika;
        private System.Windows.Forms.Panel panelMainMenu;
        private System.Windows.Forms.Button buttonZarzadzajPracownikiem;
        private System.Windows.Forms.Panel panelDodawaniePracownika;
        private System.Windows.Forms.TextBox textBoxNazwiskoPracownika;
        private System.Windows.Forms.Label labelNazwisko;
        private System.Windows.Forms.Button buttonCofnij;
        private System.Windows.Forms.Button buttonResetuj;
        private System.Windows.Forms.Button buttonDodaj;
        private System.Windows.Forms.Label labelDodawanie;
        private System.Windows.Forms.TextBox textBoxImiePracownika;
        private System.Windows.Forms.Label labelDodaj;
        private System.Windows.Forms.Label labelImie;
        private System.Windows.Forms.Button buttonZamknij;
        private System.Windows.Forms.Panel panelZarzadzaniePracownikiem;
        private System.Windows.Forms.Button buttonDegraduj;
        private System.Windows.Forms.Button buttonAwansuj;
        private System.Windows.Forms.Button buttonZwolnij;
        private System.Windows.Forms.Label labelZarzadzajPracownikiem;
        private System.Windows.Forms.GroupBox groupBoxPracownik;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelZarzadzanyPracownikNazwisko;
        private System.Windows.Forms.Label labelZarzadzanyPracownikImie;
        private System.Windows.Forms.Label labelZarzadzanyPracownikStanowisko;
        private System.Windows.Forms.Label labelZarzadzanyPracownikZatrudniony;
        private System.Windows.Forms.Button buttonKliknijChip;
        private System.Windows.Forms.Button buttonOdpoczywaj;
        private System.Windows.Forms.Button buttonZacznijPracowac;
        private System.Windows.Forms.Button buttonZarzadzaniePracownikiemCofnij;
        private System.Windows.Forms.ListBox listBoxWszyscyPracownicy;
        private System.Windows.Forms.ListBox listBoxZarzadzanyPracownikLogi;
        private System.Windows.Forms.ListBox listBoxStanowisko;
    }
}

