using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppMontre
{
    internal class Montre
    
        {
            private int m_heure = 0;
            private int m_minutes =0;
            private int m_secondes = 0;

            public int Heure
            {
                get { return m_heure; }
            }
            public int Minutes
            {
                get { return m_minutes; }
            }
            public int Secondes
            {
                get { return m_secondes; }
            }
            public void AvancerUneSeconde()
            {if (m_secondes >= 0 && m_secondes <= 24)
            {
                m_secondes++;
            }
            else
            {
                m_secondes = 0;
            }
            //    if (m_secondes == 24)
            //{   m_minutes++;

            //}
                if(m_minutes >= 0 && m_minutes<= 59)
            {
                m_minutes++;

            }
            else
            {
                m_minutes = 0;
            
            }
            if (m_heure >= 0 && m_heure <= 23)
            {
                m_heure++;
            }

            else {

                m_heure =0;
            
            }
        }


            public Montre()
            {

            }
            public Montre(int pheure, int minute, int seconde)
            {
                

            }

            public string Courant()
            {

            return$"heure ;{Heure};{Minutes}; {Secondes}";
               }
        }
}
