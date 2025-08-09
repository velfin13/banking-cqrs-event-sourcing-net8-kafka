using Banking.Account.Query.Application.Contracts.Persistence;
using Banking.Account.Query.Application.Models;
using Banking.Account.Query.Domain;
using Banking.Cqrs.Core.Events;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Banking.Account.Query.Infrastructure.Consumers
{
    public class BankAccountConsumerService : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public KafkaSettings KafkaSettings { get; }

        public BankAccountConsumerService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            using var scope = _scopeFactory.CreateScope();
            KafkaSettings = scope.ServiceProvider.GetRequiredService<IOptions<KafkaSettings>>().Value;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine($"[Kafka] BootstrapServers = {KafkaSettings.Hostname}:{KafkaSettings.Port}");

            var config = new ConsumerConfig
            {
                GroupId = KafkaSettings.GroupId,
                BootstrapServers = $"{KafkaSettings.Hostname}:{KafkaSettings.Port}",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            var topics = new[]
            {
                typeof(AccountOpenedEvent).Name,
                typeof(AccountClosedEvent).Name,
                typeof(FundsDepositedEvent).Name,
                typeof(FundsWithdrawnEvent).Name
            };

            _ = Task.Run(() =>
            {
                using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
                consumer.Subscribe(topics);

                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var cr = consumer.Consume(cancellationToken);
                        Console.WriteLine($"[Kafka] Consumed Topic={cr.Topic}, Partition={cr.Partition}, Offset={cr.Offset}");

                        switch (cr.Topic)
                        {
                            case var t when t == typeof(AccountOpenedEvent).Name:
                            {
                                var evt = JsonConvert.DeserializeObject<AccountOpenedEvent>(cr.Message.Value)!;
                                using var scope = _scopeFactory.CreateScope();
                                var repo = scope.ServiceProvider.GetRequiredService<IBankAccountRepository>();

                                var bankAccount = new BankAccount
                                {
                                    Identifier = evt.Id,
                                    AccountHolder = evt.AccountHolder,
                                    AccountType = evt.AccountType,
                                    Balance = evt.OpeningBalance,
                                    CreationDate = evt.CreatedDate
                                };
                                repo.AddAsync(bankAccount).Wait();
                                break;
                            }

                            case var t when t == typeof(AccountClosedEvent).Name:
                            {
                                var evt = JsonConvert.DeserializeObject<AccountClosedEvent>(cr.Message.Value)!;
                                using var scope = _scopeFactory.CreateScope();
                                var repo = scope.ServiceProvider.GetRequiredService<IBankAccountRepository>();
                                repo.DeleteByIdentifier(evt.Id).Wait();
                                break;
                            }

                            case var t when t == typeof(FundsDepositedEvent).Name:
                            {
                                var evt = JsonConvert.DeserializeObject<FundsDepositedEvent>(cr.Message.Value)!;
                                using var scope = _scopeFactory.CreateScope();
                                var repo = scope.ServiceProvider.GetRequiredService<IBankAccountRepository>();
                                var bankAccount = new BankAccount { Identifier = evt.Id, Balance = evt.Amount };
                                repo.DepositBankAccountByIdentifier(bankAccount).Wait();
                                break;
                            }

                            case var t when t == typeof(FundsWithdrawnEvent).Name:
                            {
                                var evt = JsonConvert.DeserializeObject<FundsWithdrawnEvent>(cr.Message.Value)!;
                                using var scope = _scopeFactory.CreateScope();
                                var repo = scope.ServiceProvider.GetRequiredService<IBankAccountRepository>();
                                var bankAccount = new BankAccount { Identifier = evt.Id, Balance = evt.Amount };
                                repo.WithdrawnBankAccountByIdentifier(bankAccount).Wait();
                                break;
                            }
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // apagado normal
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Kafka] Error: {ex}");
                }
                finally
                {
                    consumer.Close();
                }
            }, cancellationToken);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}