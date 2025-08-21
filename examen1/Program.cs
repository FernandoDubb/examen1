using System;

namespace ExamenNotas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Alumno alumno = new Alumno("Fernando Dubon", "20251001", "fernandodubon@unitec.edu");
            Asignatura asignatura = new Asignatura("Programación II", "Ing. Gurdian", "Lunes y Miércoles 6:00 - 7:30:00 pm");

            Matricula matricula = new Matricula(alumno, asignatura);

            try
            {
                Console.WriteLine("Ingrese las 3 notas parciales del alumno:");
                Console.Write("Nota 1: ");
                double n1 = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Nota 2: ");
                double n2 = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Nota 3: ");
                double n3 = double.Parse(Console.ReadLine() ?? "0");

                matricula.ValidarNotas(n1, n2, n3);

                matricula.NotasParciales.Add(n1);
                matricula.NotasParciales.Add(n2);
                matricula.NotasParciales.Add(n3);

                double notaFinal1 = matricula.CalcularNotaFinal();
                Console.WriteLine($"\n[Usando lista] Nota final: {notaFinal1:F2} - {matricula.ObtenerMensajeNota(notaFinal1)}");

                double notaFinal2 = matricula.CalcularNotaFinal(n1, n2, n3);
                Console.WriteLine($"[Usando sobrecarga] Nota final: {notaFinal2:F2} - {matricula.ObtenerMensajeNota(notaFinal2)}");

            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Debe ingresar un número válido para las notas.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error de validación: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
