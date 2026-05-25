using System;

class Program
{
    static void Main(string[] args)
    {
        string cedula;
        string nombre;
        int tipoEmpleado;
        double horasTrabajadas;
        double precioHora;
        double salarioOrdinario;
        double aumento = 0;
        double salarioBruto;
        double deduccionCCSS;
        double salarioNeto;
        string nombreTipo = "";


        Console.Write("Digite la cedula: ");
        cedula = Console.ReadLine();

        Console.Write("Digite el nombre del empleado: ");
        nombre = Console.ReadLine();

        Console.Write("Digite el tipo de empleado (1-Operario, 2-Tecnico, 3-Profesional): ");
        tipoEmpleado = int.Parse(Console.ReadLine());

        Console.Write("Digite la cantidad de horas trabajadas: ");
        horasTrabajadas = double.Parse(Console.ReadLine());

        Console.Write("Digite el precio por hora: ");
        precioHora = double.Parse(Console.ReadLine());

        
        salarioOrdinario = horasTrabajadas * precioHora;

        
        if (tipoEmpleado == 1)
        {
            aumento = salarioOrdinario * 0.15;
            nombreTipo = "Operario";
        }

        if (tipoEmpleado == 2)
        {
            aumento = salarioOrdinario * 0.10;
            nombreTipo = "Tecnico";
        }

        if (tipoEmpleado == 3)
        {
            aumento = salarioOrdinario * 0.05;
            nombreTipo = "Profesional";
        }

        
        salarioBruto = salarioOrdinario + aumento;
        deduccionCCSS = salarioBruto * 0.0917;
        salarioNeto = salarioBruto - deduccionCCSS;

        Console.WriteLine("\n===== RESULTADOS =====");
        Console.WriteLine("Cedula: " + cedula);
        Console.WriteLine("Nombre Empleado: " + nombre);
        Console.WriteLine("Tipo Empleado: " + nombreTipo);
        Console.WriteLine("Salario por Hora: " + precioHora);
        Console.WriteLine("Cantidad de Horas: " + horasTrabajadas);
        Console.WriteLine("Salario Ordinario: " + salarioOrdinario);
        Console.WriteLine("Aumento: " + aumento);
        Console.WriteLine("Salario Bruto: " + salarioBruto);
        Console.WriteLine("Deduccion CCSS: " + deduccionCCSS);
        Console.WriteLine("Salario Neto: " + salarioNeto);

        Console.ReadKey();
    }
}
