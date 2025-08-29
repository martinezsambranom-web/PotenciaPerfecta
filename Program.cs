using System;


public class Program
{
    public static bool IfPerfectPower(int numero)
    {
        if(numero<2)
            return false;

        for(int ininumber=2; ininumber*ininumber<=numero; ininumber++)
        {
            int potencia = ininumber * ininumber;

            while(potencia<=numero)
            {
                if (potencia == numero)
                    return true;
            }
        }
        return false;

    }
     public static void Main()
     {
        Console.WriteLine(IfPerfectPower(3));
        //Console.WriteLine(4);
        Console.WriteLine(IfPerfectPower(4));
     }
}