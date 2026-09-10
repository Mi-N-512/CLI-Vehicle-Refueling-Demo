namespace Vehicle_interface_inheritence_Class_Act
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.drive();
            car.refuel(0);
            Console.WriteLine("How much of gasoline would you like to refuel?");
            int capacity = int.Parse(Console.ReadLine());
            car.refuel(capacity);
            for (int i = 0; i < capacity; i++)
            {
                car.drive();
            }
            car.refuel(capacity);
        }
    }
}
