using System;

class Viga
{
    static void Main()
    {
        bool continueQuery = true;

        while (continueQuery)
        {
            string structure;
            int baseResistance = 0;
            int totalWeight = 0;

            
            Console.WriteLine("Ingrese la viga:");
            structure = Console.ReadLine();

           
            if (structure.StartsWith("%"))
            {
                baseResistance = 10;
            }
            else if (structure.StartsWith("&"))
            {
                baseResistance = 30;
            }
            else if (structure.StartsWith("#"))
            {
                baseResistance = 90;
            }
            else
            {
                Console.WriteLine("La viga está mal construida!");
                continueQuery = AskToContinue();
                continue;
            }

          
            int beamCount = 0;
            int lastBeamWeight = 0;
            bool poorlyConstructed = false;

            for (int i = 1; i < structure.Length; i++)
            {
                char c = structure[i];

                switch (c)
                {
                    case '=':
                        beamCount++;
                        totalWeight += beamCount;
                        break;
                    case '*':
                        if (beamCount > 0)
                        {
                            totalWeight += lastBeamWeight * 2;
                        }
                        else
                        {
                            poorlyConstructed = true;
                        }
                        break;
                    default:
                        poorlyConstructed = true;
                        break;
                }

                
                if (c == '=')
                {
                    lastBeamWeight = beamCount;
                }
            }

           
            if (poorlyConstructed)
            {
                Console.WriteLine("La viga está mal construida!");
            }
            else
            {
                
                if (totalWeight <= baseResistance)
                {
                    Console.WriteLine("La viga soporta el peso!");
                }
                else
                {
                    Console.WriteLine("La viga NO soporta el peso!");
                }
            }

            
            continueQuery = AskToContinue();
        }
    }

    static bool AskToContinue()
    {
        Console.WriteLine("¿Desea hacer otra consulta? (s/n):");
        char response = Console.ReadKey().KeyChar;
        Console.WriteLine(); 
        return response == 's' || response == 'S';
    }
}