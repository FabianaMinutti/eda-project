using Confluent.Kafka;
using System.Text.Json;
using WalletCore.Simulator.Models;

namespace WalletCore.Simulator.Kafka
{
    public class KafkaProducer
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _topic;

        public KafkaProducer(IConfiguration configuration)
        {
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };
            _producer = new ProducerBuilder<string, string>(producerConfig).Build();
            _topic = "balance-events";
        }

        public async Task ProduceAsync(BalanceUpdatedEvent message)
        {
            var jsonMessage = JsonSerializer.Serialize(message);
            await _producer.ProduceAsync(_topic, new Message<string, string> { Key = message.AccountId.ToString(), Value = jsonMessage });
        }
    }
}