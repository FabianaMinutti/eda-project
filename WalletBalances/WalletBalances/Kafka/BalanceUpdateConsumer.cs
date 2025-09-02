using Confluent.Kafka;
using System.Text.Json;
using System.Text.Json.Serialization;
using WalletBalances.Data;
using WalletBalances.Models;

namespace WalletBalances.Kafka
{
    public class BalanceUpdateConsumer : IHostedService
    {
        private readonly ILogger<BalanceUpdateConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConsumer<string, string> _consumer;
        private readonly string _topic = "balance-events";

        public BalanceUpdateConsumer(IConfiguration configuration, ILogger<BalanceUpdateConsumer> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = "balance-processor-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Task.Run(() => Consume(cancellationToken), cancellationToken);
            return Task.CompletedTask;
        }

        private async Task Consume(CancellationToken cancellationToken)
        {
            _consumer.Subscribe(_topic);
            _logger.LogInformation("Kafka Consumer iniciado e inscrito no tópico '{topic}'...", _topic);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(cancellationToken);
                    if (consumeResult == null) continue;

                    _logger.LogInformation("Mensagem recebida: {Message}", consumeResult.Message.Value);

                    var balanceEvent = JsonSerializer.Deserialize<BalanceUpdatedEvent>(consumeResult.Message.Value);
                    if (balanceEvent == null) continue;

                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var balance = await dbContext.Balances.FindAsync(balanceEvent.AccountId);

                    if (balance == null)
                    {
                        balance = new Balance
                        {
                            AccountId = balanceEvent.AccountId,
                            CurrentBalance = balanceEvent.Amount,
                            LastUpdatedAt = DateTime.UtcNow
                        };
                        dbContext.Balances.Add(balance);
                    }
                    else
                    {
                        balance.CurrentBalance += balanceEvent.Amount;
                        balance.LastUpdatedAt = DateTime.UtcNow;
                    }

                    await dbContext.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Saldo da conta {AccountId} atualizado para {NewBalance}", balance.AccountId, balance.CurrentBalance);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Consumo cancelado.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem do Kafka.");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _consumer.Close();
            _consumer.Dispose();
            _logger.LogInformation("Kafka Consumer finalizado.");
            return Task.CompletedTask;
        }

        private record BalanceUpdatedEvent(
                [property: JsonPropertyName("account_id")] Guid AccountId,
                [property: JsonPropertyName("amount")] decimal Amount);
    }
}