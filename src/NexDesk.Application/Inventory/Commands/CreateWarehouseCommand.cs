namespace NexDesk.Application.Inventory.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Inventory.Entities;
using NexDesk.Domain.Common;

public record CreateWarehouseCommand : IRequest<Result<Guid>>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
}

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateWarehouseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<Guid>(new Error("Warehouse.Validation", "Warehouse name is required."));
        }
        
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<Guid>(new Error("Warehouse.Validation", "Warehouse code is required."));
        }

        var warehouse = new Warehouse
        {
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            Address = request.Address,
            IsActive = true
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(warehouse.Id);
    }
}
