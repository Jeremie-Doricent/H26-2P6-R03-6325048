using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppThermostat
{
    internal class thermostat
    {
        private double m_temperature = 0;
        public const double Max_temperature = 35;
        public const double Min_temperature = 5;
        private const double Temperature_DEfault = 5;

        public double Temperature
        {
            get { return m_temperature; }
        }
        public void augmenterTemperature()
        {
            if (m_temperature <=Max_temperature ) {
                m_temperature++;
            }


        }
        public void DiminuerTemperature()
        {
            if (m_temperature >= Min_temperature)
            {
                m_temperature--;
            }
        }
        public thermostat() {

            
        }
    }
}
