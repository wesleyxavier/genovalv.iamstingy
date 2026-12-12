namespace MaoDeVaca.Application.Abstractions;

/// <summary>
/// Agenda e cancela temporizador para ocultar a barra de desfazer após a limpeza.
/// </summary>
public interface IUndoTimer
{
    void Schedule(TimeSpan delay, Action onElapsed);

    void Cancel();
}
