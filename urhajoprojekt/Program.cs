using System.Diagnostics;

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
        static bool fut = true;

        static void Jatek()
        {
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
            Console.SetCursorPosition(0, palyaSorok + 6);
            Console.WriteLine("Játék Vége!");
            Console.WriteLine("Elért pontszámod: "+pontszam);
            Console.CursorVisible = true;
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
            Console.WriteLine("Irányítás");
            Console.WriteLine("Balra = A/Bal nyíl | Jobbra = D/Jobb nyíl | Lövés = Space | Játék Vége = ESC ");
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

        static void Main(string[] args)
        {
            Jatek();
        }
    }
}
