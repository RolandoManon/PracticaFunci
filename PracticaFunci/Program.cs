using System;

class program
{ 
    static void Main ()
    {
        string[] nombres = new string[5];
        int opcion;

        do
        {
            Console.WriteLine("\n===== Crud basico con arreglos =====");
            Console.WriteLine("1. Agregar nombre");
            Console.WriteLine("2. Mostrar nombre");
            Console.WriteLine("3. Editar nombre");
            Console.WriteLine("4. Eliminar nombre");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: AgregarNombres(nombres); break;
                case 2: MostrarNombres(nombres); break;
                case 3: EditarNombres(nombres); break;
                case 4: EliminarNombres(nombres); break;
                case 5: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opcion no valida"); break;
            }
        } while(opcion != 5);
    }

    static void AgregarNombres(string[] lista)
    {
        Console.WriteLine("Ingrese el nombre que desea agregar");
        string nuevoNOMBRE = Console.ReadLine();
        for (int i = 0; i < lista.Length; i++)
        {
            if (lista[i] == null)
            {
                lista[i] = nuevoNOMBRE;
                Console.WriteLine("Nombre agregado exitosamente.");
                return;
            }
        }
        Console.WriteLine("La lista esta llena. No se puede agregar mas nombres.");
    }

    static void MostrarNombres(string[]lista)
    {
        foreach (string nombres in lista)
        { 
            if (nombres != null)
            {
                Console.WriteLine(nombres);
            } 
        }
        
    }

    static void EditarNombres(string[] lista)
    {
        Console.WriteLine("Ingrese el nombre que desea editar");
        string nombreAEditar = Console.ReadLine();
        for (int  i = 0;  i < lista.Length;  i++)
        {
            if (lista[i] == nombreAEditar)
            {
                Console.WriteLine("Ingrese el nuevo nombre");
                string nuevoNOMBRE = Console.ReadLine();
                lista[i] = nuevoNOMBRE;
                Console.WriteLine("Nombre editado exitosamente.");
                return;
            }
        }

        Console.WriteLine("Nombre no encontrado.");
    }

    static void EliminarNombres(string[] lista)

    {
        Console.WriteLine("Ingrese el nombre que desea eliminar");
        string eliminar = Console.ReadLine();
        for(int i = 0; i < lista.Length; i ++)
        {
            if (lista[i]== eliminar)
            {
                lista[i] = null;
                Console.WriteLine("Nombre eliminado exitosamente");
                return;
            }
        }
        Console.WriteLine("Nombre no encontrado.");
    }
}
