using System;

class Program
{
    static void Main()
    {
       
        Console.WriteLine("===== REGISTRO DE LA NAVE ESPACIAL =====");

        string modelo = "X-Wing 3000";
        int capacidadCarga = 5000;
        float nivelCombustible = 75.5f;
        bool motorSaltoActivo = true;

        Console.WriteLine("Modelo: " + modelo +
                          " | Capacidad: " + capacidadCarga +
                          " kg | Combustible: " + nivelCombustible +
                          "% | Motor de Salto Activo: " + motorSaltoActivo);

        
        Console.WriteLine("\n===== EXPANSIÓN DE MEMORIA =====");

        short sensoresActivos = 128;
        int registroProcesador;

        registroProcesador = sensoresActivos; 

        double precisionTotal = registroProcesador; 

        Console.WriteLine("Precisión total: " + precisionTotal);

       
        Console.WriteLine("\n===== AJUSTE DE ENERGÍA =====");

        double energiaGenerada = 987.65;
        int energiaLimitada;

        energiaLimitada = (int)energiaGenerada;

        Console.WriteLine("Energía original: " + energiaGenerada);
        Console.WriteLine("Energía truncada: " + energiaLimitada);

        Console.WriteLine("\n===== RECEPCIÓN DE COORDENADAS =====");

        Console.Write("Ingrese la distancia al planeta más cercano: ");
        string entradaRadar = Console.ReadLine();

        int distancia = int.Parse(entradaRadar);

        int distanciaFinal = distancia + 100;

        Console.WriteLine("Distancia con margen de seguridad: " + distanciaFinal);

       
        Console.WriteLine("\n===== PANEL DE CONTROL =====");

        string señalOxigeno = "true";
        bool estadoOxigeno = Convert.ToBoolean(señalOxigeno);

        string temperaturaCabina = "22.8";
        double temperatura = Convert.ToDouble(temperaturaCabina);

        Console.WriteLine("Oxígeno activo: " + estadoOxigeno);
        Console.WriteLine("Temperatura cabina: " + temperatura);

      
        Console.WriteLine("\n===== REPORTE DE MISIÓN =====");

        double velocidadLuz = 299792.458;

        string velocidadTexto = velocidadLuz.ToString();
        string velocidadFormato = velocidadLuz.ToString("N3");

        Console.WriteLine("Velocidad normal: " + velocidadTexto);
        Console.WriteLine("Velocidad formateada: " + velocidadFormato);

   
        Console.WriteLine("\n===== CALCULADORA DE SUMINISTROS =====");

        Console.Write("Ingrese el precio por galón de Litio: ");
        string precioTexto = Console.ReadLine();

        double precio = Convert.ToDouble(precioTexto);

        double impuesto = precio * 0.12;
        double total = precio + impuesto;

        int totalEntero = (int)total; 

        Console.WriteLine("El costo final de suministro es: " + totalEntero);

        Console.WriteLine("\n===== SÍMBOLO DE BUENA SUERTE =====");

        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⣤⣤⣀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⢀⣾⣿⣿⣿⣿⣿⣷⣷⣷⣷⡀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⣿     ⣿⣿⣿⣷⣷⣷⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⣿     ⣿⣿⣿⣷⣷⣷⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣷⣷⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣷⣷⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⣿⣿⣿⣿⣷⣷⣷⠏⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠈⠻⣿⣿⣿⣿⣷⣷⠟⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⣷⣷⣷⠀⣷⣷⣷⠀⠀⠀⠀⠀");

        Console.WriteLine("\n Buena suerte en parciales ");

        Console.Write("\n¿Qué te gustaría o qué harás el 14 de febrero? ");
        string plan14 = Console.ReadLine();

        Console.WriteLine("Mensaje de misión registrado: " + plan14);
    }
}
