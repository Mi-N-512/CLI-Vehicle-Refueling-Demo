using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_interface_inheritence_Class_Act
{
    public class Car : IVehicle
    {
        int gasoline;
        public void drive()
        {
            Console.WriteLine("Car is driving");
            gasoline--;
        }

        public bool refuel(int capacity)
        {
            if (capacity == 0)
            {
                Console.WriteLine("Car needs to refuel");
                return true;
            }
            else
            {
                Console.WriteLine("Car does not need to refuel");
                return false;
            }
        }


    }
}
