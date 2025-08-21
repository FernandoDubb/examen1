using ExamenNotas;
using System;
using System.Collections.Generic;

public class Matricula : CalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; } = new List<double>(3);

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
    }

    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (var n in NotasParciales) suma += n;
        return Normalizar(suma); 
    }

    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        double suma = n1 + n2 + n3;
        return Normalizar(suma); 
    }

    public void ValidarNotas(double n1, double n2, double n3)
    {
        if (n1 < 0 || n2 < 0 || n3 < 0)
            throw new ArgumentException("Las notas no pueden ser negativas.");

        if (n1 + n2 > 30)
            throw new ArgumentException("La suma de las notas 1 y 2 no puede ser mayor a 30.");

        if (n3 > 40)
            throw new ArgumentException("La nota del tercer parcial no puede ser mayor a 40.");
    }
    private double Normalizar(double suma)
    {
        return (suma / 70.0) * 100.0; 
    }

    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal <= 59) return "Reprobado";
        if (notaFinal <= 79) return "Bueno";
        if (notaFinal <= 89) return "Muy Bueno";
        return "Sobresaliente";
    }
}


