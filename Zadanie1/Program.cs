
int zdrowieGracza = 100;
int zdrowiePotwora = 50;

const int minAtakGracza = 10;
const int maxAtakGracza = 20;
const int minAtakPotwora = 25;
const int maxAtakPotwora = 40;

int liczbaTur = 0;
int[] historiaObrazen = new int[30];

Random random = new Random();

Console.WriteLine("=== WALKA Z GOBLINEM ===");

while (zdrowieGracza > 0 && zdrowiePotwora > 0)
{

    int atakGracza = WylosujObrazenia(
        minAtakGracza, maxAtakGracza, random);

    zdrowiePotwora = Math.Max(0, zdrowiePotwora - atakGracza);

    Console.WriteLine($"Gracz zadaje {atakGracza} obrażeń.");

    if (liczbaTur < historiaObrazen.Length)
    {
        historiaObrazen[liczbaTur] = atakGracza;
        liczbaTur++;
    }

    if (zdrowiePotwora > 0)
    {
        int atakPotwora = WylosujObrazenia(
              minAtakPotwora, maxAtakPotwora, random);

        zdrowieGracza = Math.Max(0, zdrowieGracza - atakPotwora);

        Console.WriteLine($"Goblin zadaje {atakPotwora} obrażeń.");
    }

    WyswietlStanWalki(zdrowieGracza, zdrowiePotwora, liczbaTur);
}

if (zdrowieGracza > 0)
{
    Console.WriteLine("ZWYCIĘSTWO! Pokonałeś goblina!");
}
else
{
    Console.WriteLine("PORAŻKA! Goblin wygrał!");
}

Console.WriteLine();
Console.WriteLine("=== DZIENNIK TRAFIEŃ ===");

for (int i = 0; i < liczbaTur; i++)
{
    Console.WriteLine($"Tura {i + 1}: {historiaObrazen[i]} obrażeń");
}

Console.WriteLine();
Console.WriteLine("=== STATYSTYKI WALKI ===");

Console.WriteLine($"Łączne obrażenia: {ObliczSumeObrazen(historiaObrazen, liczbaTur)}");
Console.WriteLine($"Największe uderzenie: {ZnajdzMaksymalneUderzenie(historiaObrazen, liczbaTur)}");
Console.WriteLine($"Średnie obrażenia: {ObliczSrednieObrazenia(historiaObrazen, liczbaTur):F2}");

static int WczytajLiczbe(string komunikat, int min, int max)
{
    int liczba;
    bool poprawnaLiczba;

    do
    {
        Console.Write(komunikat);

        poprawnaLiczba = int.TryParse(Console.ReadLine(), out liczba)
            && liczba >= min && liczba <= max;

        if (!poprawnaLiczba)
        {
            Console.WriteLine($"Podaj liczbę od {min} do {max}.");
        }

    } while (!poprawnaLiczba);

    return liczba;
}

static int WylosujObrazenia(int min, int max, Random rng)
{
    return rng.Next(min, max + 1);
}


static void WyswietlStanWalki(int hpGracza, int hpPotwora, int numerTury)
{
    Console.WriteLine($"Tura: {numerTury}");
    Console.WriteLine($"HP gracza: {hpGracza}");
    Console.WriteLine($"HP potwora: {hpPotwora}");
    Console.WriteLine("-------------------------");
}

static int ObliczSumeObrazen(int[] historiaObrazen, int liczbaTur)
{
    int suma = 0;

    for (int i = 0; i < liczbaTur; i++)
    {
        suma += historiaObrazen[i];
    }

    return suma;
}

static int ZnajdzMaksymalneUderzenie(int[] historiaObrazen, int liczbaTur)
{
    int maksimum = 0;

    for (int i = 0; i < liczbaTur; i++)
    {
        if (historiaObrazen[i] > maksimum)
        {
            maksimum = historiaObrazen[i];
        }
    }

    return maksimum;
}

static double ObliczSrednieObrazenia(int[] historiaObrazen, int liczbaTur)
{
    if (liczbaTur == 0)
    {
        return 0;
    }

    int suma = ObliczSumeObrazen(historiaObrazen, liczbaTur);

    return (double)suma / liczbaTur;
}



