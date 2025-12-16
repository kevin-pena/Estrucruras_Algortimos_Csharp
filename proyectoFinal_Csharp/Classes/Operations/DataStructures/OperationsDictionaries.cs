using System;
using System.Linq;
using System.Collections.Generic;
using Diccionarios;

namespace DataStructuresAndAlgorithms_InCSharp.Classes.Operations.DataStructures
{
    internal static class OperationsDictionaries
    {
        public static void MenuDictionaries()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Tipos de diccionarios: \n"
                    + "1. Tabla Hash \n"
                    + "2. Diccionario (Dictionary<TKey,TValue>) \n"
                    + "0. Salir \n");

                if (!int.TryParse(Console.ReadLine(), out int opt)) { OperationsList.Deffault(); continue; }

                switch (opt)
                {
                    case 1:
                        ADictionaryOperation(new HashTable<string, string>());
                        break;
                    case 2:
                        ADictionaryOperation(new Diccionario<string, string>());
                        break;
                    case 0:
                        return;
                    default:
                        OperationsList.Deffault();
                        continue;
                }
            } while (true);
        }

        private static void ADictionaryOperation(HashTable<string, string> table)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Tabla Hash - Operaciones:\n"
                    + "1. Insertar\n"
                    + "2. Buscar\n"
                    + "3. Eliminar\n"
                    + "4. Mostrar\n"
                    + "5. Clear\n"
                    + "6. Count\n"
                    + "7. ContainsKey\n"
                    + "8. GetKeys\n"
                    + "9. GetValues\n"
                    + "0. Volver\n");

                if (!int.TryParse(Console.ReadLine(), out int opt)) { OperationsList.Deffault(); continue; }

                switch (opt)
                {
                    case 1:
                        Console.Write("Clave: ");
                        var k1 = Console.ReadLine();
                        Console.Write("Valor: ");
                        var v1 = Console.ReadLine();
                        bool nueva = table.Insertar(k1, v1);
                        Console.WriteLine(nueva ? "Clave añadida." : "Clave reemplazada.");
                        break;
                    case 2:
                        Console.Write("Clave a buscar: ");
                        var kb = Console.ReadLine();
                        if (table.TryGetValue(kb, out var valb)) Console.WriteLine($"Encontrado: {valb}");
                        else Console.WriteLine("No encontrado.");
                        break;
                    case 3:
                        Console.Write("Clave a eliminar: ");
                        var ke = Console.ReadLine();
                        Console.WriteLine(table.Eliminar(ke) ? "Eliminado." : "No existe la clave.");
                        break;
                    case 4:
                        Console.WriteLine(table.Mostrar());
                        break;
                    case 5:
                        table.Clear();
                        Console.WriteLine("Tabla limpiada.");
                        break;
                    case 6:
                        Console.WriteLine($"Count: {table.Count()}");
                        break;
                    case 7:
                        Console.Write("Clave: ");
                        var kc = Console.ReadLine();
                        Console.WriteLine(table.ContainsKey(kc) ? "Existe." : "No existe.");
                        break;
                    case 8:
                        var keys = table.GetKeys();
                        Console.WriteLine(keys.Any() ? string.Join(", ", keys) : "Sin claves.");
                        break;
                    case 9:
                        var vals = table.GetValues();
                        Console.WriteLine(vals.Any() ? string.Join(", ", vals) : "Sin valores.");
                        break;
                    case 0:
                        return;
                    default:
                        OperationsList.Deffault();
                        break;
                }
                Console.ReadKey();
            } while (true);
        }

        private static void ADictionaryOperation(Diccionario<string, string> dict)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Diccionario - Operaciones:\n"
                    + "1. Insertar\n"
                    + "2. Buscar\n"
                    + "3. Eliminar\n"
                    + "4. Mostrar\n"
                    + "5. Clear\n"
                    + "6. Count\n"
                    + "7. ContainsKey\n"
                    + "8. GetKeys\n"
                    + "9. GetValues\n"
                    + "0. Volver\n");

                if (!int.TryParse(Console.ReadLine(), out int opt)) { OperationsList.Deffault(); continue; }

                switch (opt)
                {
                    case 1:
                        Console.Write("Clave: ");
                        var k1 = Console.ReadLine();
                        Console.Write("Valor: ");
                        var v1 = Console.ReadLine();
                        bool nueva = dict.Insertar(k1, v1);
                        Console.WriteLine(nueva ? "Clave añadida." : "Clave reemplazada.");
                        break;
                    case 2:
                        Console.Write("Clave a buscar: ");
                        var kb = Console.ReadLine();
                        if (dict.TryGetValue(kb, out var valb)) Console.WriteLine($"Encontrado: {valb}");
                        else Console.WriteLine("No encontrado.");
                        break;
                    case 3:
                        Console.Write("Clave a eliminar: ");
                        var ke = Console.ReadLine();
                        Console.WriteLine(dict.Eliminar(ke) ? "Eliminado." : "No existe la clave.");
                        break;
                    case 4:
                        Console.WriteLine(dict.Mostrar());
                        break;
                    case 5:
                        dict.Clear();
                        Console.WriteLine("Diccionario limpiado.");
                        break;
                    case 6:
                        Console.WriteLine($"Count: {dict.Count()}");
                        break;
                    case 7:
                        Console.Write("Clave: ");
                        var kc = Console.ReadLine();
                        Console.WriteLine(dict.ContainsKey(kc) ? "Existe." : "No existe.");
                        break;
                    case 8:
                        var keys = dict.GetKeys();
                        Console.WriteLine(keys.Any() ? string.Join(", ", keys) : "Sin claves.");
                        break;
                    case 9:
                        var vals = dict.GetValues();
                        Console.WriteLine(vals.Any() ? string.Join(", ", vals) : "Sin valores.");
                        break;
                    case 0:
                        return;
                    default:
                        OperationsList.Deffault();
                        break;
                }
                Console.ReadKey();
            } while (true);
        }
    }
}