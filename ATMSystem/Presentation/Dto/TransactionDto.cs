namespace Presentation.Dto;

public record TransactionDto(string TransactionType, long AccountNumber, decimal Amount);