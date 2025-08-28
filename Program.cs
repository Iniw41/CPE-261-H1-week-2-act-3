internal class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("How many numbers would you like to do in the summation expression? \n Enter:");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                int[] arr = new int[n];
                while (true)
                {
                    for (int i = 0; i < n; i++)
                    {
                        Console.Write($"Num {i + 1}: ");
                        if (!int.TryParse(Console.ReadLine(), out arr[i]))
                        {
                            Console.WriteLine("Invalid input. Please enter an integer.");
                            i--; // Decrement i to repeat this iteration
                            continue;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    int sum = 0;
                    int sum_of_square = 0;
                    int num = 0;
                    Console.WriteLine("\nCalculating...\n");
                    Console.WriteLine("\nSum of the first n natural numbers");
                    for (int i=1; i<=arr.Length; i++)
                    {
                        sum += i;
                        Console.Write($"{sum} + {i} = ");
                    }
                    Console.Write("sum");
                    Console.WriteLine($"\nsum = {sum}");

                    Console.WriteLine("The number being used in the sum of natural numbers is the size of the array");

                    Console.WriteLine("\n\nSum of squares of the first n natural numbers");
                    foreach (int number in arr)
                    {
                        sum_of_square = (number * (number + 1) * (2 * number + 1)) / 6;
                        Console.WriteLine($"Sum of squares {num + 1} = {sum_of_square}");
                    }
                    break;
                }
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }
    }
}