using System;
using System.Collections.Generic;
using System.Text;

namespace TallerPractico.Clases
{
    internal abstract class Empleado(int id, string name) : IMostrable
    {

        private int ID { get; set; } = id;
        private string Name { get; set; } = name;

        public abstract double CalcSalario();


        public virtual void MostrarDatos()
        {
            Console.WriteLine("ID:" + this.ID);
            Console.WriteLine("Nombre: " + this.Name);
            Console.WriteLine("Salario: " + CalcSalario());
        }
    }
}
