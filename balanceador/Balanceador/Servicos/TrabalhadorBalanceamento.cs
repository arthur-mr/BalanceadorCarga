namespace Balanceador.Servicos;

public sealed class TrabalhadorBalanceamento(
    BalanceadorDeCarga balanceador,
    ILogger<TrabalhadorBalanceamento> registro,
    int intervaloCicloMs = 250) : BackgroundService
{
    private readonly TimeSpan intervaloCiclo = TimeSpan.FromMilliseconds(Math.Max(50, intervaloCicloMs));

    protected override async Task ExecuteAsync(CancellationToken cancelamento)
    {
        using var temporizador = new PeriodicTimer(intervaloCiclo);
        try
        {
            do
            {
                await balanceador.ExecutarCiclo(cancelamento);
            }
            while (await temporizador.WaitForNextTickAsync(cancelamento));
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
        }
        catch (Exception erro)
        {
            registro.LogCritical(erro, "Falha no balanceador.");
            throw;
        }
    }
}
