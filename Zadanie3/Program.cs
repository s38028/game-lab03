class Program
{
    const int maxZdrowieGracza = 100;

    const int minAtakGracza = 10;
    const int maxAtakGracza = 20;

    const int leczenieMikstury = 25;
    const int bonusOselki = 5;
    const int regeneracjaPoWalce = 20;

    const int xpZaPotwora = 50;
    const int xpNaPoziom = 100;

    static void Main()
    {
        Graj();
    }

    static void Graj()
    {
        int zdrowieGracza = maxZdrowieGracza;
        int bonusAtaku = 0;
        int pokonani = 0;
        int poziom = 1;
        int xp = 0;

        bool gameOver = false;

        PrzygotujBestiariusz(
            out string[] nazwyPotworow,
            out int[] hpPotworow,
            out int[] minObrazeniaPotworow,
            out int[] maxObrazeniaPotworow);

        if (!SprawdzBestiariusz(nazwyPotworow, hpPotworow,
            minObrazeniaPotworow, maxObrazeniaPotworow))
        {
            Console.WriteLine("Błąd: niespójne tablice bestiariusza.");
            return;
        }

        string[] plecak = PrzygotujPlecak();
        string[] mozliweLupy = { "Mikstura zdrowia", "Osełka" };

        Random random = new Random();

        char[,] mapa = WygenerujMape();

        int wierszGracza = 1;
        int kolumnaGracza = 1;
        int liczbaPotworow = PoliczPola(mapa, 'P');

        Console.WriteLine("=== WYPRAWA DO LOCHU ===");

        while (!gameOver)
        {
            WyswietlStanEksploracji(mapa, zdrowieGracza);

            char kierunek = WybierzKierunek();

            gameOver = ObsluzRuch(mapa, kierunek,
                ref wierszGracza, ref kolumnaGracza,
                nazwyPotworow, hpPotworow,
                minObrazeniaPotworow, maxObrazeniaPotworow,
                plecak, mozliweLupy,
                ref zdrowieGracza, ref bonusAtaku,
                ref pokonani, ref xp, ref poziom,
                liczbaPotworow, random);
        }
    }

    static void PrzygotujBestiariusz(
        out string[] nazwyPotworow,
        out int[] hpPotworow,
        out int[] minObrazeniaPotworow,
        out int[] maxObrazeniaPotworow)
    {
        nazwyPotworow = new string[]
        {
            "Goblin", "Szkielet", "Ork", "Troll"
        };

        hpPotworow = new int[] { 50, 60, 80, 100 };

        minObrazeniaPotworow = new int[] { 25, 10, 15, 20 };

        maxObrazeniaPotworow = new int[] { 40, 20, 25, 30 };
    }

    static string[] PrzygotujPlecak()
    {
        return new string[5]
        {
            "Mikstura zdrowia",
            "Osełka",
            "Mikstura zdrowia",
            "",
            ""
        };
    }

    static bool ObsluzRuch(
        char[,] mapa, char kierunek,
        ref int wierszGracza, ref int kolumnaGracza,
        string[] nazwyPotworow, int[] hpPotworow,
        int[] minObrazeniaPotworow,
        int[] maxObrazeniaPotworow,
        string[] plecak, string[] mozliweLupy,
        ref int zdrowieGracza, ref int bonusAtaku,
        ref int pokonani, ref int xp, ref int poziom,
        int liczbaPotworow, Random random)
    {
        int poprzedniWiersz = wierszGracza;
        int poprzedniaKolumna = kolumnaGracza;

        bool udanyRuch = SprobujPrzesunacGracza(
            mapa, ref wierszGracza, ref kolumnaGracza,
            kierunek, out char napotkanePole);

        if (!udanyRuch)
        {
            ObsluzZablokowanyRuch(mapa, napotkanePole);
            return false;
        }

        return ObsluzNapotkanePole(
            mapa, napotkanePole,
            ref wierszGracza, ref kolumnaGracza,
            poprzedniWiersz, poprzedniaKolumna,
            nazwyPotworow, hpPotworow,
            minObrazeniaPotworow, maxObrazeniaPotworow,
            plecak, mozliweLupy,
            ref zdrowieGracza, ref bonusAtaku,
            ref pokonani, ref xp, ref poziom,
            liczbaPotworow, random);
    }

    static void ObsluzZablokowanyRuch(
        char[,] mapa, char napotkanePole)
    {
        if (napotkanePole == 'W')
        {
            ObsluzWyjscie(mapa);
        }
        else
        {
            Console.WriteLine("Ruch jest zablokowany!");
        }
    }

    static bool ObsluzNapotkanePole(
        char[,] mapa, char napotkanePole,
        ref int wierszGracza, ref int kolumnaGracza,
        int poprzedniWiersz, int poprzedniaKolumna,
        string[] nazwyPotworow, int[] hpPotworow,
        int[] minObrazeniaPotworow,
        int[] maxObrazeniaPotworow,
        string[] plecak, string[] mozliweLupy,
        ref int zdrowieGracza, ref int bonusAtaku,
        ref int pokonani, ref int xp, ref int poziom,
        int liczbaPotworow, Random random)
    {
        switch (napotkanePole)
        {
            case 'P':
                bool wygranaWalka = RozegrajWalke(
                    nazwyPotworow, hpPotworow,
                    minObrazeniaPotworow, maxObrazeniaPotworow,
                    plecak, mozliweLupy,
                    ref zdrowieGracza, ref bonusAtaku,
                    out bool ucieczka, random);

                return ObsluzWynikWalki(
                    wygranaWalka, ucieczka,
                    mapa, ref wierszGracza, ref kolumnaGracza,
                    poprzedniWiersz, poprzedniaKolumna,
                    napotkanePole,
                    ref pokonani, ref xp, ref poziom,
                    ref zdrowieGracza, liczbaPotworow);

            case 'S':
                OtworzSkrzynie(plecak, mozliweLupy,
                    ref zdrowieGracza, random);

                return false;

            case 'W':
                return ObsluzWyjscie(mapa);

            default:
                return false;
        }
    }

    static bool ObsluzWynikWalki(
        bool wygranaWalka, bool ucieczka,
        char[,] mapa,
        ref int wierszGracza, ref int kolumnaGracza,
        int poprzedniWiersz, int poprzedniaKolumna,
        char napotkanePole,
        ref int pokonani, ref int xp, ref int poziom,
        ref int zdrowieGracza, int liczbaPotworow)
    {
        if (wygranaWalka)
        {
            ObsluzZwyciestwo(ref pokonani, ref xp,
                ref poziom, ref zdrowieGracza, liczbaPotworow);

            return false;
        }

        if (ucieczka)
        {
            CofnijGracza(mapa,
                ref wierszGracza, ref kolumnaGracza,
                poprzedniWiersz, poprzedniaKolumna,
                napotkanePole);

            Console.WriteLine("Gracz uciekł z walki!");

            return false;
        }

        Console.WriteLine("GAME OVER! Bohater poległ w lochu!");

        return true;
    }

    static int WybierzAkcje()
    {
        int wybor;
        bool poprawnyWybor;

        do
        {
            Console.WriteLine();
            Console.WriteLine("[1] Atak mieczem");
            Console.WriteLine("[2] Otwórz plecak i użyj przedmiotu");
            Console.WriteLine("[3] Ucieczka");
            Console.Write("Wybierz akcję: ");

            poprawnyWybor = int.TryParse(Console.ReadLine(), out wybor)
                && wybor >= 1 && wybor <= 3;

            if (!poprawnyWybor)
            {
                Console.WriteLine("Nieprawidłowy wybór. Wybierz 1, 2 lub 3.");
            }

        } while (!poprawnyWybor);

        return wybor;
    }

    static int WykonajAtak(int zdrowieCelu, int minAtak,
        int maxAtak, string atakujacy, Random random)
    {
        int silaAtaku = random.Next(minAtak, maxAtak + 1);

        zdrowieCelu = Math.Max(0, zdrowieCelu - silaAtaku);

        Console.WriteLine($"{atakujacy} zadaje {silaAtaku} obrażeń.");

        return zdrowieCelu;
    }

    static void WyswietlStanWalki(
        int zdrowieGracza, int zdrowiePotwora)
    {
        Console.WriteLine($"HP gracza: {zdrowieGracza}");
        Console.WriteLine($"HP potwora: {zdrowiePotwora}");
        Console.WriteLine("-------------------------");
    }

    static bool SprawdzBestiariusz(
        string[] nazwyPotworow,
        int[] hpPotworow,
        int[] minObrazeniaPotworow,
        int[] maxObrazeniaPotworow)
    {
        return nazwyPotworow.Length == hpPotworow.Length
            && nazwyPotworow.Length == minObrazeniaPotworow.Length
            && nazwyPotworow.Length == maxObrazeniaPotworow.Length;
    }

    static void WyswietlPlecak(string[] plecak)
    {
        Console.WriteLine("=== PLECAK ===");

        for (int i = 0; i < plecak.Length; i++)
        {
            if (plecak[i] == "")
            {
                Console.WriteLine($"[{i + 1}] Puste miejsce");
            }
            else
            {
                Console.WriteLine($"[{i + 1}] {plecak[i]}");
            }
        }
    }

    static bool DodajPrzedmiot(string[] plecak, string przedmiot)
    {
        for (int i = 0; i < plecak.Length; i++)
        {
            if (plecak[i] == "")
            {
                plecak[i] = przedmiot;
                return true;
            }
        }

        return false;
    }

    static bool UzyjPrzedmiotu(
        string[] plecak, int indeks,
        ref int hpGracza, ref int bonusAtaku,
        int maxHp = 100)
    {
        if (indeks < 0 || indeks >= plecak.Length)
        {
            return false;
        }

        if (plecak[indeks] == "")
        {
            return false;
        }

        if (plecak[indeks] == "Mikstura zdrowia")
        {
            hpGracza = Math.Min(maxHp, hpGracza + leczenieMikstury);
        }
        else if (plecak[indeks] == "Osełka")
        {
            bonusAtaku += bonusOselki;

            Console.WriteLine($"Zwiększono siłę ataku o {bonusOselki}.");
            Console.WriteLine($"Aktualny bonus do ataku: +{bonusAtaku}");
        }
        else
        {
            return false;
        }

        plecak[indeks] = "";

        return true;
    }

    static char[,] WygenerujMape()
    {
        char[,] mapa =
        {
            { '#', '#', '#', '#', '#', '#' },
            { '#', 'G', '.', 'P', '.', '#' },
            { '#', '.', '#', '#', 'S', '#' },
            { '#', 'S', '.', 'P', '.', '#' },
            { '#', 'P', '.', '.', 'W', '#' },
            { '#', '#', '#', '#', '#', '#' }
        };

        return mapa;
    }

    static void WyswietlMape(char[,] mapa)
    {
        for (int wiersz = 0; wiersz < mapa.GetLength(0); wiersz++)
        {
            for (int kolumna = 0; kolumna < mapa.GetLength(1); kolumna++)
            {
                Console.Write(mapa[wiersz, kolumna] + " ");
            }

            Console.WriteLine();
        }
    }

    static int PoliczPola(char[,] mapa, char symbol)
    {
        int licznik = 0;

        for (int wiersz = 0; wiersz < mapa.GetLength(0); wiersz++)
        {
            for (int kolumna = 0; kolumna < mapa.GetLength(1); kolumna++)
            {
                if (mapa[wiersz, kolumna] == symbol)
                {
                    licznik++;
                }
            }
        }

        return licznik;
    }

    static bool SprobujPrzesunacGracza(
        char[,] mapa,
        ref int wierszGracza, ref int kolumnaGracza,
        char kierunek, out char napotkanePole)
    {
        napotkanePole = ' ';

        int nowyWiersz = wierszGracza;
        int nowaKolumna = kolumnaGracza;

        switch (char.ToUpper(kierunek))
        {
            case 'W':
                nowyWiersz--;
                break;

            case 'S':
                nowyWiersz++;
                break;

            case 'A':
                nowaKolumna--;
                break;

            case 'D':
                nowaKolumna++;
                break;

            default:
                return false;
        }

        if (nowyWiersz < 0 || nowyWiersz >= mapa.GetLength(0) ||
            nowaKolumna < 0 || nowaKolumna >= mapa.GetLength(1))
        {
            return false;
        }

        napotkanePole = mapa[nowyWiersz, nowaKolumna];

        if (napotkanePole == '#')
        {
            return false;
        }

        if (napotkanePole == 'W' && PoliczPola(mapa, 'P') > 0)
        {
            return false;
        }

        mapa[wierszGracza, kolumnaGracza] = '.';
        mapa[nowyWiersz, nowaKolumna] = 'G';

        wierszGracza = nowyWiersz;
        kolumnaGracza = nowaKolumna;

        return true;
    }

    static bool RozegrajWalke(
        string[] nazwyPotworow,
        int[] hpPotworow,
        int[] minObrazeniaPotworow,
        int[] maxObrazeniaPotworow,
        string[] plecak,
        string[] mozliweLupy,
        ref int zdrowieGracza,
        ref int bonusAtaku,
        out bool ucieczka,
        Random random)
    {
        ucieczka = false;

        int indeksPotwora = random.Next(0, nazwyPotworow.Length);

        string nazwaPotwora = nazwyPotworow[indeksPotwora];
        int zdrowiePotwora = hpPotworow[indeksPotwora];
        int minAtakPotwora = minObrazeniaPotworow[indeksPotwora];
        int maxAtakPotwora = maxObrazeniaPotworow[indeksPotwora];

        Console.WriteLine($"=== WALKA: {nazwaPotwora} ===");
        Console.WriteLine($"HP potwora: {zdrowiePotwora}");

        while (zdrowieGracza > 0 && zdrowiePotwora > 0)
        {
            int wybor = WybierzAkcje();

            if (wybor == 3)
            {
                ucieczka = true;
                return false;
            }
            else if (wybor == 2)
            {
                WyswietlPlecak(plecak);

                Console.Write("Podaj nazwę przedmiotu: ");
                string nazwa = Console.ReadLine() ?? "";

                if (!ZnajdzPrzedmiot(plecak, nazwa, out int indeks))
                {
                    Console.WriteLine("Nie znaleziono przedmiotu.");
                    continue;
                }

                if (UzyjPrzedmiotu(plecak, indeks, ref zdrowieGracza,
                    ref bonusAtaku, maxZdrowieGracza))
                {
                    Console.WriteLine("Przedmiot został użyty.");
                }
                else
                {
                    Console.WriteLine("Nie można użyć przedmiotu.");
                    continue;
                }
            }
            else
            {
                zdrowiePotwora = WykonajAtak(
                    zdrowiePotwora, minAtakGracza + bonusAtaku,
                    maxAtakGracza + bonusAtaku, "Gracz", random);
            }

            if (zdrowiePotwora > 0)
            {
                zdrowieGracza = WykonajAtak(
                    zdrowieGracza, minAtakPotwora, maxAtakPotwora,
                    nazwaPotwora, random);
            }

            WyswietlStanWalki(zdrowieGracza, zdrowiePotwora);
        }

        if (zdrowieGracza == 0)
        {
            return false;
        }

        Console.WriteLine($"ZWYCIĘSTWO! Pokonany potwór: {nazwaPotwora}!");

        string lup = mozliweLupy[random.Next(0, mozliweLupy.Length)];

        Console.WriteLine($"Zdobyty łup: {lup}");

        if (DodajPrzedmiot(plecak, lup))
        {
            Console.WriteLine("Dodano przedmiot do plecaka.");
        }
        else
        {
            Console.WriteLine("Plecak jest pełny!");
        }

        WyswietlPlecak(plecak);

        return true;
    }

    static void ObsluzZwyciestwo(
        ref int pokonani, ref int xp,
        ref int poziom, ref int zdrowieGracza,
        int liczbaPotworow)
    {
        pokonani++;
        xp += xpZaPotwora;

        Console.WriteLine($"Zdobyto {xpZaPotwora} XP.");

        if (xp >= xpNaPoziom)
        {
            xp -= xpNaPoziom;
            poziom++;

            Console.WriteLine($"AWANS! Osiągnięto poziom {poziom}!");
        }

        zdrowieGracza = Math.Min(
            maxZdrowieGracza, zdrowieGracza + regeneracjaPoWalce);

        Console.WriteLine();
        Console.WriteLine("=== PODSUMOWANIE WALKI ===");
        Console.WriteLine($"Pokonani wrogowie: {pokonani}/{liczbaPotworow}");
        Console.WriteLine($"Poziom: {poziom}");
        Console.WriteLine($"XP: {xp}/{xpNaPoziom}");
        Console.WriteLine($"HP gracza: {zdrowieGracza}/{maxZdrowieGracza}");
        Console.WriteLine("-------------------------");
    }

    static void OtworzSkrzynie(
        string[] plecak, string[] mozliweLupy,
        ref int zdrowieGracza, Random random)
    {
        Console.WriteLine("=== SKRZYNIA ZE SKARBAMI ===");

        int rodzajNagrody = random.Next(0, 2);

        if (rodzajNagrody == 0)
        {
            string przedmiot = mozliweLupy[random.Next(0, mozliweLupy.Length)];

            Console.WriteLine($"Znaleziono: {przedmiot}");

            if (DodajPrzedmiot(plecak, przedmiot))
            {
                Console.WriteLine("Dodano przedmiot do plecaka.");
            }
            else
            {
                Console.WriteLine("Plecak jest pełny!");
            }
        }
        else
        {
            int poprzednieZdrowie = zdrowieGracza;

            zdrowieGracza = Math.Min(maxZdrowieGracza,
                zdrowieGracza + leczenieMikstury);

            Console.WriteLine($"Odzyskano {zdrowieGracza - poprzednieZdrowie} HP.");
        }

        WyswietlPlecak(plecak);
    }

    static bool ObsluzWyjscie(char[,] mapa)
    {
        int pozostalePotwory = PoliczPola(mapa, 'P');

        if (pozostalePotwory > 0)
        {
            Console.WriteLine("Wyjście jest zamknięte!");
            Console.WriteLine($"Pozostało potworów do pokonania: {pozostalePotwory}");

            return false;
        }

        Console.WriteLine("ZWYCIĘSTWO! Udało Ci się opuścić loch!");

        return true;
    }

    static char WybierzKierunek()
    {
        while (true)
        {
            Console.WriteLine("[W] Góra");
            Console.WriteLine("[S] Dół");
            Console.WriteLine("[A] Lewo");
            Console.WriteLine("[D] Prawo");
            Console.Write("Wybierz kierunek: ");

            string wybor = Console.ReadLine() ?? "";

            if (wybor.Length == 1)
            {
                char kierunek = char.ToUpper(wybor[0]);

                if (kierunek == 'W' || kierunek == 'S' ||
                    kierunek == 'A' || kierunek == 'D')
                {
                    return kierunek;
                }
            }

            Console.WriteLine("Nieprawidłowy kierunek.");
        }
    }

    static bool ZnajdzPrzedmiot(
        string[] plecak, string nazwa, out int indeks)
    {
        for (int i = 0; i < plecak.Length; i++)
        {
            if (plecak[i] != "" && plecak[i] == nazwa)
            {
                indeks = i;
                return true;
            }
        }

        indeks = -1;
        return false;
    }

    static void CofnijGracza(
        char[,] mapa,
        ref int wierszGracza, ref int kolumnaGracza,
        int poprzedniWiersz, int poprzedniaKolumna,
        char napotkanePole)
    {
        mapa[wierszGracza, kolumnaGracza] = napotkanePole;

        wierszGracza = poprzedniWiersz;
        kolumnaGracza = poprzedniaKolumna;

        mapa[wierszGracza, kolumnaGracza] = 'G';
    }

    static void WyswietlStanEksploracji(
        char[,] mapa, int zdrowieGracza)
    {
        WyswietlMape(mapa);

        Console.WriteLine($"HP gracza: {zdrowieGracza}/{maxZdrowieGracza}");
        Console.WriteLine($"Pozostałe potwory: {PoliczPola(mapa, 'P')}");
    }
}