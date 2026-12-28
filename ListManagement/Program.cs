namespace ListManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            string Choice;
            do
            {
                Console.WriteLine();
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Search for a number");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice: ");

                Choice = (Console.ReadLine() ?? "Q").Trim().ToUpper();

                switch (Choice)
                {
                    case "P":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.WriteLine("[ " + string.Join(" ", numbers) + " ]");
                        }
                        break;

                    case "A":
                        Console.Write("Enter an integer to add: ");
                        if (!int.TryParse(Console.ReadLine(), out int newNumber))
                        {
                            Console.WriteLine("Invalid number");
                        }
                        else if (numbers.Contains(newNumber))
                        {
                            Console.WriteLine($"{newNumber} already exists");
                        }
                        else
                        {
                            numbers.Add(newNumber);
                            Console.WriteLine($"{newNumber} added");
                        }
                        break;

                    case "M":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            double sum = 0;
                            foreach (int number in numbers)
                            {
                                sum += number;
                            }
                            Console.WriteLine($"The mean is {sum / numbers.Count}");
                        }
                        break;

                    case "S":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];
                            foreach (int number in numbers)
                            {
                                if (number < smallest)
                                {
                                    smallest = number;
                                }
                            }
                            Console.WriteLine($"The smallest number is {smallest}");
                        }
                        break;

                    case "L":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];
                            foreach (int number in numbers)
                            {
                                if (number > largest)
                                {
                                    largest = number;
                                }
                            }
                            Console.WriteLine($"The largest number is {largest}");
                        }
                        break;

                    case "F":
                        Console.Write("Enter a number to search for: ");
                        if (!int.TryParse(Console.ReadLine(), out int target))
                        {
                            Console.WriteLine("Invalid number");
                        }
                        else
                        {
                            int index = numbers.IndexOf(target);
                            if (index == -1)
                            {
                                Console.WriteLine($"{target} was not found");
                            }
                            else
                            {
                                Console.WriteLine($"{target} found at index {index}");
                            }
                        }
                        break;

                    case "C":
                        numbers.Clear();
                        Console.WriteLine("The list has been cleared");
                        break;
                }
            } while (Choice != "Q");
        }
    }
}
