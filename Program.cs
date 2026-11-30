namespace Methods_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Multiplier() inputs
            Console.WriteLine("Enter a number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter another number: ");
            int b = Convert.ToInt32(Console.ReadLine());
            //Calling Multiplier()
            Console.WriteLine(Multiplier(a, b));


            //ask for name
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();
            //call Welcome()
            Welcome(name);
            //calling Farewell()
            Farewell();

        }

        //multiply two integers
        static int Multiplier(int a, int b)
        {
            return a * b;
        }
        //welcome method        
        static void Welcome(string name)
        {
            Console.WriteLine($"Hello, {name}! It is nice to meet you!");
        }
        //farewell
        static void Farewell()
        {
            Console.WriteLine("Have a fantastic day!");
        }
    }
}
