using Banking.Account.Command.Application.Features.BankAccounts.Commands.OpenAccount;
using Banking.Cqrs.Core.Domain;
using Banking.Cqrs.Core.Events;

namespace Banking.Account.Command.Application.Aggregates
{
    public class AccountAggregate : AgregateRoot
    {
        public bool IsActive { get; set; }
        public double Balance { get; set; }

        public AccountAggregate() { }

        public AccountAggregate(OpenAccountCommand command)
        {
            var accountOpenedEvent = new AccountOpenedEvent(
                command.Id,
                command.AccountHolder,
                command.AccountType,
                DateTime.Now,
                command.OpeningBalance
            );

            RaiseEvent(accountOpenedEvent);
        }

        public void Apply(AccountOpenedEvent @event)
        {
            Id = @event.Id;
            IsActive = true;
            Balance = @event.OpeningBalance;
        }

        public void Deposit(double amount)
        {
            if (!IsActive)
                throw new ArgumentException("Cannot deposit to an inactive account.");

            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.");

            Balance += amount;

            var depositEvent = new FoundsDepositedEvent(Id)
            {
                Id = Id,
                Amount = amount
            };

            RaiseEvent(depositEvent);
        }

        public void Apply(FoundsDepositedEvent @event)
        {
            Id = @event.Id;
            Balance += @event.Amount;
        }

        public void Withdraw(double amount)
        {
            if (!IsActive)
                throw new ArgumentException("Cannot withdraw from an inactive account.");

            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than zero.");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds for withdrawal.");

            Balance -= amount;

            var withdrawalEvent = new FundsWithdrawnEvent(Id)
            {
                Id = Id,
                Amount = amount
            };

            RaiseEvent(withdrawalEvent);
        }

        public void Apply(FundsWithdrawnEvent @event)
        {
            Id = @event.Id;
            Balance -= @event.Amount;
        }

        public void CloseAccount()
        {
            if (!IsActive)
                throw new InvalidOperationException("Account is already inactive.");

            var accountClosedEvent = new AccountClosedEvent(Id)
            {
                Id = Id
            };

            RaiseEvent(accountClosedEvent);
        }

        public void Apply(AccountClosedEvent @event)
        {
            Id = @event.Id;
            IsActive = false;
        }
    }
}