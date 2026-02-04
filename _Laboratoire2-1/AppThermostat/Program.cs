
using System;

namespace AppThermostat
{
    /// <summary>
    /// Ce programme instancie un objet de la classe Thermostat, il permet d'augmenter ou de diminuer la température
    /// d'un degrés à la fois. La température autorisée est entre 5 et 35 degrés Celcius.
    /// 
    ///  TODO : Ajoutez une nouvelle classe au projet nommée Thermostat qui correspond au document.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            thermostat m_thermostat = new thermostat();
            Console.WriteLine(m_thermostat.Temperature);
            string chose = Console.ReadLine();
            string valeur = "";

            switch (chose) {
                case "1": m_thermostat.augmenterTemperature();
                    Console.WriteLine(m_thermostat.Temperature);
                    break;

                case "2": m_thermostat.DiminuerTemperature();
                    break;
                case "3": Console.WriteLine(thermostat.Max_temperature);break;
                    case "4": Console.WriteLine(thermostat.Min_temperature);break;

                
            
            }
        }
    }
}