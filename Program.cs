using System;
using System.Collections.Generic;

namespace GestionEstudiantes
{
    // 1. DEFINICIÓN DE LA CLASE ESTUDIANTE
    // 'public' significa que se puede usar desde cualquier parte
    // 'class' define que es una clase
    // 'Estudiante' es el nombre de nuestra clase
    public class Estudiante
    {
        // PROPIEDADES (son como las características del estudiante)
        // GET: permite leer el valor
        // SET: permite cambiar el valor
        
        // Cada estudiante tendrá un ID único (número)
        public int ID { get; set; }
        
        // Nombre(s) del estudiante
        public string Nombres { get; set; }
        
        // Apellido(s) del estudiante
        public string Apellidos { get; set; }
        
        // Dirección del estudiante
        public string Direccion { get; set; }
        
        // ARREGLO para 3 teléfonos
        // string[] significa "arreglo de textos"
        public string[] Telefonos { get; set; }

        // CONSTRUCTOR: Es un método ESPECIAL que se ejecuta
        // cuando creamos un nuevo objeto Estudiante
        // Sirve para darle valores iniciales
        public Estudiante(int id, string nombres, string apellidos, 
                          string direccion, string[] telefonos)
        {
            // this.ID se refiere a la propiedad ID de ESTE objeto
            // id es el valor que recibe el constructor
            ID = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Direccion = direccion;
            Telefonos = telefonos;
        }

        // MÉTODO para mostrar información
        // Un método es una función que hace algo con el objeto
        public void MostrarInformacion()
        {
            Console.WriteLine("\n=== INFORMACIÓN DEL ESTUDIANTE ===");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Nombre completo: {Nombres} {Apellidos}");
            Console.WriteLine($"Dirección: {Direccion}");
            Console.WriteLine("Teléfonos registrados:");
            
            // CICLO FOR para mostrar los 3 teléfonos
            // Telefonos.Length nos da cuántos elementos tiene el arreglo (3)
            for (int i = 0; i < Telefonos.Length; i++)
            {
                // i es el índice: 0, 1, 2
                // i+1 muestra: 1, 2, 3 (más amigable para el usuario)
                Console.WriteLine($"  Teléfono {i + 1}: {Telefonos[i]}");
            }
            Console.WriteLine("===============================\n");
        }
    }

    // 2. PROGRAMA PRINCIPAL
    class Program
    {
        // LISTA para almacenar TODOS los estudiantes
        // List<Estudiante> es como una bolsa donde metemos objetos Estudiante
        // 'static' significa que es una sola lista para todo el programa
        static List<Estudiante> listaEstudiantes = new List<Estudiante>();

        // MÉTODO PRINCIPAL: Aquí empieza a ejecutarse el programa
        static void Main(string[] args)
        {
            bool continuar = true;

            Console.WriteLine("=================================");
            Console.WriteLine("  SISTEMA DE GESTIÓN DE ESTUDIANTES");
            Console.WriteLine("=================================\n");

            // CICLO WHILE: Se repite mientras continuar sea true
            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                // SWITCH: Como un "si, entonces" múltiple
                switch (opcion)
                {
                    case "1":
                        RegistrarEstudiante();
                        break;
                    case "2":
                        MostrarEstudiantes();
                        break;
                    case "3":
                        BuscarEstudiantePorID();
                        break;
                    case "4":
                        Console.WriteLine("¡Gracias por usar el sistema!");
                        continuar = false;  // Sale del ciclo
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }

        // MÉTODO para mostrar el menú
        static void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Registrar nuevo estudiante");
            Console.WriteLine("2. Mostrar todos los estudiantes");
            Console.WriteLine("3. Buscar estudiante por ID");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
        }

        // MÉTODO para registrar un nuevo estudiante
        static void RegistrarEstudiante()
        {
            Console.WriteLine("\n--- REGISTRO DE ESTUDIANTE ---");

            try  // TRY-CATCH: Intenta hacer esto, si hay error, lo captura
            {
                // Solicitar ID
                Console.Write("ID del estudiante: ");
                int id = int.Parse(Console.ReadLine());  // Convierte texto a número

                // VERIFICAR si el ID ya existe
                // Recorre la lista de estudiantes
                foreach (var estudiante in listaEstudiantes)
                {
                    if (estudiante.ID == id)
                    {
                        Console.WriteLine("Error: Ya existe un estudiante con este ID.");
                        return;  // Sale del método
                    }
                }

                // Solicitar otros datos
                Console.Write("Nombres: ");
                string nombres = Console.ReadLine();

                Console.Write("Apellidos: ");
                string apellidos = Console.ReadLine();

                Console.Write("Dirección: ");
                string direccion = Console.ReadLine();

                // CREAR ARREGLO para 3 teléfonos
                string[] telefonos = new string[3];  // Arreglo de 3 elementos

                Console.WriteLine("Ingrese 3 números de teléfono:");
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"Teléfono {i + 1}: ");
                    telefonos[i] = Console.ReadLine();  // Guarda en posición i
                }

                // CREAR OBJETO Estudiante usando el constructor
                Estudiante nuevoEstudiante = new Estudiante(
                    id,           // valor para ID
                    nombres,      // valor para Nombres
                    apellidos,    // valor para Apellidos
                    direccion,    // valor para Direccion
                    telefonos     // valor para Telefonos (el arreglo)
                );

                // AGREGAR a la lista
                listaEstudiantes.Add(nuevoEstudiante);

                Console.WriteLine("\n¡Estudiante registrado exitosamente!");
                nuevoEstudiante.MostrarInformacion();  // Usa el método del objeto
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Formato incorrecto. Asegúrese de ingresar números para el ID.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
        }

        // MÉTODO para mostrar todos los estudiantes
        static void MostrarEstudiantes()
        {
            if (listaEstudiantes.Count == 0)  // Si la lista está vacía
            {
                Console.WriteLine("\nNo hay estudiantes registrados.");
                return;
            }

            Console.WriteLine($"\n=== LISTA DE ESTUDIANTES ({listaEstudiantes.Count} registros) ===");

            // FOREACH: Para cada estudiante en la lista, haz...
            foreach (var estudiante in listaEstudiantes)
            {
                estudiante.MostrarInformacion();  // Muestra info de cada uno
            }
        }

        // MÉTODO para buscar estudiante por ID
        static void BuscarEstudiantePorID()
        {
            if (listaEstudiantes.Count == 0)
            {
                Console.WriteLine("\nNo hay estudiantes registrados.");
                return;
            }

            try
            {
                Console.Write("\nIngrese el ID del estudiante a buscar: ");
                int idBuscado = int.Parse(Console.ReadLine());

                bool encontrado = false;  // Bandera para saber si lo encontró

                // Buscar en la lista
                foreach (var estudiante in listaEstudiantes)
                {
                    if (estudiante.ID == idBuscado)
                    {
                        Console.WriteLine("\nEstudiante encontrado:");
                        estudiante.MostrarInformacion();
                        encontrado = true;
                        break;  // Sale del ciclo foreach
                    }
                }

                if (!encontrado)  // Si encontrado es false
                {
                    Console.WriteLine($"No se encontró ningún estudiante con ID {idBuscado}.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Formato incorrecto. Ingrese un número válido.");
            }
        }
    }
}