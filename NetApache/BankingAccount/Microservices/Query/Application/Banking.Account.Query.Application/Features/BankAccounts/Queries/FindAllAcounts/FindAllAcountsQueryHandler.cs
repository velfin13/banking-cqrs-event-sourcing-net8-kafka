using Banking.Account.Query.Application.Contracts.Persistence;
using Banking.Account.Query.Domain;
using MediatR;

namespace Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAllAcounts
{
    public class FindAllAcountsQueryHandler : IRequestHandler<FindAllAcountsQuery, IEnumerable<BankAccount>>
    {
        private readonly IBankAccountRepository _bankAccountRepository;

        public FindAllAcountsQueryHandler(IBankAccountRepository bankAccountRepository)
        {
            this._bankAccountRepository = bankAccountRepository;
        }
        public async Task<IEnumerable<BankAccount>> Handle(FindAllAcountsQuery request, CancellationToken cancellationToken)
        {
            return await _bankAccountRepository.GetAllAsync();
        }
    }
}