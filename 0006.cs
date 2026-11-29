namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Const means the value cannot be changed after it is assigned
            const int minValue = 0;
            const int maxValue = 100;

            int[] x = new int[10];

            // Fill the array with random numbers.
            // Modify this code to fill the array only with odd numbers.
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = Random.Shared.Next(minValue, maxValue);
                if (x[i] % 2 == 0)
                {
                    x[i]++;
                }
            }

            // Display the contents of the array
            for (int i = 0; i < x.Length; i++)
            {
                Console.WriteLine($"x[{i}] = {x[i]}");
            }
        }
    }
}
