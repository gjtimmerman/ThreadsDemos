namespace MyFirstProj
{
    internal class Program
    {
        static Action ?action;

        static void g()
        {
            action!();
        }
        

        static void f(object? o)
        {
            int i = 0;
            action = () => Console.WriteLine(i++);
            g();

        }
        static void Main(string[] args)
        {
            Thread th1 = new Thread(f);
            th1.Start();
            Thread th2 = new Thread(f);
            th2.Start();
            th1.Join();
            th2.Join();
            Console.WriteLine();
        }
    }
}