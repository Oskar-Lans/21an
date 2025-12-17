using System;

namespace BlackJack
{
    class Program
    {
        static void Main(string[] args)
        {
            bool menu = true;
            bool game = false;

            int minKort = 1;
            int maxKort = 11;

            int[] spelarkort = new int[11];
            int spelarSum = 0;
            int förraspelarSum = 0;
        
            int[] datorKort = new int[11];
            int datorKortSum = 0;
            int förraDatorKortSum = 0;

            int draggningar = 0;
            int datorDraggningar = 0;

            int spelarvinster = 0;
            int datorvinster = 0;

            string input = " ";

            string spelarnamn = " ";
            string datorNamn = "Oskar Lans den tredje(inte robot)";
            string senastVinnare = " ";
            string inmat = " ";

            int ess = 0;

            bool datorDrog = false;
            bool spelarDrog = false;

            Random random = new Random();
            while (true)
            {
                do
                {
                    Console.CursorVisible = false;
                    spelarDrog = false;
                    datorDrog = false;

                    ess = 0;
                    for(int i = 0; i < spelarkort.GetLength(0); i++)
                    {
                        spelarkort[i] = 0;
                        datorKort[i] = 0;
                    }
                    förraspelarSum = 0;
                    spelarSum = 0;

                    förraDatorKortSum = 0;
                    datorKortSum = 0;
                    input = " ";
                    

                    draggningar = 0;
                    datorDraggningar = 0;
                    Console.WriteLine("++======Black Jack=====++");
                    Console.WriteLine("||     (Q) Spela       ||");
                    Console.WriteLine("||     (W) Regler      ||");
                    Console.WriteLine("|| (E) Senaste Vinnare ||");
                    Console.WriteLine("||     (R) Avsluta     ||");
                    Console.WriteLine("++=====================++");
                    Console.ForegroundColor = ConsoleColor.Black;
                    ConsoleKeyInfo key = Console.ReadKey();
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Clear();
                    switch (key.Key)
                    {
                        case ConsoleKey.Q:
                            Console.CursorVisible = true;
                            if(spelarnamn != " ")
                            {
                                Console.WriteLine("++=================================================Black  Jack===================================================++");
                                Console.WriteLine("||                                             Är du en ny spelare?                                              ||");
                                Console.WriteLine("||                                                     y/n                                                       ||");
                                Console.WriteLine("++===============================================================================================================++");
                                inmat = Console.ReadLine();
                                Console.Clear();
                            }

                            if (inmat == "y" || inmat == "j" || spelarnamn == " ")
                            {
                                spelarvinster = 0;
                                Console.WriteLine("++=================================================Black  Jack===================================================++");
                                Console.WriteLine("||Vad ska ditt nya namn vara?                                                                                    ||");
                                Console.WriteLine("||Ditt namn:                                                                                                     ||");
                                Console.WriteLine("++===============================================================================================================++");
                                Console.WriteLine();
                                Console.WriteLine("                                    Tryck på [enter] för att bekräfta namnet");
                                Console.SetCursorPosition(13, 2);
                                spelarnamn = Console.ReadLine();
                            }

                            menu = false;
                            game = true;
                            break;
                        case ConsoleKey.W:
                            Console.Clear();
                            Console.WriteLine("++=================================================Black  Jack===================================================++");
                            Console.WriteLine("||1. Du kommer att får välja att antingen dra ett nytt kort eller inte. (korten har ett värde mellan 1-10)       ||");
                            Console.WriteLine("||2. Datorn gör också samma val, om ingen av er drar så vinner den med högst summa kort (under eller lika med 21)||");
                            Console.WriteLine("||3. Om någong får över 21 så fölorar hen.                                                                       ||");
                            Console.WriteLine("||4. Om ni båda får 21 så vinner datorn.                                                                         ||");
                            Console.WriteLine("||5. Om ni båda får samma tal så vinner datorn.                                                                  ||");
                            Console.WriteLine("||6. A (ess) är ett felxibelt kort som kan ha antingen värdet 1 eller 11 beroende på vad som gynnar dig          ||");
                            Console.WriteLine("++===============================================================================================================++");
                            Console.WriteLine();
                            Console.WriteLine("                                    Tryck på [Enter] för att komma tillbaka");
                            Console.ReadLine();
                            Console.Clear();

                            break;
                        case ConsoleKey.E:
                            Console.Clear();
                            if (senastVinnare != " ")
                            {
                                Console.Clear();
                                Console.CursorVisible = false;
                                Console.WriteLine("++=================================================Black  Jack===================================================++");
                                Console.WriteLine("||                                              Sennaste vinnaren                                                ||");
                                Console.WriteLine("||                                                                                                               ||");
                                Console.WriteLine("||                                                                                                               ||");
                                Console.WriteLine("++===============================================================================================================++");
                                Console.WriteLine();
                                Console.WriteLine("                                    Tryck på [Enter] för att komma tillbaka");
                                Char[] vinnarNamn = senastVinnare.ToCharArray();
                           
                                if (senastVinnare == spelarnamn)
                                {
                                    Console.SetCursorPosition(45, 3);
                                    
                                    Console.Write("Du har vunnit " + spelarvinster + " gång(er)");
                                }
                                    
                                else
                                {
                                    Console.SetCursorPosition(44, 3);
                                    Console.Write("Datorn har vunnit " + datorvinster + " gånger");
                                }
                                    //För att vinnarens nanm ska vara centrerat.
                                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                                for(int i = 0; i < vinnarNamn.GetLength(0)/2; i++)
                                {
                                    Console.SetCursorPosition(56+i, 2);
                                    Console.Write(vinnarNamn[(vinnarNamn.GetLength(0) / 2)+i]);
                                    Console.SetCursorPosition(56 - i, 2);
                                    Console.Write(vinnarNamn[(vinnarNamn.GetLength(0) / 2) - i]);
                                    
                                        Console.SetCursorPosition(56-vinnarNamn.GetLength(0) /2,2);
                                        Console.Write(vinnarNamn[0]);
                                        Console.SetCursorPosition(56 + vinnarNamn.GetLength(0) / 2, 2);
                                        if (vinnarNamn.GetLength(0) % 2 != 0)
                                            Console.Write(vinnarNamn[i * 2 + 2]);

                                }
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ReadLine();
                                Console.Clear();
                            }
                            else
                            {
                                Console.CursorVisible = false;
                                Console.Clear();
                                Console.WriteLine("++=================================================Black  Jack===================================================++");
                                Console.WriteLine("||                                              Sennaste vinnaren                                                ||");
                                Console.WriteLine("||                                            Ingen har vunnit ännu                                              ||");
                                Console.WriteLine("++===============================================================================================================++");
                                Console.WriteLine();
                                Console.WriteLine("                                    Tryck på [Enter] för att komma tillbaka");
                                Console.ReadLine();
                                Console.Clear();

                            }
                               

                            break;
                        case ConsoleKey.R:
                            Console.Clear();
                            Console.WriteLine("++=============================Black  Jack===============================++");
                            Console.WriteLine("||                        Stänger ner spelet nu                          ||");
                            Console.WriteLine("||                        Hoppas du spelar igen                          ||");
                            Console.WriteLine("++=======================================================================++");
                            Environment.Exit(0);
                            break;
                    }

                } while (menu);
                while (game)
                {
                    
                    Console.Clear();
                    Console.WriteLine("++==========================Black Jack===============================++");
                    spelarDrog = false;
                    datorDrog = false;
                    if (draggningar == 0)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            spelarkort[i] = random.Next(minKort, maxKort);
                            datorKort[i] = random.Next(minKort, maxKort);
                            draggningar++;
                            datorDraggningar++;
                            datorDrog = true;
                            spelarDrog = true;
                        }
                    }
                    else if (datorKortSum+maxKort <= 21)
                    {
                        datorKort[datorDraggningar] = random.Next(minKort, maxKort);
                        datorDraggningar++;
                        datorDrog = true;
                    }
                    else if ((datorKortSum + maxKort) > 21)
                    {
                        if ((21 - datorKortSum) >= random.Next(1, 10))
                        {
                            datorKort[datorDraggningar] = random.Next(minKort, maxKort);
                            datorDraggningar++;
                            datorDrog = true;
                        }
                        else
                        {
                            datorDrog = false;
                        } 
                            
                    }
                    if (datorDrog)
                    {
                        Console.WriteLine("||Datorn Drog ett nytt kort!                                         ||");
                        Console.WriteLine("++===================================================================++");
                    }
                       
                    else
                    {
                        Console.WriteLine("||Datorn drog inte ett nytt kort                                     ||");
                        Console.WriteLine("++===================================================================++");
                    }
                        
                        
                    //Om inte y dra inte. Kan vara miss inpuyt med j så utifall
                    if (input == "y" || input == "j")
                    {
                        bool drar = true;
                        //Så att man inte kan få mer en 4 kort som är likadana.
                        do
                        {
                            int nyttKort = random.Next(minKort, maxKort);
                            int gångertestade = 0;
                            for (int i = 0; i < draggningar; i++)
                            {
                                if (datorKort[i] == nyttKort)
                                    gångertestade++;
                                if (spelarkort[i] == nyttKort)
                                    gångertestade++;
                            }
                            if (gångertestade < 4)
                            {
                                spelarkort[draggningar] = nyttKort;
                                drar = false;
                            }
                                
                            else
                                drar = true;

                        } while (drar);


                            Console.WriteLine("||                                                                   ||");
                        
                        Console.SetCursorPosition(2, 3);
                        Console.Write($"Ditt nya kort är: {spelarkort[draggningar]}");

                        Console.SetCursorPosition(0, 4);
                        Console.WriteLine("++===================================================================++");
                        draggningar++;
                        spelarDrog = true;
                    }
                    else
                    {
                        spelarDrog = false;
                    }

                        förraspelarSum = spelarSum;
                    spelarSum = 0;
                    ess = 0;

                    förraDatorKortSum = datorKortSum;
                    datorKortSum = 0;

                    Console.WriteLine("||Dina kort är:                                                      ||");
                    for (int i = 0; i < draggningar; i++)
                    {
                        try
                        {
                            if (spelarkort[i] == 1)
                            {
                                ess++;
                            }
                            else
                            {
                                spelarSum += spelarkort[i];

                            }

                            if (spelarkort[i] != 1)
                            {
                                if (spelarkort[i] >= 10)
                                    Console.WriteLine($"||{spelarkort[i]}                                                                 ||");
                                else
                                {
                                    Console.WriteLine($"||{spelarkort[i]}                                                                  ||");
                                }
                            }
                            else
                            {
                                Console.WriteLine("||A                                                                  ||");
                            }
                        }
                        catch
                        {

                        }
                    }
                    Console.WriteLine("++===================================================================++");
                    for (int i = 0; i < ess ; i++)
                    {
                        if((spelarSum+11*ess) < 21)
                        {
                            spelarSum += 11;
                        }
                        else if((spelarSum + 11 + (ess-1)) <= 21)
                        {
                            spelarSum += 11;
                        }
                        else
                        {
                            spelarSum += 1;
                        }
                    }
                    ess = 0;
                    for (int i = 0; i < datorDraggningar; i++)
                    {
                        try
                        {
                            if (datorKort[i] == 1 && (förraDatorKortSum + 11 < 21))
                            {
                                if (i == datorDraggningar && förraDatorKortSum + 11 < 21)
                                {
                                    datorKortSum += 11;
                                }
                            }
                            else
                            {
                                datorKortSum += datorKort[i];
                            }
                        }
                        catch
                        {

                        }
                    }
                    for (int i = 0; i < ess; i++)
                    {
                        if ((datorKortSum + 11 * ess) < 21)
                        {
                            datorKortSum += 11;
                        }
                        else if ((datorKortSum + 11 + (ess - 1)) <= 21)
                        {
                            datorKortSum += 11;
                        }
                        else
                        {
                            datorKortSum += 1;
                        }
                    }
                    if(datorKortSum < 10 && spelarSum < 10)
                        Console.WriteLine($"||Datorns kort värde {datorKortSum} ditt kort värde: {spelarSum}                            ||");
                    else if(datorKortSum < 10 && spelarSum >= 10)
                        Console.WriteLine($"||Datorns kort värde {datorKortSum} ditt kort värde: {spelarSum}                           ||");
                    else if (datorKortSum >= 10 && spelarSum < 10)
                        Console.WriteLine($"||Datorns kort värde {datorKortSum} ditt kort värde: {spelarSum}                           ||");
                    else
                        Console.WriteLine($"||Datorns kort värde {datorKortSum} ditt kort värde: {spelarSum}                          ||");

                    Console.WriteLine("++===================================================================++");

                    if (spelarDrog == false && datorDrog == false)
                    {
                        if (22 > spelarSum && spelarSum > datorKortSum)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("                            Du vann!");
                            Console.ForegroundColor = ConsoleColor.White;
                            senastVinnare = spelarnamn;
                            game = false;
                        }
                        else if (22 > datorKortSum && datorKortSum > spelarSum)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("                          Du förlorade!");
                            Console.ForegroundColor = ConsoleColor.White;
                            senastVinnare = datorNamn;
                            game = false;
                        }
                        else if (datorKortSum == spelarSum)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("                          Du förlorade!");
                            Console.ForegroundColor = ConsoleColor.White;
                            senastVinnare = datorNamn;
                            game = false;
                        }
                        else if(datorKortSum > 22 && datorKortSum < spelarSum)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("                          Du förlorade!");
                            Console.ForegroundColor = ConsoleColor.White;
                            senastVinnare = datorNamn;
                            game = false;
                        }
                        else if(datorKortSum > 22  && spelarSum < datorKortSum)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("                            Du vann!");
                            Console.ForegroundColor = ConsoleColor.White;
                            senastVinnare = spelarnamn;
                            game = false;
                        }
                    }
                    else if (spelarSum > 21)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("                          Du förlorade!");
                        Console.ForegroundColor = ConsoleColor.White;
                        senastVinnare = datorNamn;
                        game = false;
                    }
                    else if (spelarSum == 21 && datorKortSum != 21)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("                            Du vann!");
                        Console.ForegroundColor = ConsoleColor.White;
                        senastVinnare = spelarnamn;
                        game = false;
                    }
                    else if (datorKortSum == 21 & spelarSum != 21)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("                          Du förlorade!");
                        Console.ForegroundColor = ConsoleColor.White;
                        senastVinnare = datorNamn;
                        game = false;
                    }
                    else if (datorKortSum > 21)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("                            Du vann!");
                        Console.ForegroundColor = ConsoleColor.White;
                        senastVinnare = spelarnamn;
                        game = false;
                    }
                    else
                    {
                        Console.SetCursorPosition(80, 0);
                        Console.Write("++===============================++");
                        Console.SetCursorPosition(80, 1);
                        Console.Write("||Vill du dra ett nytt kort? y/n ||");
                        Console.SetCursorPosition(80, 2);
                        Console.Write("++===============================++");
                    }


                    if (game == false)
                    {
                        menu = true;
                        Console.WriteLine();
                        Console.WriteLine("            Tryck på [enter] för att komma tillbaka");
                        Console.ReadLine();
                        Console.Clear();
                        if (senastVinnare == spelarnamn)
                            spelarvinster++;
                        else
                            datorvinster++;

                    }
                    else if (game != false)
                    {
                        Console.SetCursorPosition(80, 4);
                        Console.Write("++=====++");
                        Console.SetCursorPosition(80, 5);
                        Console.Write("||     ||");
                        Console.SetCursorPosition(80, 6);
                        Console.Write("++=====++");
                        Console.SetCursorPosition(84, 5);
                        input = Console.ReadLine();
                        
                    }
                    datorDrog = false;
                    spelarDrog = false;
                }
            }
        }
    }
}