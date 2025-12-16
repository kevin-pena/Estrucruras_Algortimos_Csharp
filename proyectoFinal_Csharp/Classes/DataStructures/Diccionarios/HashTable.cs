using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Diccionarios;

internal class HashTable<TKey, TValue>
{
    private const int TAMANO = 10;
    private LinkedList<(TKey clave, TValue valor)>[] tabla;

    public HashTable()
    {
        tabla = new LinkedList<(TKey, TValue)>[TAMANO];
    }

    private int FuncionHash(TKey clave)
    {
        int hash = clave?.GetHashCode() ?? 0;
        if (hash < 0) hash = -hash;
        return hash % TAMANO;
    }

    public bool Insertar(TKey clave, TValue valor)
    {
        int indice = FuncionHash(clave);

        if (tabla[indice] == null)
            tabla[indice] = new LinkedList<(TKey, TValue)>();

        var comparer = EqualityComparer<TKey>.Default;

        foreach (var par in tabla[indice])
        {
            if (comparer.Equals(par.clave, clave))
            {
                tabla[indice].Remove(par);
                tabla[indice].AddLast((clave, valor));
                return false; // clave reemplazada
            }
        }

        tabla[indice].AddLast((clave, valor));
        return true; // clave nueva
    }

    public bool TryGetValue(TKey clave, out TValue valor)
    {
        int indice = FuncionHash(clave);

        if (tabla[indice] != null)
        {
            var comparer = EqualityComparer<TKey>.Default;
            foreach (var par in tabla[indice])
            {
                if (comparer.Equals(par.clave, clave))
                {
                    valor = par.valor;
                    return true;
                }
            }
        }

        valor = default;
        return false;
    }

    public bool Eliminar(TKey clave)
    {
        int indice = FuncionHash(clave);

        if (tabla[indice] != null)
        {
            var comparer = EqualityComparer<TKey>.Default;
            foreach (var par in tabla[indice])
            {
                if (comparer.Equals(par.clave, clave))
                {
                    tabla[indice].Remove(par);
                    return true;
                }
            }
        }

        return false;
    }

    public string Mostrar()
    {
        var sb = new StringBuilder();
        sb.AppendLine("TABLA HASH");

        for (int i = 0; i < TAMANO; i++)
        {
            sb.Append($"[{i}] ");
            if (tabla[i] != null && tabla[i].Count > 0)
            {
                sb.Append(string.Join(" -> ", tabla[i].Select(p => $"({p.clave}, {p.valor})")));
            }
            else sb.Append("Vacío");

            sb.AppendLine();
        }

        return sb.ToString();
    }

    public void Clear()
    {
        for (int i = 0; i < TAMANO; i++)
            tabla[i]?.Clear();
    }

    public int Count() =>
        tabla.Where(l => l != null).Sum(l => l.Count);

    public bool ContainsKey(TKey clave) =>
        tabla[FuncionHash(clave)]?.Any(x => EqualityComparer<TKey>.Default.Equals(x.clave, clave)) ?? false;

    public List<TKey> GetKeys() =>
        tabla.Where(l => l != null).SelectMany(l => l.Select(p => p.clave)).ToList();

    public List<TValue> GetValues() =>
        tabla.Where(l => l != null).SelectMany(l => l.Select(p => p.valor)).ToList();
}