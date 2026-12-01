using Confluent.Kafka;

var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "order-processor",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false
};

using var consumer = new ConsumerBuilder<string, string>(config).Build();
consumer.Subscribe("orders");

var cancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancel.Cancel(); };

try
{
    while (!cancel.IsCancellationRequested)
    {
        var result = consumer.Consume(cancel.Token);
        if (result is null) continue;

        // do the real work first
        Console.WriteLine(
            $"processing '{result.Message.Value}' " +
            $"from partition {result.Partition.Value} offset {result.Offset.Value}");

        // then acknowledge by committing the offset
        consumer.Commit(result);
    }
}
catch (OperationCanceledException) { }
finally
{
    consumer.Close(); // leaves the group cleanly and triggers a final commit/rebalance
}