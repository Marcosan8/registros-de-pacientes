using System;
using System.Collections.Generic;

//
// ======================
//    CLASE PACIENTE
// ======================
//

public class Paciente
{
    public int Id { get; private set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public int Edad { get; set; }
    public string Cedula { get; set; }
    public string Telefono { get; set; }

    public Paciente(int id, string nombre, string apellido, int edad, string cedula, string telefono)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Edad = edad;
        Cedula = cedula;
        Telefono = telefono;
    }
}

//   CLASE SISTEMA DE PACIENTES
 

public class SistemaPacientes
{
    private List<Paciente> pacientes = new List<Paciente>();
    private int nextId = 1;

    // ---------- REGISTRAR ----------
    public void RegistrarPaciente()
    {
        try
        {
            Console.WriteLine("=== Registrar Paciente ===");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();

            Paciente p = new Paciente(nextId++, nombre, apellido, edad, cedula, telefono);
            pacientes.Add(p);

            Console.WriteLine("✔ Paciente registrado correctamente.\n");
        }
        catch
        {
            Console.WriteLine("✘ Error al registrar paciente.\n");
        }
    }

    // ---------- LISTAR ----------
    public void ListarPacientes()
    {
        Console.WriteLine("=== Lista de Pacientes ===");

        if (pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.\n");
            return;
        }

        foreach (var p in pacientes)
        {
            Console.WriteLine($"ID: {p.Id} | {p.Nombre} {p.Apellido} | Edad: {p.Edad} | Cédula: {p.Cedula} | Teléfono: {p.Telefono}");
        }

        Console.WriteLine();
    }

    // ---------- BUSCAR ----------
    public void BuscarPaciente()
    {
        Console.WriteLine("=== Buscar Paciente ===");
        Console.Write("Ingrese nombre o apellido: ");

        string texto = Console.ReadLine().ToLower();

        var encontrados = pacientes.FindAll(p =>
            p.Nombre.ToLower().Contains(texto) ||
            p.Apellido.ToLower().Contains(texto)
        );

        if (encontrados.Count == 0)
        {
            Console.WriteLine("No se encontraron pacientes.\n");
            return;
        }

        Console.WriteLine("\nPacientes encontrados:");
        foreach (var p in encontrados)
        {
            Console.WriteLine($"ID: {p.Id} | {p.Nombre} {p.Apellido} | Edad: {p.Edad}");
        }

        Console.WriteLine();
    }

    // ---------- MODIFICAR ----------
    public void ModificarPaciente()
    {
        try
        {
            Console.WriteLine("=== Modificar Paciente ===");
            Console.Write("Ingrese el ID: ");

            int id = int.Parse(Console.ReadLine());

            Paciente p = pacientes.Find(x => x.Id == id);

            if (p == null)
            {
                Console.WriteLine("✘ Paciente no encontrado.\n");
                return;
            }

            Console.Write($"Nuevo nombre (Actual: {p.Nombre}): ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nombre)) p.Nombre = nombre;

            Console.Write($"Nuevo apellido (Actual: {p.Apellido}): ");
            string apellido = Console.ReadLine();
            if (!string.IsNullOrEmpty(apellido)) p.Apellido = apellido;

            Console.Write($"Nueva edad (Actual: {p.Edad}): ");
            string edadTxt = Console.ReadLine();
            if (!string.IsNullOrEmpty(edadTxt)) p.Edad = int.Parse(edadTxt);

            Console.Write($"Nueva cédula (Actual: {p.Cedula}): ");
            string cedula = Console.ReadLine();
            if (!string.IsNullOrEmpty(cedula)) p.Cedula = cedula;

            Console.Write($"Nuevo teléfono (Actual: {p.Telefono}): ");
            string tel = Console.ReadLine();
            if (!string.IsNullOrEmpty(tel)) p.Telefono = tel;

            Console.WriteLine("✔ Paciente modificado correctamente.\n");
        }
        catch
        {
            Console.WriteLine("✘ Error al modificar.\n");
        }
    }

    // ---------- ELIMINAR ----------
    public void EliminarPaciente()
    {
        try
        {
            Console.WriteLine("=== Eliminar Paciente ===");
            Console.Write("Ingrese el ID: ");

            int id = int.Parse(Console.ReadLine());

            Paciente p = pacientes.Find(x => x.Id == id);

            if (p == null)
            {
                Console.WriteLine("✘ Paciente no encontrado.\n");
                return;
            }

            pacientes.Remove(p);

            Console.WriteLine("✔ Paciente eliminado correctamente.\n");
        }
        catch
        {
            Console.WriteLine("✘ Error al eliminar.\n");
        }
    }
}

//
// =====================================
//               men
// =====================================
//

class Program
{
    static void Main()
    {
        SistemaPacientes sistema = new SistemaPacientes();
        bool running = true;

        Console.WriteLine("=====================================");
        Console.WriteLine("     SISTEMA DE REGISTRO MÉDICO");
        Console.WriteLine("=====================================\n");

        while (running)
        {
            try
            {
                Console.WriteLine("1. Registrar Paciente");
                Console.WriteLine("2. Listar Pacientes");
                Console.WriteLine("3. Buscar Paciente");
                Console.WriteLine("4. Modificar Paciente");
                Console.WriteLine("5. Eliminar Paciente");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                int opcion = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (opcion)
                {
                    case 1: sistema.RegistrarPaciente(); break;
                    case 2: sistema.ListarPacientes(); break;
                    case 3: sistema.BuscarPaciente(); break;
                    case 4: sistema.ModificarPaciente(); break;
                    case 5: sistema.EliminarPaciente(); break;
                    case 6: running = false; break;
                    default: Console.WriteLine("Opción inválida.\n"); break;
                }
            }
            catch
            {
                Console.WriteLine("ERROR: Ingrese un número válido.\n");
            }
        }

        Console.WriteLine("Programa finalizado.");
    }
}
