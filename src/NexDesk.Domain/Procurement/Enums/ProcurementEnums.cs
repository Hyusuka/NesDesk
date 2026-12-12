namespace NexDesk.Domain.Procurement.Enums;

public enum PurchaseRequestStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4,
    Cancelled = 5
}

public enum PurchaseOrderStatus
{
    Draft = 1,
    Sent = 2,
    PartiallyReceived = 3,
    FullyReceived = 4,
    Cancelled = 5
}

public enum GoodsReceiptStatus
{
    Draft = 1,
    Completed = 2
}
