using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace urhajoprojekt
{
    internal class Program
    {

        static Random random = new Random();


        const int palyaSorok = 20;
        const int palyaOszlopok = 43;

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



        static void Jatek()
        {
            pontszam = 0;
            jatekosPozicio = palyaOszlopok / 2;

            Console.CursorVisible = false;

            PalyaFeltoltes();

            Stopwatch ora = Stopwatch.StartNew();

            long utolsoLoves = 0;
            long ujHajo = 0;
            long utolsoHajoMozgas = 0;

            const int lovesKozMs = 75;
            const int ujHajoKozMs = 1000;
            const int HajoKozMs = 500;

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
            Console.SetCursorPosition(0, palyaSorok + 4);
            Console.WriteLine("Játék Vége!");
            if (pontszam > personalBest)
            {
                Console.WriteLine("Elért pontszámod: " + pontszam + "(saját rekord)");
                personalBest = pontszam;
            }
            else
            {
                Console.WriteLine("Elért pontszámod: " + pontszam);
            }
            
            Console.CursorVisible = true;
            MenuVissza();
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
            Console.WriteLine("Pontszámod:" + pontszam);
            //Console.SetCursorPosition(0, 0);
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

        static void MenuVissza()
        {
            char visszaValasztas = ' ';
            Console.WriteLine("Vissza szeretnél menni a menübe?(Y/N)");
            char menuValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (menuValasztas)
            {
                case 'Y':
                    Console.Clear();
                    Menu();
                    break;
                case 'N':
                    Console.Clear();
                    break;
                default:
                    MenuVissza();
                    Console.WriteLine("Nincs ilyen parancs!");
                    break;
            }
        }

        static void Statisztika()
        {
            Console.WriteLine("=============Statisztikák=============");
            Console.WriteLine("Játékok Indítva: " + lejatszottJatekok);
            Console.WriteLine("Saját Pontszám Rekordod: " + personalBest);
            Console.WriteLine("Összes Pontszám Megszerezve: " + osszPont);
            Console.WriteLine("Összes Ellenséges Hajó Megsemmisítve: " + megsemmisitettHajok);
            Console.WriteLine("Összes Lövedék Kilőve: "+ kilottLovedekek);
            Console.WriteLine("======================================");
            MenuVissza();
        }
        static void Utmutato()
        {
            Console.WriteLine("===============Útmutató===============");
            Console.WriteLine("======================================");
            MenuVissza();
        }
        static void Menu()
        {
            Console.WriteLine("=================Menü=================");
            Console.WriteLine("A) Játék Indtása\nB) Statisztikák\nC) Játék Útmutatója\nD) Beállítások\nE) Kilépés");
            Console.WriteLine("======================================");
            Console.WriteLine("Kérlek írd be az álltalad kiválasztott opció betűjelét:");
            char menuValasztas = Convert.ToChar(Console.ReadLine().ToUpper());
            switch (menuValasztas)
            {
                case 'A':
                    Console.Clear();
                    lejatszottJatekok += 1;
                    fut = true;
                    Jatek();
                    break;
                case 'B':
                    Console.Clear();
                    Statisztika();
                    break;
                case 'C':
                    Console.Clear();
                    Utmutato();
                    break;
                case 'D':
                    Console.Clear();
                    Jatek();
                    break;
                case 'E':
                    Console.Clear();
                    break;
                default:
                    Console.Clear();
                    Menu();
                    break;
            }

        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}
