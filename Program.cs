using Confluent.Kafka;

namespace distributed_rate_limiter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Register Kafka Producer
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            builder.Services.AddSingleton<IProducer<string, string>>(
                new ProducerBuilder<string, string>(producerConfig).Build()
            );

            var app = builder.Build();

            // Middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}