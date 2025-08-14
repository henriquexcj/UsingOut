class Program
{
    public static void Main (string[] args)
    {
        Console.Write("Enter a number: ");
        if(int.TryParse(Console.ReadLine(), out var i))
        {
            var output1 = ReturnThreeValues(i, out double output2, out int output3);
            Console.WriteLine($"Outputs: plus one = {output1}, half = {output2}, twice = {output3}");
        }
    }

    public static int ReturnThreeValues(int value, out double half, out int twice)
    {
        half = value / 2f;
        twice = value * 2;
        return value + 1;
    }
}
