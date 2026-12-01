using Confluent.Kafka;

var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    Acks = Acks.All,
    EnableIdempotence = true
};

using var producer = new ProducerBuilder<string, string>(config).Build();

for (int i = 1; i <= 5; i++)
{
    var msg = new Message<string, string>
    {
        Key = $"customer-{i % 2}",   // same customer key -> same partition
        Value = $"order {i}"
    };
    var result = await producer.ProduceAsync("orders", msg);
    Console.WriteLine($"sent '{msg.Value}' to {result.TopicPartitionOffset}");
}

producer.Flush(TimeSpan.FromSeconds(5)); // make sure buffered messages are sent