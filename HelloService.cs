namespace NetConsole;

public class HelloService
{
    private int _count = 0;

    public void SayHello()
    {
        Console.WriteLine($"I said hello {_count++} times");
    }
}