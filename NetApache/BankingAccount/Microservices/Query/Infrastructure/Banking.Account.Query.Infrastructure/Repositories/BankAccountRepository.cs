using Banking.Account.Query.Application.Contracts.Persistence;
using Banking.Account.Query.Domain;
using Banking.Account.Query.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Banking.Account.Query.Infrastructure.Repositories
{
    public class BankAccountRepository : RepositoryBase<BankAccount>, IBankAccountRepository
    {
        public BankAccountRepository(MysqlDbContext context) : base(context)
        {
        }

        public async Task DeleteByIdentifier(string accountIdentifier)
        {
            var bankAccount = await _context.BankAccounts!.Where(x => x.Identifier == accountIdentifier).FirstOrDefaultAsync() ?? throw new Exception($"No se pudo eliminar a la cuenta bancaria con el id {accountIdentifier}");
            _context.BankAccounts!.Remove(bankAccount);
            await _context.SaveChangesAsync();
        }

        public async Task DepositBankAccountByIdentifier(BankAccount bankAccount)
        {
            var account = await _context.BankAccounts!.Where(x => x.Identifier == bankAccount.Identifier).FirstOrDefaultAsync()
            ?? throw new Exception($"No se pudo actualizar la cuenta de banco {bankAccount.Identifier}");
            account.Balance += bankAccount.Balance;
            await UpdateAsync(account);
        }

        public async Task<IEnumerable<BankAccount>> FindByAccountHolder(string accountHolder)
        {
            return await _context.BankAccounts!.Where(x => x.AccountHolder == accountHolder).ToListAsync();
        }

        public async Task<BankAccount> FindByAccountIdentifier(string accountIdentifier)
        {
            return await _context.BankAccounts!.Where(x => x.Identifier == accountIdentifier).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<BankAccount>> FindByBalanceGreaterThan(double balance)
        {
            return await _context.BankAccounts!.Where(x => x.Balance > balance).ToListAsync();

        }

        public async Task<IEnumerable<BankAccount>> FindByBalanceLessThan(double balance)
        {
            return await _context.BankAccounts!.Where(x => x.Balance < balance).ToListAsync();
        }

        public async Task WithdrawnBankAccountByIdentifier(BankAccount bankAccount)
        {
            var account = await _context.BankAccounts!.Where(x => x.Identifier == bankAccount.Identifier).FirstOrDefaultAsync()
           ?? throw new Exception($"No se pudo actualizar la cuenta de banco {bankAccount.Identifier}");

            if (account.Balance < bankAccount.Balance)
            {
                throw new Exception($"El balance es menor que el dinero que desea retirar para {bankAccount.Identifier}");
            }
            account.Balance -= bankAccount.Balance;
            await UpdateAsync(account);
        }
    }
}