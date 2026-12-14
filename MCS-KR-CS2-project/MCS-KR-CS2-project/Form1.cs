using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MCS_KR_CS2_project
{
    public partial class Form1 : Form
    {
        // ---------------------------------------------------------------
        //  ADATOK
        // ---------------------------------------------------------------

        // a 16 név, ebből sorsol ki a program 8-at
        string[] nevek =
        {
            "s1mple", "ZywOo", "donk", "m0NESY", "NiKo", "ropz", "device", "frozen", "broky", "Twistzz", "sh1ro", "NAF", "jL", "Jimpphat", "B1T", "apEX"
        };

        // rifle (AK-47: 30, M4A1-S: 20, AWP: 5)
        Targy[] rifleLista =
        {
            new Targy("AK-47 Case Hardened", "rifles\\AK-47 Case Hardened.png", 30),
            new Targy("AK-47 Inheritance", "rifles\\AK-47 Inheritance.png", 30),
            new Targy("AK-47 Wild Lotus", "rifles\\AK-47 Wild Lotus.png", 30),
            new Targy("M4A1-S Fade", "rifles\\M4A1-S Fade.png", 20),
            new Targy("M4A1-S Knight", "rifles\\M4A1-S Knight.png", 20),
            new Targy("M4A1-S Printstream", "rifles\\m4a1-s-printstream.png", 20),
            new Targy("AWP Lightning Strike", "rifles\\AWP Lightning Strike.png", 5),
            new Targy("AWP Dragon Lore", "rifles\\awp-dragon-lore.png", 5)
        };

        // pisztoly (Glock-18: 20, USP-S: 12, Desert Eagle: 7)
        Targy[] pisztolyLista =
        {
            new Targy("Glock-18 Candy Apple", "pisztoly\\Glock-18 Candy Apple.png", 20),
            new Targy("Glock-18 Fade", "pisztoly\\Glock-18 Fade.png", 20),
            new Targy("Glock-18 Fully Tuned", "pisztoly\\Glock-18 Fully Tuned.png", 20),
            new Targy("Glock-18 Gamma Doppler Emerald", "pisztoly\\Glock-18 Gamma Doppler Emerald.png", 20),
            new Targy("USP-S Printstream", "pisztoly\\USP-S Printstream.png", 12),
            new Targy("USP-S Kill Confirmed", "pisztoly\\usp-s-kill-confirmed.png", 12),
            new Targy("Desert Eagle Blaze", "pisztoly\\Desert Eagle Blaze.png", 7),
            new Targy("Desert Eagle Printstream", "pisztoly\\Desert Eagle Printstream.png", 7)
        };

        // kés (nincs tár)
        Targy[] kesLista =
        {
            new Targy("Karambit Case Hardened Blue Gem", "kesek\\Karambit Case Hardened Blue Gem.png", 0),
            new Targy("Karambit Doppler Sapphire", "kesek\\karambit-doppler-factory-new-sapphire.png", 0),
            new Targy("Karambit Gamma Doppler Emerald", "kesek\\karambit-gamma-doppler-factory-new-emerald.png", 0),
            new Targy("Butterfly Knife Lore", "kesek\\butterfly knife lore.png", 0),
            new Targy("Butterfly Knife Doppler Black Pearl", "kesek\\butterfly-knife-doppler-factory-new-black-pearl.png", 0),
            new Targy("Butterfly Knife Doppler Sapphire", "kesek\\butterfly-knife-doppler-minimal-wear-sapphire.png", 0),
            new Targy("Butterfly Knife Gamma Doppler", "kesek\\butterfly-knife-gamma-doppler.png", 0),
            new Targy("StatTrak Skeleton Knife Doppler Ruby", "kesek\\stattrak-skeleton-knife-doppler-factory-new-ruby.png", 0)
        };

        // kesztyű (nincs tár)
        Targy[] kesztyuLista =
        {
            new Targy("Crimson Kimono", "kesztyu\\Crimson Kimono.png", 0),
            new Targy("Crimson Web", "kesztyu\\Crimson Web.png", 0),
            new Targy("Hedge Maze", "kesztyu\\Hedge Maze.png", 0),
            new Targy("Lime Polycam", "kesztyu\\Lime Polycam.png", 0),
            new Targy("Pandora's Box", "kesztyu\\Pandora's Box.png", 0),
            new Targy("Pillow Punchers", "kesztyu\\Pillow Punchers.png", 0),
            new Targy("Ultra Violent", "kesztyu\\Ultra Violent.png", 0),
            new Targy("Vice", "kesztyu\\Vice.png", 0)
        };

        // itemek: a 4 gránát
        Targy[] itemLista =
        {
            new Targy("Flashbang", "utility\\flash.png", 0),
            new Targy("HE Grenade", "utility\\grenade.png", 0),
            new Targy("Molotov", "utility\\molotov.png", 0),
            new Targy("Smoke Grenade", "utility\\smoke.png", 0)
        };

        Random rnd = new Random();
        List<Jatekos> jatekosok = new List<Jatekos>();
        Jatekos aktiv;          // az éppen kiválasztott játékos

        int oldal = 0;          // 0 = adatok, 1 = fegyverek, 2 = itemek, 3 = ranglista
        int rangMod = 3;        // 1 = életerő, 2 = kill, 3 = XP szerinti ranglista

        // a Designerben megrajzolt elemek tömbökbe szedve, hogy ciklussal lehessen őket kezelni(ciklust csak tömbbel lehet írni, ezért berakjuk őket egy tömbbe (a konstruktorban).)
        Button[] menuGombok;
        Panel[] menuCsikok;
        Panel[] oldalak;
        Panel[] fegyverKartyak;
        Panel[] itemKartyak;
        Panel[] rangSorok;

        // színek (ugyanazok, mint a Designerben)
        Color sarga = Color.FromArgb(234, 190, 84);
        Color szoveg = Color.FromArgb(232, 234, 237);
        Color menuSzoveg = Color.FromArgb(200, 204, 210);
        Color menuHatter = Color.FromArgb(14, 15, 18);
        Color kartya = Color.FromArgb(32, 35, 41);
        Color mezo = Color.FromArgb(41, 45, 53);
        Color vonal = Color.FromArgb(58, 63, 72);
        Color sotet = Color.FromArgb(22, 24, 28);
        Color arany = Color.FromArgb(228, 174, 57);
        Color ezust = Color.FromArgb(190, 196, 204);
        Color bronz = Color.FromArgb(176, 112, 64);

        // ---------------------------------------------------------------
        //  INDULÁS
        // ---------------------------------------------------------------

        public Form1()
        {
            InitializeComponent();

            menuGombok = new Button[] { btnAdatok, btnFegyverek, btnItemek, btnRanglista };
            menuCsikok = new Panel[] { pnlCsik1, pnlCsik2, pnlCsik3, pnlCsik4 };
            oldalak = new Panel[] { pnlOldalAdatok, pnlOldalFegyverek, pnlOldalItemek, pnlOldalRanglista };
            fegyverKartyak = new Panel[] { pnlFegyver1, pnlFegyver2, pnlFegyver3, pnlFegyver4 };
            itemKartyak = new Panel[] { pnlItem1, pnlItem2, pnlItem3, pnlItem4 };
            rangSorok = new Panel[] { pnlRang1, pnlRang2, pnlRang3, pnlRang4,
                                      pnlRang5, pnlRang6, pnlRang7, pnlRang8 };

            JatekosokSorsol();
            Frissit();
        }

        // ---------------------------------------------------------------
        //  FÜGGVÉNYEK (játékos, fegyver, item, ranglista)
        // ---------------------------------------------------------------

        // Játékos létrehozása / lekérése.
        // Ha már van ilyen nevű játékos, azt adja vissza (nem sorsol újra semmit).
        // Ha még nincs, a szintet, életerőt, pajzsot és a többit a gép sorsolja.
        Jatekos JatekosInfo(string nev)
        {
            for (int i = 0; i < jatekosok.Count; i++)
            {
                if (jatekosok[i].Nev == nev)
                {
                    return jatekosok[i];
                }
            }

            if (jatekosok.Count >= 8)
            {
                return null;
            }

            Jatekos uj = new Jatekos();
            uj.Nev = nev;
            uj.Szint = rnd.Next(1, 201);
            uj.Eletero = rnd.Next(0, 101);
            uj.Pajzs = rnd.Next(0, 101);
            uj.Kill = rnd.Next(0, 51);
            uj.XpSzinten = rnd.Next(0, Jatekos.XpSzintenkent);
            jatekosok.Add(uj);

            // 4 fegyver: kategóriánként egy (rifle, pisztoly, kés, kesztyű)
            for (int i = 0; i < 4; i++)
            {
                FegyverHozzaad(uj);
            }

            // 1-4 gránát
            int db = rnd.Next(1, 5);
            for (int i = 0; i < db; i++)
            {
                ItemHozzaad(uj);
            }
            return uj;
        }

        // Új fegyvert ad a játékosnak: kategóriánként egyet (rifle, pisztoly, kés, kesztyű),
        // a kategória 8 skinjéből sorsol. Visszatér az új fegyverrel, vagy null-lal, ha nincs több hely.
        Targy FegyverHozzaad(Jatekos j)
        {
            int kategoria = j.Fegyverek.Count;
            if (kategoria >= 4)
            {
                return null;
            }

            // melyik kategória 8 skinjéből sorsolunk
            Targy[] lista;
            if (kategoria == 0)
            {
                lista = rifleLista;
            }
            else if (kategoria == 1)
            {
                lista = pisztolyLista;
            }
            else if (kategoria == 2)
            {
                lista = kesLista;
            }
            else
            {
                lista = kesztyuLista;
            }

            Targy minta = lista[rnd.Next(0, 8)];
            Targy uj = new Targy(minta.Nev, minta.Kep, minta.Max);
            if (uj.Max > 0)
            {
                uj.Loszer = rnd.Next(0, uj.Max + 1);
            }
            j.Fegyverek.Add(uj);
            return uj;
        }

        // Új itemet (gránátot) ad a játékosnak. Egyszerre max. 4 itemje lehet.
        // Mint a valódi játékban: minden gránátból csak 1 lehet nála, a Flashbangből 2.
        Targy ItemHozzaad(Jatekos j)
        {
            if (j.Itemek.Count >= 4)
            {
                return null;
            }

            // addig sorsolunk, amíg olyan gránátot nem kapunk, amiből még lehet nála
            while (true)
            {
                Targy minta = itemLista[rnd.Next(0, itemLista.Length)];

                // hány ilyen gránátja van már
                int darab = 0;
                for (int i = 0; i < j.Itemek.Count; i++)
                {
                    if (j.Itemek[i].Nev == minta.Nev)
                    {
                        darab++;
                    }
                }

                // a Flashbangből 2 lehet, a többiből csak 1
                int limit = 1;
                if (minta.Nev == "Flashbang")
                {
                    limit = 2;
                }

                if (darab < limit)
                {
                    Targy uj = new Targy(minta.Nev, minta.Kep, 0);
                    j.Itemek.Add(uj);
                    return uj;
                }
            }
        }

        // Az érték, ami szerint rangsorolunk: 1 = életerő, 2 = kill, 3 = XP
        int Ertek(Jatekos j, int mod)
        {
            if (mod == 1)
            {
                return j.Eletero;
            }
            if (mod == 2)
            {
                return j.Kill;
            }
            return j.OsszXp();
        }

        // Ranglista: 1 = életerő, 2 = kill, 3 = XP szerint, csökkenő sorrendben
        Jatekos[] Rangsor(int mod)
        {
            Jatekos[] t = jatekosok.ToArray();
            for (int i = 0; i < t.Length - 1; i++)
            {
                for (int j = i + 1; j < t.Length; j++)
                {
                    if (Ertek(t[j], mod) > Ertek(t[i], mod))
                    {
                        Jatekos csere = t[i];
                        t[i] = t[j];
                        t[j] = csere;
                    }
                }
            }
            return t;
        }

        // A 16 névből kisorsol 8-at, és létrehozza a játékosokat
        void JatekosokSorsol()
        {
            List<string> keszlet = new List<string>(nevek);
            for (int i = 0; i < 8; i++)
            {
                int hely = rnd.Next(0, keszlet.Count);
                string nev = keszlet[hely];
                keszlet.RemoveAt(hely);

                JatekosInfo(nev);
                cmbJatekos.Items.Add(nev);
            }
            cmbJatekos.SelectedIndex = 0;
        }

        // ---------------------------------------------------------------
        //  SEGÉDFÜGGVÉNYEK A MEGJELENÍTÉSHEZ
        // ---------------------------------------------------------------

        // Egy panelen belül megkeresi azt az elemet, aminek a Tag-je megegyezik a megadottal
        //Hogy ne kelljen 4-szer ugyanazt a kódot leírni, minden elemnek adtunk egy Tag címkét (nev, kep, loszer...), és a Keres függvény ez alapján találja meg:
        Control Keres(Control szulo, string tag)
        {
            foreach (Control c in szulo.Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == tag)
                {
                    return c;
                }
            }
            return null;
        }

        // Képet tölt a PictureBox-ba a "kepek" mappából
        void KepBetolt(PictureBox pb, string kep)
        {
            if (pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }
            string ut = Path.Combine(Application.StartupPath, "kepek");
            ut = Path.Combine(ut, kep);
            if (File.Exists(ut))
            {
                pb.Image = Image.FromFile(ut);
            }
        }

        // ---------------------------------------------------------------
        //  MEGJELENÍTÉS
        // ---------------------------------------------------------------

        // Mindent frissít: melyik oldal látszik, és annak a tartalmát
        void Frissit()
        {
            if (aktiv == null)
            {
                return;
            }

            // oldalak és menü
            for (int i = 0; i < 4; i++)
            {
                oldalak[i].Visible = (i == oldal);
                menuCsikok[i].Visible = (i == oldal);
                if (i == oldal)
                {
                    menuGombok[i].BackColor = kartya;
                    menuGombok[i].ForeColor = sarga;
                }
                else
                {
                    menuGombok[i].BackColor = menuHatter;
                    menuGombok[i].ForeColor = menuSzoveg;
                }
            }

            lblAktiv.Text = aktiv.Nev;

            if (oldal == 0)
            {
                AdatokFrissit();
            }
            else if (oldal == 1)
            {
                FegyverekFrissit();
            }
            else if (oldal == 2)
            {
                ItemekFrissit();
            }
            else
            {
                RanglistaFrissit();
            }
        }

        void AdatokFrissit()
        {
            lblNev.Text = aktiv.Nev;
            lblBalNev.Text = aktiv.Nev;
            KepBetolt(pbJatekos, "jatekosok\\" + aktiv.Nev.ToLower() + ".png");

            lblSzint.Text = aktiv.Szint.ToString();
            lblKill.Text = aktiv.Kill.ToString();

            lblEletero.Text = aktiv.Eletero.ToString();
            pnlEleteroSav.Width = pnlEleteroHatter.Width * aktiv.Eletero / 100;

            lblPajzs.Text = aktiv.Pajzs.ToString();
            pnlPajzsSav.Width = pnlPajzsHatter.Width * aktiv.Pajzs / 100;

            lblXp.Text = aktiv.XpSzinten.ToString("N0") + " / " + Jatekos.XpSzintenkent.ToString("N0") + " XP";
            pnlXpSav.Width = pnlXpHatter.Width * aktiv.XpSzinten / Jatekos.XpSzintenkent;

            lblOsszXp.Text = aktiv.OsszXp().ToString("N0");
        }

        void FegyverekFrissit()
        {
            lblFegyverNev.Text = aktiv.Nev;

            for (int i = 0; i < 4; i++)
            {
                Panel k = fegyverKartyak[i];
                Targy f = aktiv.Fegyverek[i];

                PictureBox kep = (PictureBox)Keres(k, "kep");
                Label nev = (Label)Keres(k, "nev");
                Label loszer = (Label)Keres(k, "loszer");
                Panel sav = (Panel)Keres(k, "loszersav");
                Panel hatter = (Panel)Keres(k, "loszerhatter");

                KepBetolt(kep, f.Kep);
                nev.Text = f.Nev;

                if (f.Max > 0)
                {
                    loszer.Text = f.Loszer + " / " + f.Max;
                    sav.Width = hatter.Width * f.Loszer / f.Max;
                    loszer.Visible = true;
                    sav.Visible = true;
                    hatter.Visible = true;
                }
                else
                {
                    // kés és kesztyű: nincs lőszer
                    loszer.Visible = false;
                    sav.Visible = false;
                    hatter.Visible = false;
                }
            }
        }

        void ItemekFrissit()
        {
            lblItemNev.Text = aktiv.Nev;

            for (int i = 0; i < 4; i++)
            {
                Panel k = itemKartyak[i];
                if (i < aktiv.Itemek.Count)
                {
                    Targy t = aktiv.Itemek[i];
                    PictureBox kep = (PictureBox)Keres(k, "kep");
                    Label nev = (Label)Keres(k, "nev");
                    KepBetolt(kep, t.Kep);
                    nev.Text = t.Nev;
                    k.Visible = true;
                }
                else
                {
                    // nincs ennyi itemje a játékosnak
                    k.Visible = false;
                }
            }
        }

        void RanglistaFrissit()
        {
            Jatekos[] sor = Rangsor(rangMod);

            for (int i = 0; i < 8; i++)
            {
                Panel k = rangSorok[i];
                Jatekos j = sor[i];

                Panel csik = (Panel)Keres(k, "csik");
                Label hely = (Label)Keres(k, "hely");
                Label nev = (Label)Keres(k, "nev");
                Label szint = (Label)Keres(k, "szint");
                Label kill = (Label)Keres(k, "kill");
                Label eletero = (Label)Keres(k, "eletero");
                Label xp = (Label)Keres(k, "xp");

                hely.Text = "#" + (i + 1);
                nev.Text = j.Nev;
                szint.Text = j.Szint.ToString();
                kill.Text = j.Kill.ToString();
                eletero.Text = j.Eletero.ToString();
                xp.Text = j.OsszXp().ToString("N0");

                // az első három helyezett csíkja arany, ezüst, bronz
                if (i == 0)
                {
                    csik.BackColor = arany;
                }
                else if (i == 1)
                {
                    csik.BackColor = ezust;
                }
                else if (i == 2)
                {
                    csik.BackColor = bronz;
                }
                else
                {
                    csik.BackColor = vonal;
                }

                // az az oszlop sárga, ami szerint rangsorolunk
                eletero.ForeColor = (rangMod == 1) ? sarga : szoveg;
                kill.ForeColor = (rangMod == 2) ? sarga : szoveg;
                xp.ForeColor = (rangMod == 3) ? sarga : szoveg;
            }

            // a három gomb közül az aktív sárga
            RangGombSzin(btnRangHp, rangMod == 1);
            RangGombSzin(btnRangKill, rangMod == 2);
            RangGombSzin(btnRangXp, rangMod == 3);
        }

        void RangGombSzin(Button b, bool aktivE)
        {
            if (aktivE)
            {
                b.BackColor = sarga;
                b.ForeColor = sotet;
            }
            else
            {
                b.BackColor = mezo;
                b.ForeColor = menuSzoveg;
            }
        }

        // ---------------------------------------------------------------
        //  ESEMÉNYEK
        // ---------------------------------------------------------------

        private void btnAdatok_Click(object sender, EventArgs e)
        {
            oldal = 0;
            Frissit();
        }

        private void btnFegyverek_Click(object sender, EventArgs e)
        {
            oldal = 1;
            Frissit();
        }

        private void btnItemek_Click(object sender, EventArgs e)
        {
            oldal = 2;
            Frissit();
        }

        private void btnRanglista_Click(object sender, EventArgs e)
        {
            oldal = 3;
            Frissit();
        }

        private void btnKilepes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbJatekos_SelectedIndexChanged(object sender, EventArgs e)
        {
            aktiv = JatekosInfo(cmbJatekos.SelectedItem.ToString());
            Frissit();
        }

        private void btnRangHp_Click(object sender, EventArgs e)
        {
            rangMod = 1;
            Frissit();
        }

        private void btnRangKill_Click(object sender, EventArgs e)
        {
            rangMod = 2;
            Frissit();
        }

        private void btnRangXp_Click(object sender, EventArgs e)
        {
            rangMod = 3;
            Frissit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Mentes();
        }

        // ---------------------------------------------------------------
        //  KILÉPÉSKOR: ranglista + minden játékos adata fájlba
        // ---------------------------------------------------------------

        void Mentes()
        {
            StringBuilder sb = new StringBuilder();

            string[] cimek = { "", "ÉLETERŐ", "KILL", "XP" };
            for (int mod = 1; mod <= 3; mod++)
            {
                sb.AppendLine("RANGLISTA - " + cimek[mod] + " alapján");
                Jatekos[] sor = Rangsor(mod);
                for (int i = 0; i < sor.Length; i++)
                {
                    sb.AppendLine((i + 1) + ". " + sor[i].Nev
                        + " | Életerő: " + sor[i].Eletero
                        + " | Kill: " + sor[i].Kill
                        + " | XP: " + sor[i].OsszXp());
                }
                sb.AppendLine();
            }

            sb.AppendLine("JÁTÉKOSADATOK");
            for (int i = 0; i < jatekosok.Count; i++)
            {
                Jatekos j = jatekosok[i];
                sb.AppendLine();
                sb.AppendLine("Játékosnév: " + j.Nev);
                sb.AppendLine("Szint: " + j.Szint);
                sb.AppendLine("Életerő: " + j.Eletero);
                sb.AppendLine("Pajzs: " + j.Pajzs);
                sb.AppendLine("Kill: " + j.Kill);
                sb.AppendLine("XP: " + j.OsszXp());
                sb.AppendLine("Fegyver/Lőszer:");
                for (int k = 0; k < j.Fegyverek.Count; k++)
                {
                    Targy f = j.Fegyverek[k];
                    if (f.Max > 0)
                    {
                        sb.AppendLine("  " + f.Nev + " " + f.Loszer + "/" + f.Max);
                    }
                    else
                    {
                        sb.AppendLine("  " + f.Nev);
                    }
                }
                sb.AppendLine("Itemek:");
                for (int k = 0; k < j.Itemek.Count; k++)
                {
                    sb.AppendLine("  " + j.Itemek[k].Nev);
                }
            }

            string ut = Path.Combine(Application.StartupPath, "jatekosadatok.txt");
            File.WriteAllText(ut, sb.ToString(), Encoding.UTF8);
        }
    }

    // Egy fegyver vagy egy item (a fegyvernek van tárja, az itemnek nincs)
    class Targy
    {
        public string Nev;
        public string Kep;      // a "kepek" mappán belüli útvonal
        public int Max;         // tárkapacitás, 0 = nincs lőszer (kés, kesztyű, gránát)
        public int Loszer;      // aktuális lőszer

        public Targy(string nev, string kep, int max)
        {
            Nev = nev;
            Kep = kep;
            Max = max;
            Loszer = 0;
        }
    }

    class Jatekos
    {
        public const int XpSzintenkent = 80000;

        public string Nev;
        public int Szint;       // 1 - 200
        public int Kill;
        public int Eletero;     // 0 - 100
        public int Pajzs;       // 0 - 100
        public int XpSzinten;   // az aktuális szinten szerzett XP (0 - 79999)

        public List<Targy> Fegyverek = new List<Targy>();
        public List<Targy> Itemek = new List<Targy>();

        // az összes eddig szerzett XP
        public int OsszXp()
        {
            return (Szint - 1) * XpSzintenkent + XpSzinten;
        }
    }
}