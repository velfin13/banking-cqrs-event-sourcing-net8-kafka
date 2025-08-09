using System.Net;
using Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAccountByHolder;
using Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAccountById;
using Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAccountWithBalance;
using Banking.Account.Query.Application.Features.BankAccounts.Queries.FindAllAcounts;
using Banking.Account.Query.Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Account.Query.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AccountLookupController : ControllerBase
    {
        private IMediator _mediator;

        public AccountLookupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("AllAccounts", Name = "GetAllAccounts")]
        [ProducesResponseType(typeof(IEnumerable<BankAccount>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<BankAccount>>> GetAllAccounts()
        {
            return Ok(await _mediator.Send(new FindAllAcountsQuery()));
        }

        [HttpGet("AccountByIdentifier/{id}", Name = "GetAccountByIdentifier")]
        [ProducesResponseType(typeof(IEnumerable<BankAccount>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<BankAccount>>> GetAccountByIdentifier(string id)
        {
            return Ok(await _mediator.Send(new FindAccountByIdQuery { Identifier = id }));
        }

        [HttpGet("AccountByBalance/{id}", Name = "GetAccountByBalance")]
        [ProducesResponseType(typeof(IEnumerable<BankAccount>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<BankAccount>>> GetAccountByBalance(string id, [FromBody] FindAccountWithBalanceQuery query)
        {
            query.Identifier = id;
            return Ok(await _mediator.Send(query));
        }

        [HttpGet("AccountByAccountHolder/{holderName}", Name = "GetAccountByAccountHolder")]
        [ProducesResponseType(typeof(IEnumerable<BankAccount>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<BankAccount>>> GetAccountByAccountHolder(string holderName)
        {

            return Ok(await _mediator.Send(new FindAccountByHolderQuery { AccountHolder = holderName }));
        }
    }
}