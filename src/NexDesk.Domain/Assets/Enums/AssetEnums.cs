namespace NexDesk.Domain.Assets.Enums;

public enum AssetStatus
{
    Procured = 1,
    InStock = 2,
    Assigned = 3,
    Maintenance = 4,
    Disposed = 5
}

public enum MaintenanceStatus
{
    Scheduled = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public enum WarrantyStatus
{
    Active = 1,
    Expired = 2,
    Voided = 3
}

public enum AssetTransferStatus
{
    Pending = 1,
    Approved = 2,
    Completed = 3,
    Rejected = 4
}
