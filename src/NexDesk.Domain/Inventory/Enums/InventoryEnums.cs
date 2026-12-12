namespace NexDesk.Domain.Inventory.Enums;

public enum TransactionType
{
    Receipt = 1,
    Issue = 2,
    TransferIn = 3,
    TransferOut = 4,
    Adjustment = 5,
    Return = 6
}

public enum AdjustmentReason
{
    CycleCount = 1,
    Damage = 2,
    Loss = 3,
    Expired = 4,
    Found = 5,
    Other = 99
}
