using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.ResultType;
using Microsoft.AspNetCore.Mvc;
using Presentation.Dto;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountDto accountDto)
    {
        AccountServiceResult result = await _accountService.CreateAccount(accountDto.AccountNumber, accountDto.PinCode, accountDto.Balance);

        if (result is AccountServiceResult.SuccessCreate)
        {
            return Ok();
        }

        return BadRequest();
    }

    [HttpGet("get-balance/{accountNumber}")]
    public async Task<IActionResult> GetAccountBalance(long accountNumber)
    {
        AccountServiceResult result = await _accountService.GetBalance(accountNumber);

        if (result is AccountServiceResult.SuccessGetBalance success)
        {
            var response = new BalanceResponseDto(success.Balance);
            return Ok(response);
        }

        return NotFound();
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> WithdrawAccount([FromBody] AccountOperationDto accountOperationDto)
    {
        AccountServiceResult result = await _accountService.Withdraw(accountOperationDto.AccountNumber, accountOperationDto.Amount);

        if (result is AccountServiceResult.SuccessWithdraw)
        {
            return Ok();
        }

        if (result is AccountServiceResult.InsufficientFunds)
        {
            return BadRequest();
        }

        return NotFound();
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> DepositAccount([FromBody] AccountOperationDto accountOperationDto)
    {
        AccountServiceResult result = await _accountService.Deposit(accountOperationDto.AccountNumber, accountOperationDto.Amount);

        if (result is AccountServiceResult.SuccessDeposit)
        {
            return Ok();
        }

        return NotFound();
    }

    [HttpGet("history/{accountNumber}")]
    public async Task<IActionResult> GetAccountHistory(long accountNumber)
    {
        AccountServiceResult result = await _accountService.GetTransactionsHistory(accountNumber);

        if (result is AccountServiceResult.SuccessTransactionHistory success)
        {
            IEnumerable<TransactionDto> transactionsDtos = success.Transactions.Select(a => new TransactionDto(a.TransactionType.ToString(), a.AccountNumber.Value, a.Amount.Value));
            var response = new TransactionHistoryResponseDto(transactionsDtos);
            return Ok(response);
        }

        return NotFound();
    }
}