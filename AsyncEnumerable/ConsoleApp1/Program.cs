using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class MyTest : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            Console.WriteLine("Begin Dispose");
            await new ValueTask(Task.Delay(1000));
            Console.WriteLine("End Dispose");
        }
    }

    class Program
    {
        public static async IAsyncEnumerator<int> MyAsyncEnum()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Before await");
                await Task.Delay(1000);
                Console.WriteLine("After await");
                yield return i;
            }
        }
        static async Task<int> Main(string[] args)
        {
            IAsyncEnumerator<int> res = MyAsyncEnum();
            Console.WriteLine("Hello World");
            ValueTask<bool> vt1 = res.MoveNextAsync();
            vt1.AsTask().Wait();
            while (vt1.Result)
            {
                Console.WriteLine(res.Current);
                vt1 = res.MoveNextAsync();
                vt1.AsTask().Wait();
            }
            await using (MyTest mt = new MyTest())
            {

            }
            return 0;
        }
    }
}
