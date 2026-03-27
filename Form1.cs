using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;

namespace ListaKlientow
{
    public partial class Form1 : Form
    {
        List<Pracownik> pracownicy = new List<Pracownik>();
        Pracownik zarzadzanyPracownik = null;
        public Form1()
        {
            InitializeComponent();

            panelDodawaniePracownika.Enabled = false;
            panelDodawaniePracownika.Visible = false;
            panelZarzadzaniePracownikiem.Enabled = false;
            panelZarzadzaniePracownikiem.Visible = false;

            panelMainMenu.Enabled = true;
            panelMainMenu.Visible = true;
            panelMainMenu.BringToFront();
            UpdateListBoxStanowiska();
            UpdateListBoxPracownicy(true);
        }

        private void UpdateListBoxPracownicy(bool forceRead = false)
        {
            // Odczytanie danych z bazy danych i wyświetlenie ich w listboxie

            //Odczytanie danych z pliku JSON i wyświetlenie ich w listboxie
            if (File.Exists("pracownicy.json"))
            {
                listBoxWszyscyPracownicy.Items.Clear();
                if (forceRead)
                {
                    pracownicy.Clear();
                    // Odczytanie danych z pliku JSON i wyświetlenie ich w listboxie
                    string json = File.ReadAllText("pracownicy.json");

                    var odczytaneDane = JsonSerializer.Deserialize<List<PracownikZapis>>(json);

                    foreach (var dane in odczytaneDane)
                    {
                        Pracownik odtworzonyPracownik = null;
                        switch (dane.Stanowisko)
                        {
                            case "Kierownik":
                                odtworzonyPracownik = new Kierownik(dane.Imie, dane.Nazwisko, dane.Stanowisko, dane.Logi);
                                break;
                            case "Junior Developer":
                                odtworzonyPracownik = new ProgramistaJunior(dane.Imie, dane.Nazwisko, dane.Stanowisko, dane.Logi);
                                break;
                            case "Mid Developer":
                                odtworzonyPracownik = new ProgramistaMid(dane.Imie, dane.Nazwisko, dane.Stanowisko, dane.Logi);
                                break;
                            case "Senior Developer":
                                odtworzonyPracownik = new ProgramistaSenior(dane.Imie, dane.Nazwisko, dane.Stanowisko, dane.Logi);
                                break;
                            case "Stazysta":
                                odtworzonyPracownik = new Stazysta(dane.Imie, dane.Nazwisko, dane.Stanowisko, dane.Logi);
                                break;
                        }
                        if (odtworzonyPracownik != null)
                        {
                            pracownicy.Add(odtworzonyPracownik);
                        }
                    }
                }
                
                foreach (var p in pracownicy)
                {
                    string s = $"{p.Imie} {p.Nazwisko},   {p.stanowisko} - Obecny: {(p.GetObecnosc() ? "w pracy":"nieobecny")},   status pracy: {(p.GetStatusPracy() ? "pracuje":"odpoczywa")}";
                    listBoxWszyscyPracownicy.Items.Add(s);
                }
            }
        }
        private void UpdateListBoxStanowiska()
        {
            listBoxStanowisko.Items.Clear();
            foreach (var stanowisko in ListaStanowisk.Stanowiska)
            {
                listBoxStanowisko.Items.Add(stanowisko);
            }
        }

        private void buttonDodajPracownika_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelDodawaniePracownika);
        }

        private void buttonCofnij_Click(object sender, EventArgs e)
        {
            UpdateListBoxPracownicy();
            SwitchToPanel(panelMainMenu);
        }
        private void buttonZarzadzaniePracownikiemCofnij_Click(object sender, EventArgs e)
        {
            UpdateListBoxPracownicy();
            SwitchToPanel(panelMainMenu);
        }

        private void buttonDodaj_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(textBoxImiePracownika.Text))
            {
                if (!String.IsNullOrEmpty(textBoxNazwiskoPracownika.Text))
                {
                    Pracownik nowyPracownik = null;
                    string imie = textBoxImiePracownika.Text;
                    string nazwisko = textBoxNazwiskoPracownika.Text;
                    string stanowisko = listBoxStanowisko.SelectedItem.ToString();
                    if (!String.IsNullOrEmpty(stanowisko))
                    {
                        switch (stanowisko)
                        {
                            case "Kierownik":
                                nowyPracownik = new Kierownik(imie, nazwisko, stanowisko, new List<string>());
                                break;
                            case "Junior Developer":
                                nowyPracownik = new ProgramistaJunior(imie, nazwisko, stanowisko, new List<string>());
                                break;
                            case "Mid Developer":
                                nowyPracownik = new ProgramistaMid(imie, nazwisko, stanowisko, new List<string>());
                                break;
                            case "Senior Developer":
                                nowyPracownik = new ProgramistaSenior(imie, nazwisko, stanowisko, new List<string>());
                                break;
                            case "Stazysta":
                                nowyPracownik = new Stazysta(imie, nazwisko, stanowisko, new List<string>());
                                break;
                        }

                        if(nowyPracownik != null)
                        {
                            pracownicy.Add(nowyPracownik);
                            ZapiszDoBazy();

                            // wyczyszczenie pól tekstowych
                            textBoxImiePracownika.Clear();
                            textBoxNazwiskoPracownika.Clear();
                        }
                        //Pracownik pracownik = pracownicy.FirstOrDefault(x => x.stanowisko == stanowisko);
                    }
                    else
                    {
                        MessageBox.Show("Nie podano stanowiska pracownika!");
                    }
                }
                else
                {
                    MessageBox.Show("Nie podano nazwiska pracownika!");
                }
            }
            else
            {
                MessageBox.Show("Nie podano imienia pracownika!");
            }
        }

        void ZapiszDoBazy()
        {
            List<PracownikZapis> daneDoZapisu = new List<PracownikZapis>();

            foreach(var p in pracownicy)
            {
                PracownikZapis np = new PracownikZapis();
                np.Imie = p.Imie;
                np.Nazwisko = p.Nazwisko;
                np.Stanowisko = p.stanowisko;
                np.Logi = p.logiPracownika;
                np.Zatrudniony = p.zatrudniony;
                daneDoZapisu.Add(np);
                /*
                daneDoZapisu.Add(new PracownikZapis
                {
                    Imie = p.Imie,
                    Nazwisko = p.Nazwisko,
                    Stanowisko = p.stanowisko,
                    Logi = p.logiPracownika
                });*/
            }

            // JsonSerializerOptions sprawia, że plik JSON będzie ładnie sformatowany (z wcięciami),
            // a nie zapisany w jednej długiej linijce
            var opcje = new JsonSerializerOptions { WriteIndented = true };

            string json = JsonSerializer.Serialize(daneDoZapisu, opcje);

            File.WriteAllText("pracownicy.json", json);
        }

        private void buttonZarzadzajPracownikiem_Click(object sender, EventArgs e)
        {
            if(listBoxWszyscyPracownicy.SelectedItems.Count > 1 || listBoxWszyscyPracownicy.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz jednego pracownika!");
                return;
            }
            zarzadzanyPracownik = pracownicy[listBoxWszyscyPracownicy.SelectedIndex];
            InitializeZarzadzajPracownikiem();
        }

        void InitializeZarzadzajPracownikiem()
        {
            listBoxZarzadzanyPracownikLogi.Items.Clear();
            labelZarzadzanyPracownikImie.Text = $"Imie: {zarzadzanyPracownik.Imie}";
            labelZarzadzanyPracownikNazwisko.Text = $"Nazwisko: {zarzadzanyPracownik.Nazwisko}";
            labelZarzadzanyPracownikStanowisko.Text = $"Stanowisko: {zarzadzanyPracownik.stanowisko}";
            labelZarzadzanyPracownikZatrudniony.Text = $"Zatrudniony: {zarzadzanyPracownik.zatrudniony.ToString("dd/MM/yyyy")}";
            if (ListaStanowisk.Stanowiska.IndexOf(zarzadzanyPracownik.stanowisko) == 0)
            {
                buttonAwansuj.Enabled = false;
            }
            else
            {
                buttonAwansuj.Enabled = true;
            }

            if (ListaStanowisk.Stanowiska.IndexOf(zarzadzanyPracownik.stanowisko) == ListaStanowisk.Stanowiska.Count - 1)
            {
                buttonDegraduj.Enabled = false;
            }
            else
            {
                buttonDegraduj.Enabled = true;
            }
            
            foreach (string l in zarzadzanyPracownik.logiPracownika)
            {
                listBoxZarzadzanyPracownikLogi.Items.Add(l);
            }

            SwitchToPanel(panelZarzadzaniePracownikiem);
        }

        void SwitchToPanel(Panel p)
        {
            panelDodawaniePracownika.Enabled = false;
            panelDodawaniePracownika.Visible = false;
            panelMainMenu.Enabled = false;
            panelMainMenu.Visible = false;
            panelZarzadzaniePracownikiem.Enabled = false;
            panelZarzadzaniePracownikiem.Visible = false;

            p.Visible = true;
            p.Enabled = true;
        }

        private void buttonPrzyjdzDoPracy_Click(object sender, EventArgs e)
        {
            zarzadzanyPracownik.ZacznijPracowac();
            InitializeZarzadzajPracownikiem();
        }

        private void buttonKliknijChip_Click(object sender, EventArgs e)
        {
            zarzadzanyPracownik.ZmienStatusObecnosc();
            InitializeZarzadzajPracownikiem();
        }

        private void buttonZacznijPracowac_Click(object sender, EventArgs e)
        {
            zarzadzanyPracownik.ZacznijPracowac();
            InitializeZarzadzajPracownikiem();
        }

        private void buttonOdpoczywaj_Click(object sender, EventArgs e)
        {
            zarzadzanyPracownik.Odpoczywaj();
            InitializeZarzadzajPracownikiem();
        }

        private void buttonZwolnij_Click(object sender, EventArgs e)
        {
            pracownicy.Remove(zarzadzanyPracownik);
            buttonOdpoczywaj.Enabled = false;
            buttonKliknijChip.Enabled = false;
            buttonZacznijPracowac.Enabled = false;
            ZapiszDoBazy();
            //SwitchToPanel(panelMainMenu);
        }

        private void buttonAwansuj_Click(object sender, EventArgs e)
        {
            int index = ListaStanowisk.Stanowiska.IndexOf(zarzadzanyPracownik.stanowisko);
            if (index > 1)
            {
                zarzadzanyPracownik.ZmienStanowisko(ListaStanowisk.Stanowiska[--index]);
                ZapiszDoBazy();
            }
            InitializeZarzadzajPracownikiem();
        }

        private void buttonDegraduj_Click(object sender, EventArgs e)
        {
            int index = ListaStanowisk.Stanowiska.IndexOf(zarzadzanyPracownik.stanowisko);
            if (index < ListaStanowisk.Stanowiska.Count)
            {
                zarzadzanyPracownik.ZmienStanowisko(ListaStanowisk.Stanowiska[++index]);
                ZapiszDoBazy();
            }
            InitializeZarzadzajPracownikiem();
        }
    }

    public class PracownikZapis
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Stanowisko { get; set; }
        public DateTime Zatrudniony { get; set; }
        public List<string> Logi { get; set; }
    }
    class ListaStanowisk
    {
        public static readonly List<string> Stanowiska = new List<string>() { "Kierownik", "Senior Developer", "Mid Developer", "Junior Developer", "Stazysta" };
    }

    interface IPraca
    {
        void ZmienStatusPracy();
        void ZmienStatusObecnosc();
        void WykonujPrace();
        void Odpoczywaj();
        void ZacznijPracowac();
        void WyjdzZPracy();
    }
    abstract class Pracownik : IPraca
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string stanowisko { get; set; }
        public DateTime zatrudniony { get; }
        private bool czyPracuje = false;
        private bool jestWPracy = false;
        public List<string> logiPracownika { get; }
        public Pracownik(string imie, string nazwisko, string stanowisko, List<string> logiPracownika)
        {
            this.Imie = imie;
            this.Nazwisko = nazwisko;
            this.stanowisko = stanowisko;
            this.logiPracownika = logiPracownika;
            zatrudniony = DateTime.Now;
            DodajLog("Utworzenie pracownika");
        }

        public bool GetObecnosc()
        {
            return jestWPracy;
        }

        public bool GetStatusPracy()
        {
            return czyPracuje;
        }
        protected void DodajLog(string log)
        {
            DateTime now = DateTime.Now;
            logiPracownika.Add($"{now.ToString("dd/MM/yyyy/HH/mm/ss")}   |   {log}");
        }
        public void ZmienStanowisko(string noweStanowisko)
        {
            DodajLog($"Zmiana stanowiska: {this.stanowisko} -> {noweStanowisko}");
            this.stanowisko = noweStanowisko;
        }
        public void ZmienStatusPracy()
        {
            czyPracuje = !czyPracuje;
            DodajLog($"Zmieniam status pracy! Status: {(czyPracuje ? "pracuje" : "nie pracuje")}");
        }
        public void ZmienStatusObecnosc()
        {
            jestWPracy = !jestWPracy;
            DodajLog($"Zmieniam status obecności! Status: {(jestWPracy ? "jest w pracy" : "nieobecny w pracy")}");
        }

        public virtual void WykonujPrace()
        {
            if (jestWPracy)
            {
                // Kazde stanowisko ma inne obowiazki, wiec kazdy nadpisuje swoje warunki w metodzie WykonujPrace
                czyPracuje = true;
            }
            else
            {
                DodajLog("Nie mogę wykonywać pracy, ponieważ nie ma mnie w pracy!");
            }
        }
        public void Odpoczywaj()
        {
            if (czyPracuje)
            {
                DodajLog("Odpoczywam!");
                czyPracuje = false;
            }
            else
            {
                DodajLog("Nie mogę odpoczywać, ponieważ nie pracuję!");
            }
        }

        public virtual void ZacznijPracowac()
        {
            if (!czyPracuje)
            {
                czyPracuje = true;
            }
            else
            {
                DodajLog("Nie mogę zacząć pracować, ponieważ już pracuję!");
            }
        }

        public virtual void WyjdzZPracy()
        {
            if (jestWPracy)
            {
                czyPracuje = false;
                jestWPracy = false;
            }
            else
            {
                DodajLog("Nie mogę wyjść z pracy, ponieważ nie jestem w pracy!");
            }
        }
    }
    class Kierownik : Pracownik
    {
        public Kierownik(string imie, string nazwisko, string stanowisko, List<string> logiPracownika) : base(imie, nazwisko, "Kierownik", logiPracownika)
        {
        }
        private void Zarzadzaj()
        {
            DodajLog("Zarządzam pracownikami!");
        }
        public override void ZacznijPracowac()
        {
            base.ZacznijPracowac();
            DodajLog(Imie + " " + Nazwisko + " Rozpoczynam prace jako kierownik. Siadam do biurka, przeglądam maile i papiery.");
            WykonujPrace();
        }
        public override void WykonujPrace()
        {
            base.WykonujPrace();
            Zarzadzaj();

            DodajLog("Wykonuję pracę jako kierownik! - Zarządzam Ludzmi");
        }

        public override void WyjdzZPracy()
        {
            base.WyjdzZPracy();
            DodajLog(Imie + " " + Nazwisko + " Wychodzę z pracy jako kierownik. Zostawiam wszystko w porządku, odkładam papiery, zamykam maile, wyłączam komputer i wychodzę.");
        }
    }

    class ProgramistaJunior : Pracownik
    {
        public ProgramistaJunior(string imie, string nazwisko, string stanowisko, List<string> logiPracownika) : base(imie, nazwisko, "JrDeveloper", logiPracownika)
        {
        }
        private void Programuj()
        {
            DodajLog("Programuję!");
        }
        public override void ZacznijPracowac()
        {
            base.ZacznijPracowac();
            DodajLog(Imie + " " + Nazwisko + " Rozpoczynam prace jako programista junior. Otwieram Visual Studio i zaczynam kodować.");
            WykonujPrace();
        }
        public override void WykonujPrace()
        {
            base.WykonujPrace();
            Programuj();
            DodajLog("Wykonuję pracę jako programista junior! - Koduję proste funkcje i uczę się nowych technologii.");
        }
        public override void WyjdzZPracy()
        {
            base.WyjdzZPracy();
            DodajLog(Imie + " " + Nazwisko + " Wychodzę z pracy jako programista junior. Zostawiam wszystko w porządku, wyłączam komputer i wychodzę.");
        }
    }

    class ProgramistaMid : Pracownik
    {
        public ProgramistaMid(string imie, string nazwisko, string stanowisko, List<string> logiPracownika) : base(imie, nazwisko, "MidDeveloper", logiPracownika)
        {
        }
        private void Programuj()
        {
            DodajLog("Programuję!");
        }
        public override void ZacznijPracowac()
        {
            base.ZacznijPracowac();
            DodajLog(Imie + " " + Nazwisko + " Rozpoczynam prace jako programista mid. Otwieram Visual Studio i zaczynam kodować.");
            WykonujPrace();
        }
        public override void WykonujPrace()
        {
            base.WykonujPrace();
            Programuj();
            DodajLog("Wykonuję pracę jako programista mid! - Koduję bardziej złożone funkcje i uczę się nowych technologii.");
        }
        public override void WyjdzZPracy()
        {
            base.WyjdzZPracy();
            DodajLog(Imie + " " + Nazwisko + " Wychodzę z pracy jako programista mid. Zostawiam wszystko w porządku z planem na jutro, wyłączam komputer i wychodzę.");
        }
    }
    class ProgramistaSenior : Pracownik
    {
        public ProgramistaSenior(string imie, string nazwisko, string stanowisko, List<string> logiPracownika) : base(imie, nazwisko, "SrDeveloper", logiPracownika)
        {
        }
        private void Programuj()
        {
            DodajLog("Programuję!");
        }
        public override void ZacznijPracowac()
        {
            base.ZacznijPracowac();
            DodajLog(Imie + " " + Nazwisko + "Rozpoczynam prace jako programista senior. Otwieram Visual Studio i zaczynam kodować.");
            WykonujPrace();
        }
        public override void WykonujPrace()
        {
            base.WykonujPrace();
            Programuj();
            DodajLog("Wykonuję pracę jako programista senior! - Koduję złożone funkcje, uczę się nowych technologii, rozwijam stare i pomagam młodszym programistom.");
        }
        public override void WyjdzZPracy()
        {
            base.WyjdzZPracy();
            DodajLog(Imie + " " + Nazwisko + " Wychodzę z pracy jako programista senior. Zostawiam wszystko w porządku z planem na jutro, wyłączam komputer i wychodzę.");
        }
    }

    class Stazysta : Pracownik
    {
        public Stazysta(string imie, string nazwisko, string stanowisko, List<string> logiPracownika) : base(imie, nazwisko, "Stazysta", logiPracownika)
        {
        }
        private void Programuj()
        {
            DodajLog("Programuję!");
        }
        public override void ZacznijPracowac()
        {
            base.ZacznijPracowac();
            DodajLog(Imie + " " + Nazwisko + " rozpoczynam prace jako stażysta. Otwieram Visual Studio i zaczynam kodować.");
            WykonujPrace();
        }
        public override void WykonujPrace()
        {
            base.WykonujPrace();
            Programuj();
            DodajLog("Wykonuję pracę jako stażysta! - Koduję proste funkcje i uczę się nowych technologii.");
        }
        public override void WyjdzZPracy()
        {
            base.WyjdzZPracy();
            DodajLog(Imie + " " + Nazwisko + " Wychodzę z pracy jako stażysta. Zostawiam wszystko w porządku, wyłączam komputer i wychodzę.");
        }
    }
}
