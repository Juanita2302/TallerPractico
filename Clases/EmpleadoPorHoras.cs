using System;
using System.Collections.Generic;
using System.Text;

namespace TallerPractico.Clases
{
    internal class EmpleadoPorHoras : Empleado
    {

        private double horasTrabajadas;

        public double HorasTrabajadas
        {
            get
            {
                
                return horasTrabajadas;
            }
            set
            {
                if (value > 0)
                {
                     
                    horasTrabajadas = value;
                }
                else
                {
                    Console.WriteLine("Las horas trabajadas deben ser mayores a 0");
                }
            }
        }
        private double valorPorHora;
        public double ValorPorHora {
            get
            {
                return valorPorHora;
            }

            set 
            {

                if (value > 0)
                {
                    valorPorHora = value;
                }
                else
                {
                    Console.WriteLine("Las horas trabajadas deben ser mayores a 0");
                }
            } }

        public EmpleadoPorHoras(int id, string name, double HorasTrabajadas, double ValorPorHora) : base(id, name)
        {
            
            this.HorasTrabajadas = HorasTrabajadas;
            this.ValorPorHora = ValorPorHora;
        }
        
        public override double CalcSalario()
        {
            return valorPorHora * horasTrabajadas;
        }



        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine("Horas Trabajadas:" + horasTrabajadas);
            Console.WriteLine("Valor por hora:" + valorPorHora);
        }
    }
}
