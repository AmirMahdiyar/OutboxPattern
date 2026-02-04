using Microsoft.AspNetCore.Mvc;
using OutboxPattern.Database.Contracts;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] AccountDto accountDto, CancellationToken ct)
        {
            using (var transaction = await _unitOfWork.BeginTransactionAsync())
            {
                try
                {
                    _accountRepository.AddAccount(new Account(accountDto.Name, accountDto.LastName, accountDto.PhoneNumber));
                    await _unitOfWork.SaveChangesAsync(ct);

                    await transaction.CommitAsync(ct);

                    return Ok();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    return BadRequest(ex.Message);
                }
            }
        }
    }

    public record AccountDto(string Name, string LastName, string PhoneNumber);
}
