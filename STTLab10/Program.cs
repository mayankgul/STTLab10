namespace STTLab10
{
    class Program
    {
        private int data;
        private static int activeCount = 0;

        public Program()
        {
            activeCount++;
            Console.WriteLine("Constructor Called");
            Console.WriteLine($"Active objects after construction: {activeCount}");
        }

        ~Program()
        {
            activeCount--;
            Console.WriteLine("Object Destroyed");
            Console.WriteLine($"Active objects after destruction: {activeCount}");
        }

        public void set_data(int x)
        {
            data = x;
        }

        public void show_data()
        {
            Console.WriteLine($"Data value: {data}");
        }

        //static void Main(string[] args)
        //{
        //    Program p1 = new Program();
        //    Program p2 = new Program();
        //    Program p3 = new Program();

        //    p1.set_data(10);
        //    p2.set_data(20);
        //    p3.set_data(30);

        //    Console.WriteLine("Stored values in order:");
        //    p1.show_data();
        //    p2.show_data();
        //    p3.show_data();

        //    Console.WriteLine("End of Main method scope. Objects will become eligible for GC if references are removed");

        //    p1 = null;
        //    p2 = null;
        //    p3 = null;

        //    GC.Collect();
        //    GC.WaitForPendingFinalizers();

        //    Console.WriteLine("After forcing GC and waiting for finalizers");
        //}
    }
}
