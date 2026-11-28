namespace ProyectoString;

class Program
{
    static void Main()
    {
        string? opcion;
        do
        {
            Console.WriteLine();
            Console.WriteLine("===== OPERACIONES CON STRINGS =====");
            Console.WriteLine("1. ¿Es palíndromo?");
            Console.WriteLine("2. Todo en mayúsculas y en minúsculas");
            Console.WriteLine("3. Número de ocurrencias de una letra");
            Console.WriteLine("4. Repetir dos strings N veces");
            Console.WriteLine("5. Duplicar cada letra (NBA -> NNBBAA)");
            Console.WriteLine("6. Borrar del primero las apariciones del segundo");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                    case "1": EsPalindromo(); break;
                    case "2": MayusculasMinusculas(); break;
                    case "3": ContarOcurrencias(); break;
                    case "4": RepetirDosStrings(); break;
                    case "5": DuplicarLetras(); break;
                    case "6": BorrarApariciones(); break;
                    case "0": Console.WriteLine("¡Hasta luego!"); break;
                    default: Console.WriteLine("Opción no válida."); break;
            }
        } while (opcion != "0");
    }

    // Escribe el mensaje y devuelve lo que teclea el usuario
    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()!;
    }

    // ¿Es palíndromo?
    static void EsPalindromo()
    {
        string texto = LeerTexto("Escribe un texto: ");
        string limpio = texto.ToLower().Replace(" ", "");
        string alReves = "";
        for (int i = limpio.Length - 1; i >= 0; i--)
        {
            alReves = alReves + limpio[i];
        }
        if (limpio == alReves) Console.WriteLine($"«{texto}» sí es palíndromo");
        else Console.WriteLine($"«{texto}» no es palíndromo");
    }

    // Todo en mayúsculas y en minúsculas
    static void MayusculasMinusculas()
    {
        string texto = LeerTexto("Escribe un texto: ");
        Console.WriteLine($"En mayúsculas: {texto.ToUpper()}");
        Console.WriteLine($"En minúsculas: {texto.ToLower()}");
    }

    // Número de ocurrencias de una letra
    static void ContarOcurrencias()
    {
        string texto = LeerTexto("Escribe un texto: ");
        char letra = LeerTexto("Letra a buscar: ")[0];
        texto = texto.ToLower();
        letra = char.ToLower(letra);
        int veces = 0;
        for (int i = 0; i < texto.Length; i++)
        {
            if (texto[i] == letra)
            {
                veces++;
            }
        }
        Console.WriteLine($"La letra '{letra}' aparece {veces} veces");
    }

    // Repetir dos strings N veces
    static void RepetirDosStrings()
    {
        string primero = LeerTexto("Primer texto: ");
        string segundo = LeerTexto("Segundo texto: ");
        int veces = int.Parse(LeerTexto("¿Cuántas veces? "));
        string resultado = "";
        for (int i = 0; i < veces; i++)
        {
            resultado = resultado + primero + " " + segundo + " ";
        }
        Console.WriteLine(resultado.Trim());
    }

    // Duplicar cada letra (NBA -> NNBBAA)
    static void DuplicarLetras()
    {
        string texto = LeerTexto("Escribe un texto: ");
        string resultado = "";
        for (int i = 0; i < texto.Length; i++)
        {
            resultado = resultado + texto[i] + texto[i];
        }
        Console.WriteLine(resultado);
    }

    // Borrar del primero las apariciones del segundo
    static void BorrarApariciones()
    {
        string texto = LeerTexto("Texto: ");
        string quitar = LeerTexto("Qué quieres borrar: ");
        string resultado = texto.Replace(quitar, "", StringComparison.OrdinalIgnoreCase);
        resultado = resultado.Trim().Replace("  ", " ");
        Console.WriteLine(resultado);
    }
}
