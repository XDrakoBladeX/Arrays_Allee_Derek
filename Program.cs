namespace Arrays_Allee_Derek
{
        internal class Program
        {
            static void Main(string[] args)
            {
                // Ask the user how many elements the array will contain
                Console.Write("Enter the number of elements in the array: ");
                int size = Convert.ToInt32(Console.ReadLine());

                // Create an integer array with the size entered by the user
                int[] numbers = new int[size];

                // Loop through the array and collect each number
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.Write($"Enter element {i + 1}: ");
                    numbers[i] = Convert.ToInt32(Console.ReadLine());
                }

                // Create a variable to store the sum of the array elements
                int sum = 0;

                // Loop through the array and add each number to the sum
                for (int i = 0; i < numbers.Length; i++)
                {
                    sum += numbers[i];
                }

                // Display the sum of all array elements
                Console.WriteLine();
                Console.WriteLine($"The sum of the array elements is: {sum}");

                // Sort the array in ascending order using a bubble sort
                // The outer loop controls how many sorting passes occur
                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    // The inner loop compares neighboring elements
                    for (int j = 0; j < numbers.Length - i - 1; j++)
                    {
                        // Check whether the current number is greater
                        // than the next number
                        if (numbers[j] > numbers[j + 1])
                        {
                            // Temporarily store the current number
                            int temp = numbers[j];

                            // Swap the two numbers
                            numbers[j] = numbers[j + 1];
                            numbers[j + 1] = temp;
                        }
                    }
                }

                // Display the sorted array
                Console.WriteLine();
                Console.WriteLine("Sorted array in ascending order:");

                // Loop through the array and print each sorted number
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.Write(numbers[i] + " ");
                }

                // Move to a new line after displaying the numbers
                Console.WriteLine();
            }
        }
    }
