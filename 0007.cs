namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] x = new int[10];

            // Fill the array with random numbers.
            // Modify this code to fill the array only with unique numbers.
            // Don't change range of random numbers or size of the array.
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = Random.Shared.Next(15);
                for (int j = 0; j < i; j++)
                {
                    if (x[i] == x[j])
                    {
                        i--; 
                        break;
                    }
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
