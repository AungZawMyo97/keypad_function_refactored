using KeyPadConsole_CodeTest;
using NUnitLite;

public class Program
{
	public static int Main(string[] args)
	{
        KeypadConverter convertKeys = new KeypadConverter();

		Console.WriteLine("Please enter your input (end with '#'):");
		string input = Console.ReadLine();

		string output = convertKeys.ConvertKeyPresses(input);

		Console.WriteLine($"Converted Output: {output}");

		return new AutoRun().Execute(args);
	}

}
