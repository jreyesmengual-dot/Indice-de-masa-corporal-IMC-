using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


class Persona
{
    public double Peso { get; set; }
    public double Estatura { get; set; }

    public Persona(double peso, double estatura)
    {
        Peso = peso;
        Estatura = estatura;
    }
    public double CalcularIMC()
    {
        return Peso / Math.Pow(Estatura, 2);
    }
    public string ObtenerEstadoNutricional(double imc)
    {
        if (imc < 18.5)
            return "Peso bajo";
        else if (imc >= 18.5 && imc < 25)
            return "Peso normal";
        else if (imc >= 25 && imc < 30)
            return "Sobrepeso";
        else if (imc >= 30 && imc < 40)
            return "Obesidad";
        else
            return "Obesidad extrema";
    }
}   
   class Program
   {
    static void Main(string[] args)
    {
        Console.WriteLine("Cálculo del Índice de Masa Corporal");

        
        Console.Write("Ingrese su peso en kilogramos: ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese su estatura en metros: ");
   
        double estatura = double.Parse(Console.ReadLine());
        Persona persona = new Persona(peso, estatura);
        double imc = persona.CalcularIMC();
        string estado = persona.ObtenerEstadoNutricional(imc);
      
       Console.WriteLine("\n Resultados");
        
       Console.WriteLine($"IMC: {imc:F4}");
        
       Console.WriteLine($"Estado nutricional: {estado}");

       Console.WriteLine("\nPresione cualquier tecla para salir");
     
       Console.ReadKey();

        
        


        
        

        
        
        
        
    }
   }




