using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_interface_inheritence_Class_Act
{
    public interface IVehicle
    {
        void drive();
        bool refuel(int capacity);
    }
}
