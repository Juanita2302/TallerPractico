using System;
using System.Collections.Generic;
using System.Text;

namespace TallerPractico.Clases
{
    internal class EmpleadoTiempoCompleto(int id, string name, double salarioFijo) : Empleado(id,name)
    {
        private double salarioFijo = salarioFijo;


        public double SalarioFijo
        {
            get
            {
                return salarioFijo;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("El salario no puede ser menor a 0");

                }
                else
                {
                    this.salarioFijo = value;
                }
            }
        }

        public override double CalcSalario()
        {
            return this.salarioFijo;
        }



    }
}
