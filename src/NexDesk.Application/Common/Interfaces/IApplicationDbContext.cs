namespace NexDesk.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using NexDesk.Domain.Identity.Entities;
using NexDesk.Domain.Organization.Entities;
using NexDesk.Domain.HumanResources.Entities;

/// <summary>
/// Abstraction for the application database context.
/// Users and Roles are provided by IdentityDbContext and don't need to be redeclared here.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    // Organization
    DbSet<Currency> Currencies { get; }
    DbSet<Company> Companies { get; }
    DbSet<Branch> Branches { get; }
    DbSet<Department> Departments { get; }
    DbSet<Position> Positions { get; }

    // Human Resources
    DbSet<Employee> Employees { get; }
    DbSet<LeaveTypeConfig> LeaveTypeConfigs { get; }
    DbSet<LeaveBalance> LeaveBalances { get; }
    DbSet<LeaveRequest> LeaveRequests { get; }
    // CRM
    DbSet<NexDesk.Domain.Crm.Entities.Customer> Customers { get; }
    DbSet<NexDesk.Domain.Crm.Entities.CustomerContact> CustomerContacts { get; }
    DbSet<NexDesk.Domain.Crm.Entities.CustomerAddress> CustomerAddresses { get; }
    DbSet<NexDesk.Domain.Crm.Entities.CustomerInteraction> CustomerInteractions { get; }

    // Catalog
    DbSet<NexDesk.Domain.Catalog.Entities.ProductCategory> ProductCategories { get; }
    DbSet<NexDesk.Domain.Catalog.Entities.UnitOfMeasure> UnitsOfMeasure { get; }
    DbSet<NexDesk.Domain.Catalog.Entities.Product> Products { get; }
    DbSet<NexDesk.Domain.Catalog.Entities.ProductVariant> ProductVariants { get; }
    DbSet<NexDesk.Domain.Catalog.Entities.PriceList> PriceLists { get; }
    DbSet<NexDesk.Domain.Catalog.Entities.PriceListItem> PriceListItems { get; }

    // Inventory
    DbSet<NexDesk.Domain.Inventory.Entities.Warehouse> Warehouses { get; }
    DbSet<NexDesk.Domain.Inventory.Entities.WarehouseLocation> WarehouseLocations { get; }
    DbSet<NexDesk.Domain.Inventory.Entities.InventoryItem> InventoryItems { get; }
    DbSet<NexDesk.Domain.Inventory.Entities.InventoryTransaction> InventoryTransactions { get; }
    DbSet<NexDesk.Domain.Inventory.Entities.StockAdjustment> StockAdjustments { get; }
    DbSet<NexDesk.Domain.Inventory.Entities.StockTransfer> StockTransfers { get; }

    // Procurement
    DbSet<NexDesk.Domain.Procurement.Entities.Supplier> Suppliers { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.PurchaseRequest> PurchaseRequests { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.PurchaseRequestItem> PurchaseRequestItems { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.PurchaseOrder> PurchaseOrders { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.PurchaseOrderItem> PurchaseOrderItems { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.GoodsReceipt> GoodsReceipts { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.GoodsReceiptItem> GoodsReceiptItems { get; }
    DbSet<NexDesk.Domain.Procurement.Entities.SupplierInvoice> SupplierInvoices { get; }

    // Sales
    DbSet<NexDesk.Domain.Sales.Entities.Quotation> Quotations { get; }
    DbSet<NexDesk.Domain.Sales.Entities.QuotationItem> QuotationItems { get; }
    DbSet<NexDesk.Domain.Sales.Entities.SalesOrder> SalesOrders { get; }
    DbSet<NexDesk.Domain.Sales.Entities.SalesOrderItem> SalesOrderItems { get; }
    DbSet<NexDesk.Domain.Sales.Entities.CustomerInvoice> CustomerInvoices { get; }
    DbSet<NexDesk.Domain.Sales.Entities.Payment> Payments { get; }
    DbSet<NexDesk.Domain.Sales.Entities.Shipment> Shipments { get; }

    // Finance
    DbSet<NexDesk.Domain.Finance.Entities.Account> Accounts { get; }
    DbSet<NexDesk.Domain.Finance.Entities.JournalEntry> JournalEntries { get; }
    DbSet<NexDesk.Domain.Finance.Entities.JournalEntryLine> JournalEntryLines { get; }
    DbSet<NexDesk.Domain.Finance.Entities.Receivable> Receivables { get; }
    DbSet<NexDesk.Domain.Finance.Entities.Payable> Payables { get; }
    DbSet<NexDesk.Domain.Finance.Entities.Expense> Expenses { get; }
    DbSet<NexDesk.Domain.Finance.Entities.Revenue> Revenues { get; }
    // Assets
    DbSet<NexDesk.Domain.Assets.Entities.AssetCategory> AssetCategories { get; }
    DbSet<NexDesk.Domain.Assets.Entities.Asset> Assets { get; }
    DbSet<NexDesk.Domain.Assets.Entities.AssetAssignment> AssetAssignments { get; }
    DbSet<NexDesk.Domain.Assets.Entities.AssetMaintenance> AssetMaintenances { get; }
    DbSet<NexDesk.Domain.Assets.Entities.AssetTransfer> AssetTransfers { get; }
    DbSet<NexDesk.Domain.Assets.Entities.AssetWarranty> AssetWarranties { get; }

    // Helpdesk
    DbSet<NexDesk.Domain.Helpdesk.Entities.Ticket> Tickets { get; }
    DbSet<NexDesk.Domain.Helpdesk.Entities.TicketComment> TicketComments { get; }
    DbSet<NexDesk.Domain.Helpdesk.Entities.TicketHistory> TicketHistories { get; }
    DbSet<NexDesk.Domain.Helpdesk.Entities.KnowledgeArticle> KnowledgeArticles { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
