using System.Globalization;
using System.Text;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Calculation of the panel sizes of <see cref="SplitPane"/>: percentages of the available space (the container
/// minus the separators) that add up to 100 among the expanded panels, within their minimums and maximums. It does not touch the DOM:
/// the component applies the result through CSSOM.
/// </summary>
internal sealed class SplitPaneLayout
{
    private const double Epsilon = 0.0001;

    private readonly Spec[] _specs;
    private readonly double[] _sizes;
    private readonly bool[] _collapsed;
    private readonly double?[] _restore;
    private readonly int[] _receiver;

    public SplitPaneLayout(IReadOnlyList<Spec> specs, double available = 0)
    {
        _specs = [.. specs];
        _sizes = new double[_specs.Length];
        _collapsed = new bool[_specs.Length];
        _restore = new double?[_specs.Length];
        _receiver = new int[_specs.Length];
        Available = Math.Max(0, available);
        Reset();
    }

    /// <summary>Data of a panel: initial size, minimum, maximum, and whether it starts collapsed.</summary>
    public readonly record struct Spec(SplitSize? Size, SplitSize? Min, SplitSize? Max, bool Collapsed = false);

    /// <summary>Number of panels.</summary>
    public int Count => _specs.Length;

    /// <summary>Available space in pixels (0 while unknown: without JavaScript).</summary>
    public double Available { get; private set; }

    /// <summary>Sizes as a percentage (0 for collapsed ones).</summary>
    public IReadOnlyList<double> Sizes => _sizes;

    /// <summary>Whether the panel is collapsed.</summary>
    public bool IsCollapsed(int index) => _collapsed[index];

    /// <summary>Returns to the initial sizes.</summary>
    public void Reset()
    {
        for (var i = 0; i < Count; i++)
        {
            _collapsed[i] = _specs[i].Collapsed;
            _restore[i] = null;
        }

        if (Count > 0 && _collapsed.All(c => c))
        {
            // At least one panel always stays expanded.
            _collapsed[^1] = false;
        }

        // Those with a size (that can be computed) take it; the rest share the remainder equally.
        var conocido = 0.0;
        var sinTamano = 0;
        for (var i = 0; i < Count; i++)
        {
            _sizes[i] = 0;
            if (_collapsed[i])
            {
                continue;
            }

            if (_specs[i].Size?.ToPercent(Available) is { } p)
            {
                _sizes[i] = p;
                conocido += p;
            }
            else
            {
                _sizes[i] = double.NaN;
                sinTamano++;
            }
        }

        var reparto = sinTamano > 0 ? Math.Max(0, 100 - conocido) / sinTamano : 0;
        for (var i = 0; i < Count; i++)
        {
            if (double.IsNaN(_sizes[i]))
            {
                _sizes[i] = reparto;
            }
        }

        Normalize(null);
    }

    /// <summary>Changes the available space (minimums and maximums in pixels change their percentage).</summary>
    public void Resize(double available)
    {
        Available = Math.Max(0, available);
        Normalize(null);
    }

    /// <summary>Minimum of the panel as a percentage.</summary>
    public double MinOf(int index) => _specs[index].Min?.ToPercent(Available) ?? 0;

    /// <summary>Maximum of the panel as a percentage.</summary>
    public double MaxOf(int index) => Math.Max(MinOf(index), _specs[index].Max?.ToPercent(Available) ?? 100);

    /// <summary>
    /// Limits of the size of panel <paramref name="separator"/> when moving the separator that follows it: only that
    /// panel and the next one change. If any of them is collapsed, the separator does not move (minimum = maximum = current size).
    /// </summary>
    public (double Min, double Max) Limits(int separator)
    {
        var a = separator;
        var b = separator + 1;
        if (_collapsed[a] || _collapsed[b])
        {
            return (_sizes[a], _sizes[a]);
        }

        var total = _sizes[a] + _sizes[b];
        var min = Math.Max(MinOf(a), total - MaxOf(b));
        var max = Math.Min(MaxOf(a), total - MinOf(b));
        return min <= max ? (min, max) : (_sizes[a], _sizes[a]);
    }

    /// <summary>Moves the separator so that panel <paramref name="separator"/> measures <paramref name="size"/>.</summary>
    /// <returns><see langword="true"/> if anything changed.</returns>
    public bool Move(int separator, double size)
    {
        var (min, max) = Limits(separator);
        var a = separator;
        var b = separator + 1;
        var total = _sizes[a] + _sizes[b];
        var nuevo = Math.Clamp(size, min, max);
        if (Math.Abs(nuevo - _sizes[a]) < Epsilon)
        {
            return false;
        }

        _sizes[a] = nuevo;
        _sizes[b] = total - nuevo;
        return true;
    }

    /// <summary>
    /// Collapses or expands a panel. When collapsed, its space goes to the next expanded panel (or the previous one), and when
    /// expanded it recovers the size it had. The last expanded panel cannot be collapsed.
    /// </summary>
    /// <returns><see langword="true"/> if it changed.</returns>
    public bool SetCollapsed(int index, bool collapsed)
    {
        if (_collapsed[index] == collapsed)
        {
            return false;
        }

        if (collapsed)
        {
            var vecino = Neighbor(index);
            if (vecino < 0)
            {
                return false;
            }

            _restore[index] = _sizes[index];
            _receiver[index] = vecino;
            _sizes[vecino] += _sizes[index];
            _sizes[index] = 0;
            _collapsed[index] = true;
            Normalize(vecino);
            return true;
        }

        _collapsed[index] = false;
        var recuperado = _restore[index] is > 0;
        _sizes[index] = recuperado
            ? _restore[index]!.Value
            : _specs[index].Size?.ToPercent(Available) ?? Math.Max(MinOf(index), 100.0 / Count);
        _restore[index] = null;

        // The space is returned first to the panel that received it when collapsed; whatever is missing comes from the others.
        var donante = _receiver[index];
        if (recuperado && donante != index && !_collapsed[donante])
        {
            var cede = Math.Min(_sizes[index], Math.Max(0, _sizes[donante] - MinOf(donante)));
            _sizes[donante] -= cede;
        }

        Normalize(index);
        return true;
    }

    /// <summary>State to save: <c>"40,60|01"</c> (sizes and collapsed flags).</summary>
    public string Serialize()
    {
        var sb = new StringBuilder();
        for (var i = 0; i < Count; i++)
        {
            if (i > 0)
            {
                sb.Append(',');
            }

            sb.Append(Math.Round(_sizes[i], 3).ToString(CultureInfo.InvariantCulture));
        }

        sb.Append('|');
        foreach (var c in _collapsed)
        {
            sb.Append(c ? '1' : '0');
        }

        return sb.ToString();
    }

    /// <summary>
    /// Restores a state from <see cref="Serialize"/>; if it is not valid or has a different number of panels, it does nothing.
    /// </summary>
    /// <returns><see langword="true"/> if it applied it.</returns>
    public bool Restore(string? state)
    {
        if (string.IsNullOrEmpty(state) || state.Split('|') is not [var tamanos, var plegados]
            || plegados.Length != Count || plegados.Any(c => c is not ('0' or '1')) || plegados.All(c => c == '1'))
        {
            return false;
        }

        var partes = tamanos.Split(',');
        if (partes.Length != Count)
        {
            return false;
        }

        var nuevos = new double[Count];
        for (var i = 0; i < Count; i++)
        {
            if (!double.TryParse(partes[i], NumberStyles.Float, CultureInfo.InvariantCulture, out nuevos[i])
                || nuevos[i] < 0 || nuevos[i] > 100)
            {
                return false;
            }
        }

        for (var i = 0; i < Count; i++)
        {
            _collapsed[i] = plegados[i] == '1';
            _sizes[i] = _collapsed[i] ? 0 : nuevos[i];
            _restore[i] = null;
        }

        Normalize(null);
        return true;
    }

    private int Neighbor(int index)
    {
        for (var i = index + 1; i < Count; i++)
        {
            if (!_collapsed[i])
            {
                return i;
            }
        }

        for (var i = index - 1; i >= 0; i--)
        {
            if (!_collapsed[i])
            {
                return i;
            }
        }

        return -1;
    }

    // Adjusts the expanded panels to their limits and to a sum of 100, spreading the difference among those with room.
    // "keep" is the panel that was just changed: it is only touched if the others have no room.
    private void Normalize(int? keep)
    {
        var activos = new List<int>();
        for (var i = 0; i < Count; i++)
        {
            if (_collapsed[i])
            {
                _sizes[i] = 0;
            }
            else
            {
                activos.Add(i);
            }
        }

        if (activos.Count == 0)
        {
            return;
        }

        for (var vuelta = 0; vuelta < (2 * Count) + 2; vuelta++)
        {
            foreach (var i in activos)
            {
                _sizes[i] = Math.Clamp(_sizes[i], MinOf(i), MaxOf(i));
            }

            var diferencia = 100 - activos.Sum(i => _sizes[i]);
            if (Math.Abs(diferencia) < Epsilon)
            {
                return;
            }

            var conMargen = activos
                .Where(i => diferencia > 0 ? _sizes[i] < MaxOf(i) - Epsilon : _sizes[i] > MinOf(i) + Epsilon)
                .ToArray();
            var sinFijo = conMargen.Where(i => i != keep).ToArray();
            var candidatos = sinFijo.Length > 0 ? sinFijo : conMargen;
            if (candidatos.Length == 0)
            {
                break;
            }

            foreach (var i in candidatos)
            {
                _sizes[i] += diferencia / candidatos.Length;
            }
        }

        // Limits that cannot all be met at once: the last expanded panel absorbs the difference.
        var resto = 100 - activos.Sum(i => _sizes[i]);
        if (Math.Abs(resto) >= Epsilon)
        {
            var ultimo = activos[^1];
            _sizes[ultimo] = Math.Max(0, _sizes[ultimo] + resto);
        }
    }
}
