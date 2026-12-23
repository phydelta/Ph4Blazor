namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// <see cref="TimeProvider"/> that can be controlled for the timer tests (auto-close of <c>Toast</c>): time
/// only advances with <see cref="Avanzar"/>, which fires on the test thread the timers that expire.
/// </summary>
public sealed class TiempoDePrueba : TimeProvider
{
    private readonly List<Temporizador> _temporizadores = [];
    private DateTimeOffset _ahora = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>Timers created and not yet released.</summary>
    public int Activos => _temporizadores.Count(t => !t.Liberado);

    /// <summary>Timers created in total (released or not).</summary>
    public int Creados { get; private set; }

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => _ahora;

    /// <inheritdoc />
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var temporizador = new Temporizador(this, callback, state);
        temporizador.Change(dueTime, period);
        _temporizadores.Add(temporizador);
        Creados++;
        return temporizador;
    }

    /// <summary>Advances the clock and fires (once) the timers that expire in that interval.</summary>
    public void Avanzar(TimeSpan intervalo)
    {
        _ahora += intervalo;
        foreach (var temporizador in _temporizadores.ToArray())
        {
            if (!temporizador.Liberado && temporizador.Vence is { } vence && vence <= _ahora)
            {
                temporizador.Vence = null;
                temporizador.Disparar();
            }
        }
    }

    private sealed class Temporizador(TiempoDePrueba tiempo, TimerCallback callback, object? state) : ITimer
    {
        public DateTimeOffset? Vence { get; set; }

        public bool Liberado { get; private set; }

        public void Disparar() => callback(state);

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            Vence = dueTime == Timeout.InfiniteTimeSpan ? null : tiempo._ahora + dueTime;
            return !Liberado;
        }

        public void Dispose() => Liberado = true;

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
