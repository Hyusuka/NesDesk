namespace NexDesk.Application.Organization.Models;

public record CompanyDto(
    Guid Id,
    string Name,
    string RegistrationNumber,
    string TaxNumber,
    string Address,
    Guid? DefaultCurrencyId,
    string? DefaultCurrencyCode,
    DateTime CreatedAt);

public record BranchDto(
    Guid Id,
    string Code,
    string Name,
    string Address,
    Guid CompanyId,
    string CompanyName,
    DateTime CreatedAt);

public record DepartmentDto(
    Guid Id,
    string Code,
    string Name,
    Guid BranchId,
    string BranchName,
    Guid? ParentDepartmentId,
    string? ParentDepartmentName,
    DateTime CreatedAt);

public record PositionDto(
    Guid Id,
    string Code,
    string Title,
    bool IsManagerial,
    Guid DepartmentId,
    string DepartmentName,
    DateTime CreatedAt);

public record CurrencyDto(
    Guid Id,
    string Code,
    string Name,
    string Symbol);
