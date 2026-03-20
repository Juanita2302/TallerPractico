using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TallerPractico.Clases
{
    internal class Empresa
    {

        private List<Empleado> ListaEmpleados { get; }


        public Empresa()
        {
            ListaEmpleados = new List<Empleado>();
        }




        public void AgregarEmpleado(Empleado nuevoEmpleado) {
            ListaEmpleados.Add(nuevoEmpleado);
        }

        public void MostrarEmpleados()
        {
            
            for(int i = 0; i < ListaEmpleados.Count; i++)
            {
                ListaEmpleados[i].MostrarDatos();
            }
        }

        public void AgregarEmpleado(List<Empleado> nuevosEmpleados)
        {
            ListaEmpleados.AddRange(nuevosEmpleados);
        }
    }
}
