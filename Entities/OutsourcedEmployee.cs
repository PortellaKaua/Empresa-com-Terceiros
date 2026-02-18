using System;
using System.Collections.Generic;
using System.Text;

namespace Empresa.Entities
{
    internal class OutsourcedEmployee : Employee
    {

        public double  Addicionalcharge { get; set; }


        public OutsourcedEmployee()
        {

        }

        public OutsourcedEmployee(string name, int hours, double valuePerHour,double addicionalCharge)
            :base (name, hours, valuePerHour)
        {
            Addicionalcharge = addicionalCharge;
        }


        public override double Payment()
        {
            return base.Payment() + 1.1 * Addicionalcharge;
        }
    }


}
