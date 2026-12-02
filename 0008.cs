namespace ConsoleApp1
{
    internal class Program
    {
        static void Main()
        {
            int[] x = new int[Random.Shared.Next(5, 10)];

            // Fill the array with random numbers and print them
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = Random.Shared.Next(100);
                Console.Write($"{x[i]} ");
            }

            Console.WriteLine();


            int[] y = new int[x.Length];

            for (int i = 0; i < x.Length; i++)
            {
                y[i] = x[x.Length - 1 - i];
            }


            // Print the reversed array
            for (int i = 0; i < y.Length; i++)
            {
                Console.Write($"{y[i]} ");
            }
        }
    }
}
