using System;
using System;
using System.Collections.Generic;
using UniTurnos_II.FactoryCitas;

namespace UniTurnos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA UNITURNOS - MANTENIMIENTO EVOLUTIVO Y REFACTORIZACIÓN ===");

            ICitaRepository repositorio = new CitaRepositoryMemoria();
            string[] solicitudes = { "academica", "  ASESORIA  ", "" };

            foreach (string tipo in solicitudes)
            {
                try
                {
                    Console.WriteLine($"\nSolicitando servicio de tipo: '{tipo}'...");
                    ICita nuevaCita = CitaFactory.CrearCita(tipo);
                    nuevaCita.ProcesarSolicitud();
                    repositorio.Guardar(nuevaCita);
                    Console.WriteLine("Cita registrada correctamente en el repositorio.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error controlado de validación: {ex.Message}");
                }
            }

            Console.WriteLine($"\nTotal de citas almacenadas en sesión: {repositorio.ObtenerTodas().Count}");
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}