namespace STTLab10
{
    public class Vehicle
    {
        protected int speed;
        protected int fuel;

        public Vehicle(int speed, int fuel)
        {
            this.speed = speed;
            this.fuel = fuel;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} units");
        }

        public virtual void Drive()
        {
            fuel -= 5;
            Console.WriteLine("Vehicle is moving...");
        }
    }

    public class Car : Vehicle
    {
        private int passengers;

        public Car(int speed, int fuel, int passengers) : base(speed, fuel)
        {
            this.passengers = passengers;
        }

        public override void Drive()
        {
            fuel -= 10;
            Console.WriteLine($"Car is moving with passengers ({passengers})");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} units, Passengers: {passengers}");
        }
    }

    public class Truck : Vehicle
    {
        private int cargoWeight;

        public Truck(int speed, int fuel, int cargoWeight) : base(speed, fuel)
        {
            this.cargoWeight = cargoWeight;
        }

        public override void Drive()
        {
            fuel -= 15;
            Console.WriteLine($"Truck is moving with cargo of {cargoWeight} kg");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} units, Cargo: {cargoWeight} kg");
        }
    }

    class Demo
    {
        static void Main(string[] args)
        {
            Vehicle v = new Vehicle(80, 100);
            Car c = new Car(120, 90, 4);
            Truck t = new Truck(70, 120, 3000);

            Vehicle[] vehicles = { v, c, t };

            foreach (Vehicle obj in vehicles)
            {
                obj.Drive();
                obj.ShowInfo();
                Console.WriteLine();
            }
        }
    }
}
