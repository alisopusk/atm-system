using System.Collections.Generic;

namespace Presentation.Dto;

public record TransactionHistoryResponseDto(IEnumerable<TransactionDto> Transactions);