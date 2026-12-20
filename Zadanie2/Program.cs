
const int maxZdrowieGracza = 100;
int zdrowieGracza = maxZdrowieGracza;

const int minAtakGracza = 10;
const int maxAtakGracza = 20;
int bonusAtaku = 0;

const int leczenieMikstury = 25;
const int bonusOselki = 5;

bool ucieczka = false;

string[] nazwyPotworow = { "Goblin", "Szkielet", "Ork", "Troll" };

int[] hpPotworow = { 50, 60, 80, 100 };

int[] minObrazeniaPotworow = { 25, 10, 15, 20 };

int[] maxObrazeniaPotworow = { 40, 20, 25, 30 };

string[] plecak = new string[5]
{
    "Mikstura zdrowia",
    "Osełka",
    "Mikstura zdrowia",
    "",
    "",
};
string[] mozliweLupy = { "Mikstura zdrowia", "Osełka" };

Random random = new Random();

if (!SprawdzBestiariusz(nazwyPotworow, hpPotworow,
    minObrazeniaPotworow, maxObrazeniaPotworow))
{
    Console.WriteLine("Błąd: niespójne tablice bestiariusza.");
    return;
}

int indeksPotwora = random.Next(0, nazwyPotworow.Length);
string nazwaPotwora = nazwyPotworow[indeksPotwora];
int zdrowiePotwora = hpPotworow[indeksPotwora];
int minAtakPotwora = minObrazeniaPotworow[indeksPotwora];
int maxAtakPotwora = maxObrazeniaPotworow[indeksPotwora];


Console.WriteLine($"=== WALKA: {nazwaPotwora} ===");

while (zdrowieGracza > 0 && zdrowiePotwora > 0 && !ucieczka)
{
    int wybor = WybierzAkcje();
    if (wybor == 3)
    {
        ucieczka = true;
        break;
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

if (ucieczka)
{
    Console.WriteLine("Gracz uciekł z walki!");
}
else if (zdrowiePotwora == 0)
{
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
}
else
{
    Console.WriteLine("PORAŻKA! GAME OVER!");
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

static int WykonajAtak(int zdrowieCelu, int minAtak, int maxAtak,
    string atakujacy, Random random)
{
    int silaAtaku = random.Next(minAtak, maxAtak + 1);
    zdrowieCelu = Math.Max(0, zdrowieCelu - silaAtaku);

    Console.WriteLine($"{atakujacy} zadaje {silaAtaku} obrażeń.");

    return zdrowieCelu;
}

static void WyswietlStanWalki(int zdrowieGracza, int zdrowiePotwora)
{
    Console.WriteLine($"HP gracza: {zdrowieGracza}");
    Console.WriteLine($"HP potwora: {zdrowiePotwora}");
    Console.WriteLine("-------------------------");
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

static bool ZnajdzPrzedmiot(string[] plecak, string nazwa, out int indeks)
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

static bool UzyjPrzedmiotu(string[] plecak, int indeks,
    ref int hpGracza, ref int bonusAtaku, int maxHp = 100)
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
    }
    else
    {
        return false;
    }

    plecak[indeks] = "";

    return true;
}

static bool SprawdzBestiariusz(string[] nazwyPotworow,
    int[] hpPotworow, int[] minObrazeniaPotworow,
    int[] maxObrazeniaPotworow)
{
    return nazwyPotworow.Length == hpPotworow.Length
        && nazwyPotworow.Length == minObrazeniaPotworow.Length
        && nazwyPotworow.Length == maxObrazeniaPotworow.Length;
}


//spojnosc tablic, 
// zadanie 1 - wczytaj liczbe, 
// czy skoro dodaje sie do plecaka przedmiot to powinno sie losowac kolejnego
//czy testy napisać?
//„Czy metoda WygenerujMape() powinna losowo rozmieszczać elementy lochu przy 
// każdym uruchomieniu programu, czy dopuszczalny jest z góry zdefiniowany układ mapy?”