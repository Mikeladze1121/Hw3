public class Program
{
    public static void Main()
    {
        //1
        Console.Write("sheiyvanet ricxvi: ");
        int n = int.Parse(Console.ReadLine());

        if (n == 0)
        {
            Console.WriteLine("sheiyvanet 0-sgan gansxvavebuli ricxvi.");
        }
        else
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{n} * {i} = {n * i}");
            }
        }

        //2
        Console.WriteLine("sheiyvane simaghe: ");

        int n2 = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n2; i++)
        {
            for (int k = 1; k <= i; k++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        //3
        Console.Write("sheiyvanet ricxvi: ");
        int n3 = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i = 0; i < n3; i += 2)
        {
            sum += i;
        }

        Console.WriteLine($"jami: {sum}");
        
        //4
        Random random = new Random();
        
        int num4 = random.Next(0,100);

        Console.Write("sheiyvanet ricxvi:");
        int input = int.Parse(Console.ReadLine());

        while (input != num4)
        {
            if (input > num4)
            {
                Console.WriteLine("scade ufro dabali ricxvi");
            }
            else if (input < num4)
            {
                Console.WriteLine("scade ufro maghali ricxvi");
            }

            Console.WriteLine("sheiyvanet axali ricxvi: ");
            input = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("shen gamoicani!");
            
        
    }
}