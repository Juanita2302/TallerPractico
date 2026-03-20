using System;
using System.Collections.Generic;
using TallerPractico.Clases;

namespace TallerPractico
{
    class Program
    {
        static void Main(string[] args) 
        {
            Console.WriteLine("--- SISTEMA DE GESTIÓN DE EMPLEADOS ---");

            Empresa miEmpresa = new Empresa();

            EmpleadoTiempoCompleto empleado1 = new EmpleadoTiempoCompleto(1, "Ana Gómez", 50000);
            EmpleadoPorHoras empleado2 = new EmpleadoPorHoras(2, "Luis Pérez", 40, 1500);

            EmpleadoTiempoCompleto empleado3 = new EmpleadoTiempoCompleto(3, "Carlos Ruiz", 45000);

            miEmpresa.AgregarEmpleado(empleado1); // Uso de sobrecarga 1

            List<Empleado> grupoNuevos = new List<Empleado> { empleado2, empleado3 };
            miEmpresa.AgregarEmpleado(grupoNuevos); // Uso de sobrecarga 2

            Console.WriteLine("\nMostrando información de la plantilla (Polimorfismo en acción):");
            Console.WriteLine("--------------------------------------------------");

            miEmpresa.MostrarEmpleados();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}