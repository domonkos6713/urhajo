using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace urhajoprojekt
{
    internal class Program
    {

        static Random random = new Random();
        static Stopwatch ora = new Stopwatch();


        static int lovesKozMs = 55;
        static int ujHajoKozMs = 1000;
        static int HajoKozMs = 500;

        static int palyaSorok = 20;
        static int palyaOszlopok = 43;

        static char[,] palyaMatrix = new char[palyaSorok, palyaOszlopok];
        static char[] palyaJatekos = new char[palyaOszlopok];

        static int jatekosPozicio = palyaOszlopok / 2;
        static int pontszam = 0;
        static bool fut = false;

        static int lejatszottJatekok = 0;
        static int osszPont = 0;
        static int personalBest = 0;
        static int megsemmisitettHajok = 0;
        static int kilottLovedekek = 0;
        static TimeSpan osszIdo = TimeSpan.Zero;
        static TimeSpan legjobbIdo = TimeSpan.Zero;



        static void Jatek()
        {
            Console.Clear();
            Console.CursorVisible = false;
            pontszam = 0;
            jatekosPozicio = palyaOszlopok / 2;
            palyaMatrix = new char[palyaSorok, palyaOszlopok];
            palyaJatekos = new char[palyaOszlopok];

            PalyaFeltoltes();

            ora.Reset();
            ora.Start();

            long utolsoLoves = 0;
            long ujHajo = 0;
            long utolsoHajoMozgas = 0;

            while (fut)
            {
                long most = ora.ElapsedMilliseconds;

                Iranyitas();

                if (most - utolsoLoves >= lovesKozMs)
                {
                    LovesMozgatas();
                    utolsoLoves = most;
                }

                if (most - ujHajo >= ujHajoKozMs)
                {
                    EllensegesHajo();
                    ujHajo = most;
                }

                if (most - utolsoHajoMozgas >= HajoKozMs)
                {
                    EllensegesHajoMozgatas();
                    utolsoHajoMozgas = most;
                }

                if (pontszam < 0)
                {
                    fut = false;
                }

                PalyaKirajzolasa();

            }

            ora.Stop();
            osszIdo += ora.Elapsed; 
            JatekVege();
        }

        static void PalyaFeltoltes()
        {
            for (int i = 0; i < palyaSorok; i++)
            {
                for (int j = 0; j < palyaOszlopok; j++)
                {
                    if (j == 0 || j == palyaOszlopok - 1)
                    {
                        palyaMatrix[i, j] = '|';
                    }
                    else
                    {
                        palyaMatrix[i, j] = ' ';
                    }
                }
            }

            for (int i = 0; i < palyaOszlopok; i++)
            {
                palyaJatekos[i] = ' ';
            }

            palyaJatekos[jatekosPozicio] = 'A';
            palyaJatekos[jatekosPozicio - 1] = '<';
            palyaJatekos[jatekosPozicio + 1] = '>';
        }

        static void JatekosMozgatasa()
        {
            for (int i = 0; i < palyaOszlopok; i++)
            {
                palyaJatekos[i] = ' ';
            }

            palyaJatekos[jatekosPozicio] = 'A';
            palyaJatekos[jatekosPozicio - 1] = '<';
            palyaJatekos[jatekosPozicio + 1] = '>';
        }

        static void PalyaKirajzolasa()
        {

            Console.SetCursorPosition(0, 0);

            for (int i = 0; i <= (palyaOszlopok - 12) / 2; i++)
            {
                Console.Write("=");
            }
            Console.Write("Űrhajó Játék");
            for (int i = 0; i <= (palyaOszlopok - 12) / 2; i++)
            {
                Console.Write("=");
            }

            Console.SetCursorPosition(0, 1);
            for (int i = 0; i < palyaSorok; i++)
            {
                for (int j = 0; j < palyaOszlopok; j++)
                {
                    Console.Write(palyaMatrix[i, j]);
                }

                Console.WriteLine();
            }

            for (int i = 0; i < palyaOszlopok; i++)
            {
                Console.Write(palyaJatekos[i]);
            }

            Console.SetCursorPosition(0, palyaSorok+2);
            for (int i = 0; i <= palyaOszlopok; i++)
            {
                Console.Write("=");
            }

            Console.SetCursorPosition(0, palyaSorok + 3);
            Console.Write("Pontszámod: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(pontszam);
            Console.ForegroundColor = ConsoleColor.White;

            Console.SetCursorPosition(0, palyaSorok + 4);
            Console.Write("Idő: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(ora.Elapsed.ToString(@"hh\:mm\:ss"));
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Iranyitas()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                switch (gomb.Key)
                {
                    case ConsoleKey.LeftArrow:
                    case ConsoleKey.A:
                        if (jatekosPozicio-1 > 0)
                        {
                            jatekosPozicio -= 1;
                            JatekosMozgatasa();
                        }
                        break;


                    case ConsoleKey.RightArrow:
                    case ConsoleKey.D:
                        if (jatekosPozicio+1 < palyaOszlopok-1)
                        {
                            jatekosPozicio += 1;
                            JatekosMozgatasa();
                        }
                        break;

                    case ConsoleKey.UpArrow:
                    case ConsoleKey.Spacebar:
                        kilottLovedekek += 1;
                        Loves();
                        break;

                    case ConsoleKey.Escape:
                        fut = false;
                        break;
                    
                }
            }
        }

        static void Loves()
        {
            if (palyaMatrix[palyaSorok - 1, jatekosPozicio] == ' ')
            {
                palyaMatrix[palyaSorok - 1, jatekosPozicio] = 'I';
            }
        }

        static void LovesMozgatas()
        {
            for (int i = 0; i < palyaSorok; i++)
            {
                for (int j = 0; j < palyaOszlopok; j++)
                {
                    if (palyaMatrix[i,j] == 'I')
                    {
                        if (i == 0) {
                            palyaMatrix[i,j] = ' ';
                        }
                        else
                        {
                            if (palyaMatrix[i - 1,j ] == 'W')
                            {
                                palyaMatrix[i,j ] = ' ';
                                palyaMatrix[i - 1, j ] = ' ';
                                pontszam += 1;
                                megsemmisitettHajok += 1;
                                osszPont += 1;
                            }
                            else if (palyaMatrix[i - 1,j] == ' ')
                            {
                                palyaMatrix[i, j] = ' ';
                                palyaMatrix[i - 1, j] = 'I';
                            }
                        }
                    }
                  
                    
                }
            }
        }

        static void EllensegesHajo()
        {
            int ujHajoHely = random.Next(1, palyaOszlopok - 1);

            if (palyaMatrix[0, ujHajoHely] == ' ')
            {
                palyaMatrix[0, ujHajoHely] = 'W';
            }
        }

        static void EllensegesHajoMozgatas()
        {
            for (int i = palyaSorok-1; i >= 0; i--)
            {
                for (int j = 0; j < palyaOszlopok; j++)
                {
                    if (palyaMatrix[i, j] == 'W')
                    {
                        if (i == palyaSorok - 1)
                        {
                            if (j == jatekosPozicio || j == jatekosPozicio-1 || j == jatekosPozicio+1)
                            {
                                fut = false;  
                            }

                            else 
                            {
                                palyaMatrix[i, j] = ' ';
                                pontszam -= 1;
                                osszPont -= 1;
                            }
                        }

                        else
                        {
                            if (palyaMatrix[i + 1, j] == ' ')
                            {
                                palyaMatrix[i, j] = ' ';
                                palyaMatrix[i + 1, j] = 'W';
                            }
                        }
                     }
                }
            }
        }

        static void JatekVege()
        {
            Console.Clear();
            Console.CursorVisible = true;
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("==============Játék Vége==============");
            if (ora.Elapsed > legjobbIdo)
            {
                Console.WriteLine("Játékidő: " + ora.Elapsed.ToString(@"hh\:mm\:ss") + " (saját rekord)");
                legjobbIdo = ora.Elapsed;
            }
            else
            {
                Console.WriteLine("Játékidő: " + ora.Elapsed.ToString(@"hh\:mm\:ss"));
            }

            if (pontszam > personalBest)
            {
                Console.WriteLine("Elért pontszámod: " + pontszam + " (saját rekord)");
                personalBest = pontszam;
            }
            else
            {
                Console.WriteLine("Elért pontszámod: " + pontszam);
            }

            Console.WriteLine("======================================");
            Console.WriteLine("A) Új Játék\nB) Menü");
            Console.WriteLine("======================================");

            char vegeValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (vegeValasztas)
            {
                case 'A':
                    Console.ForegroundColor = ConsoleColor.White;
                    lejatszottJatekok += 1;
                    fut = true;
                    Jatek();
                    break;

                case 'B':
                    Console.ForegroundColor = ConsoleColor.White;
                    Menu();
                    break;

                default:
                    ValasztasHiba();
                    JatekVege();
                    break;
            }  
        }

        static void Statisztika()
        {
            Console.Clear();

            Console.WriteLine("=============Statisztikák=============");

            Console.Write("Játékok Indítva: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(lejatszottJatekok);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Összes Játékidő: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(osszIdo.ToString(@"hh\:mm\:ss"));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Saját Pontszám Rekord: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(personalBest);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Összes Játékidő Rekord: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(legjobbIdo.ToString(@"hh\:mm\:ss"));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Összes Pontszám Megszerezve: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(osszPont);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Összes Ellenséges Hajó Megsemmisítve: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(megsemmisitettHajok);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.Write("Összes Lövedék Kilőve: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(kilottLovedekek);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.WriteLine("======================================");

            Console.WriteLine("A menübe való visszalépéshez nyomj meg egy gombot!");
            Console.ReadKey(true);
            Menu();
        }

        static void BeallitasokMenu()
        {
            Console.Clear();

            Console.WriteLine("=============Beállítások==============");
            Console.WriteLine("A) Pálya Beállítások\nB) Nehézség\nC) Vissza A Menübe");
            Console.WriteLine("======================================");
            Console.WriteLine("Kérlek írd be az álltalad kiválasztott opció betűjelét:");

            char beallitasValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (beallitasValasztas)
            {
                case 'A': 
                    BeallitasokPalya();
                    break;

                case 'B':
                    BeallitasokNehezseg();
                    break;

                case 'C':
                    Menu();
                    break;

                default:
                    ValasztasHiba();
                    BeallitasokMenu();
                    break;
            }
        }

        static void BeallitasokPalya()
        {
            Console.Clear();

            Console.WriteLine("===========Pálya Beállítások==========");
            Console.WriteLine("A) Kicsi(10x23)\nB) Normál(20x43)\nC) Nagy(25x63)\nD) Saját");
            Console.WriteLine("======================================");
            Console.WriteLine("Kérlek írd be az álltalad kiválasztott opció betűjelét:");

            char beallitasPalyaValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (beallitasPalyaValasztas)
            {
                case 'A':
                    Console.Clear();
                    palyaSorok = 10;
                    palyaOszlopok = 23;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'B':
                    Console.Clear();
                    palyaSorok = 20;
                    palyaOszlopok = 43;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'C':
                    Console.Clear();
                    palyaSorok = 25;
                    palyaOszlopok = 63;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'D':
                    Console.Clear();
                    Console.WriteLine("Hány soros legyen a pályád (minimum 5, maximum 25): ");
                    palyaSorok = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Hány oszlopos legyen a pályád (minimum 5, maximum 83): ");
                    palyaOszlopok = Convert.ToInt32(Console.ReadLine());
                    if (palyaSorok < 5 || palyaOszlopok < 5 || palyaSorok > 25 || palyaOszlopok > 83 )
                    {
                        ErtekMegadasHiba();
                        BeallitasokPalya();
                    }
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                default:
                    ValasztasHiba();
                    BeallitasokPalya();
                    break;

            }
        }

        static void BeallitasokNehezseg()
        {
            Console.Clear();

            Console.WriteLine("=========Nehézség Beállítások==========");
            Console.WriteLine("A) Könnyű\nB) Normál\nC) Nehéz\nD) Saját");
            Console.WriteLine("======================================");
            Console.WriteLine("Kérlek írd be az álltalad kiválasztott opció betűjelét:");

            char beallitasNehezsegValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (beallitasNehezsegValasztas)
            {
                case 'A':
                    Console.Clear();
                    ujHajoKozMs = 1500;
                    HajoKozMs = 750;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'B':
                    Console.Clear();
                    ujHajoKozMs = 1000;
                    HajoKozMs = 500;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'C':
                    Console.Clear();
                    ujHajoKozMs = 500;
                    HajoKozMs = 250;
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                case 'D':
                    Console.Clear();
                    Console.WriteLine("Milyen gyorsan jöjjenek új ellengséges hajók a játékban(Ms-ben): ");
                    ujHajoKozMs = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Milyen gyorsanak legyenek az ellenséges hajók a játékban(Ms-ben): ");
                    HajoKozMs = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Milyen gyorsak legyenek a lövedékek(Ms-ben): ");
                    lovesKozMs = Convert.ToInt32(Console.ReadLine());
                    if (ujHajoKozMs <= 0 || lovesKozMs <= 0 || HajoKozMs <= 0)
                    {
                        ErtekMegadasHiba();
                        BeallitasokNehezseg();
                    }
                    Console.WriteLine("Beállítások sikeresen elmentve!");
                    Console.WriteLine("A beállításokba való visszalépéshez nyomj meg egy gombot!");
                    Console.ReadKey(true);
                    BeallitasokMenu();
                    break;

                default:
                    ValasztasHiba();
                    BeallitasokNehezseg();
                    break;
            }

        }
        static void Utmutato()
        {
            Console.Clear();

            Console.WriteLine("===============Útmutató===============");
            Console.WriteLine("A játék célja:");
            Console.WriteLine("- A játékos egy űrhajót irányít, amelynek feladata az ellenséges hajók megsemmisítése. A cél minél több pont megszerzése és a saját rekord megdöntése.");
            Console.WriteLine("");
            Console.WriteLine("Pontozás:");
            Console.WriteLine("- Ellenséges hajó megsemmisítése: +1 pont\n- Ellenséges hajó eléri a pálya alját: -1 pont\n- Ellenséges hajó eléri a játékos űrhajóját: Játék vége");

            Console.WriteLine();

            Console.WriteLine("===============Irányítás==============");
            Console.WriteLine("- A | Bal Nyíl - Saját űrhajó balra mozgatása\n- D | Jobb Nyíl - Saját űrhajó jobbra mozgatás\n- Space | Felfele Nyíl - Lövedék kilövése\n- ESC - Játék leállítása");
            Console.WriteLine("======================================");

            Console.WriteLine("A menübe való visszalépéshez nyomj meg egy gombot!");
            Console.ReadKey(true);
            Menu();
        }
        static void Menu()
        {
            Console.Clear();

            Console.WriteLine("=================Menü=================");
            Console.WriteLine("A) Játék Indtása\nB) Statisztikák\nC) Játék Útmutatója\nD) Beállítások\nE) Kilépés");
            Console.WriteLine("======================================");
            Console.WriteLine("Kérlek írd be az álltalad kiválasztott opció betűjelét:");

            char menuValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (menuValasztas)
            {
                case 'A':
                    lejatszottJatekok += 1;
                    fut = true;
                    Jatek();
                    break;

                case 'B':
                    Statisztika();
                    break;

                case 'C':
                    Utmutato();
                    break;

                case 'D':
                    BeallitasokMenu();
                    break;

                case 'E':
                    ProgramLeallitas();
                    break;

                default:
                    ValasztasHiba();
                    Menu();
                    break;
            }

        }

        static void ValasztasHiba()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("=================Hiba=================");
            Console.WriteLine("A beírt választásod nem szerepel a listában!");
            Console.WriteLine("A visszalépéshez kérelek nyomj meg egy gombot!");
            Console.WriteLine("======================================");

            Console.ReadKey(true);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void ErtekMegadasHiba()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("=================Hiba=================");
            Console.WriteLine("A beállításaid nem lettek elmentve!");
            Console.WriteLine("A beírt érték(ek) nem megfelelőek!");
            Console.WriteLine("A visszalépéshez kérelek nyomj meg egy gombot!");
            Console.WriteLine("======================================");

            Console.ReadKey(true);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void ProgramLeallitas()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("Köszönöm, hogy játszottál!");
            Console.WriteLine("======================================");

            Console.WriteLine("A program bezárásához nyomj meg egy gombot!");
            Console.ReadKey(true);
        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}
