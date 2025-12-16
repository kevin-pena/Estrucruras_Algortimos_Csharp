using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionarios;

internal class Diccionario<TKey, TValue>
{
    private Dictionary<TKey, TValue> datos;

    public Diccionario()
    {
        datos = new Dictionary<TKey, TValue>();
    }

    public bool Insertar(TKey clave, TValue valor)
    {
        if (datos.ContainsKey(clave))
        {
            datos[clave] = valor;
            return false; // clave reemplazada
        }

        datos.Add(clave, valor);
        return true; // clave nueva
    }

    public bool TryGetValue(TKey clave, out TValue valor)
    {
        return datos.TryGetValue(clave, out valor);
    }

    public bool Eliminar(TKey clave)
    {
        return datos.Remove(clave);
    }

    public string Mostrar()
    {
        if (!datos.Any())
            return "DICCIONARIO\nEl diccionario está vacío.";

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("DICCIONARIO");
        sb.Append(string.Join(Environment.NewLine, datos.Select(p => $"{p.Key} -> {p.Value}")));
        return sb.ToString();
    }

    public void Clear() => datos.Clear();

    public int Count() => datos.Count;

    public bool ContainsKey(TKey clave) => datos.ContainsKey(clave);

    public List<TKey> GetKeys() => datos.Keys.ToList();

    public List<TValue> GetValues() => datos.Values.ToList();
}