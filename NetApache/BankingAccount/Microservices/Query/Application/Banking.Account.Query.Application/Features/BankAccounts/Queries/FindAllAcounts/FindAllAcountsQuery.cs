using Banking.Account.Query.Domain;
using MediatR;

namespace Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAllAcounts
{
    public class FindAllAcountsQuery : IRequest<IEnumerable<BankAccount>> { }
}