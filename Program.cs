public class Program
{
	static void Main()
	{
		Console.WriteLine("Please enter a number.");
		int number = int.Parse(Console.ReadLine());
		Console.WriteLine(FactorialSum(number));
		int FactorialSum(int x)
		{
			if (x == 1)
			{
				Console.Write("1 = ");
				return 1;
			}
			else
			{
				Console.Write($"{x} + ");
				return x + FactorialSum(x - 1);
			}
		}
	}
}