using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppMultiThermostat
{
    internal class Parcometre
    {
        public const int Cout_Par_Minute = 0;
        private  int m_minuste_restante = 0;
        private int m_montantTotal = 0;
        public const int Monatant_minimun = 0;

        public int Monatant_Total
        {
            get { return m_montantTotal; }
        }
        
    }
}
