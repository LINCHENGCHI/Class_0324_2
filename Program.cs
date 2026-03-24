namespace Class_0324_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager check = new Manager();
            Console.WriteLine(check.GetStartup());

            //check.Startup = DateTime.UtcNow;
            Console.WriteLine(check.GetStartup());
        }
    }
}
