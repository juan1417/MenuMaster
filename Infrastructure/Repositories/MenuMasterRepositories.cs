using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class UserRepository(
    MenuMasterDbContext dbContext,
    IPasswordHasher<Users> passwordHasher) : IUser
{
    public async Task<Users?> validateCredentialsAsync(string username, string password, CancellationToken ct = default)
    {
        var user = await dbContext.Users
            .FromSqlInterpolated($"SELECT * FROM fn_get_user_by_username({username})")
            .FirstOrDefaultAsync(candidate => candidate.IsActive, ct);

        if (user is null)
            return null;

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            await dbContext.SaveChangesAsync(ct);
        }

        return user;
    }

    public async Task<Users> getByIdAsync(Guid id, CancellationToken ct = default) =>
        await dbContext.Users
            .FromSqlInterpolated($"SELECT * FROM fn_get_user_by_id({id})")
            .FirstOrDefaultAsync(ct)
        ?? throw new KeyNotFoundException($"User '{id}' was not found.");

    public Task<UserTypes?> getUserType(string username, CancellationToken ct = default) =>
        dbContext.UserTypes
            .FromSqlInterpolated($"SELECT * FROM fn_get_user_type_by_username({username})")
            .FirstOrDefaultAsync(ct);

    public Task<Contacts?> getContacts(string username, CancellationToken ct = default) =>
        dbContext.Contacts
            .FromSqlInterpolated($"SELECT * FROM fn_get_contact_by_username({username})")
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<Users>> GetAllStaffAsync(CancellationToken ct = default) =>
        await dbContext.Users
            .FromSqlInterpolated($"SELECT * FROM fn_get_all_staff()")
            .ToListAsync(ct);

    public async Task addUser(Users user, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (user.Id == Guid.Empty)
            user.Id = Guid.NewGuid();

        await dbContext.Database.ExecuteSqlInterpolatedAsync($"CALL sp_create_user({user.Id}, {user.UserTypeId}, {user.ContactId}, {user.Name}, {user.Img}, {user.UserName}, {user.PasswordHash}, {user.IsActive}, {user.CreatedAt})", ct);
    }

    public void Update(Users user)
    {
        ArgumentNullException.ThrowIfNull(user);
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_update_user({user.Id}, {user.UserTypeId}, {user.ContactId}, {user.Name}, {user.Img}, {user.UserName}, {user.PasswordHash}, {user.IsActive}, {user.CreatedAt})");
    }
}

public sealed class MenuRepository(MenuMasterDbContext dbContext) : IMenu
{
    public Task<Menu?> getMenus() =>
        dbContext.Menu
            .FromSqlInterpolated($"SELECT * FROM fn_get_available_menu()")
            .OrderBy(menu => menu.Name)
            .FirstOrDefaultAsync();

    public Task<MenuTypes?> getTypeMenus() =>
        dbContext.MenuTypes
            .FromSqlInterpolated($"SELECT * FROM fn_get_menu_types()")
            .OrderBy(type => type.DisplayOrder)
            .FirstOrDefaultAsync();

    public void updateType(MenuTypes type)
    {
        ArgumentNullException.ThrowIfNull(type);
        if (type.Id == Guid.Empty)
            throw new ArgumentException("Menu type ID is required.", nameof(type));

        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_update_menu_type({type.Id}, {type.Name}, {type.DisplayOrder})");
    }

    public void update(Menu menu)
    {
        ArgumentNullException.ThrowIfNull(menu);
        if (menu.Id == Guid.Empty)
            throw new ArgumentException("Menu ID is required.", nameof(menu));

        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_update_menu({menu.Id}, {menu.MenuTypeId}, {menu.Name}, {menu.Img}, {menu.Description}, {menu.Price}, {menu.IsAvaliable})");
    }
}

public sealed class InventaryRepository(MenuMasterDbContext dbContext) : IInventary
{
    public Task<Inventary?> getInventaryAsync() =>
        dbContext.Inventary
            .FromSqlInterpolated($"SELECT * FROM fn_get_active_inventory()")
            .OrderBy(item => item.Name)
            .FirstOrDefaultAsync();

    public async Task<Inventary?> updateInventaryAsync(Inventary inventary)
    {
        ArgumentNullException.ThrowIfNull(inventary);
        var existing = await dbContext.Inventary
            .FromSqlInterpolated($"SELECT * FROM fn_get_inventory_by_id({inventary.Id})")
            .FirstOrDefaultAsync();
        if (existing is null)
            return null;

        await dbContext.Database.ExecuteSqlInterpolatedAsync($"CALL sp_update_inventory({inventary.Id}, {inventary.Name}, {inventary.Description}, {inventary.UnitMeasure}, {inventary.Stock}, {inventary.MminStock}, {inventary.IsActivate}, {inventary.UpdatedAt})");
        return inventary;
    }

    public Task<Inventary?> getInventaryByName(string name) =>
        dbContext.Inventary
            .FromSqlInterpolated($"SELECT * FROM fn_get_inventory_by_name({name})")
            .FirstOrDefaultAsync();
}

public sealed class OrderRepository(MenuMasterDbContext dbContext) : IOrder
{
    public Task<Orders?> GetOrderStatus(string status, CancellationToken ct = default) =>
        dbContext.Orders
            .FromSqlInterpolated($"SELECT * FROM fn_get_order_by_status({status})")
            .FirstOrDefaultAsync(ct);

    public async Task<OrderDetails?> GetOrderDetails(string orderId, CancellationToken ct = default)
    {
        if (!Guid.TryParse(orderId, out var parsedOrderId))
            throw new ArgumentException("Order ID must be a valid UUID.", nameof(orderId));

        return await dbContext.OrderDetails
            .FromSqlInterpolated($"SELECT * FROM fn_get_order_details({parsedOrderId})")
            .FirstOrDefaultAsync(ct);
    }

    public void add(Orders orders, OrderDetails orderDetails, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(orderDetails);
        ct.ThrowIfCancellationRequested();

        if (orders.Id == Guid.Empty)
            orders.Id = Guid.NewGuid();
        if (orderDetails.Id == Guid.Empty)
            orderDetails.Id = Guid.NewGuid();

        orderDetails.OrderId = orders.Id;
        using var transaction = dbContext.Database.BeginTransaction();
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_create_order({orders.Id}, {orders.TableID}, {orders.WaiterID}, {orders.Status}, {orders.TimeSpan})");
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_add_order_detail({orderDetails.Id}, {orders.Id}, {orderDetails.MenuId}, {orderDetails.Quantity}, {orderDetails.UnitPrice}, {orderDetails.Notes}, {orderDetails.KitchenStatus})");
        transaction.Commit();
    }

    public void delete(Orders orders, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ct.ThrowIfCancellationRequested();
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_delete_order({orders.Id})");
    }

    public void update(Orders orders, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ct.ThrowIfCancellationRequested();
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_update_order({orders.Id}, {orders.TableID}, {orders.WaiterID}, {orders.Status}, {orders.TimeSpan})");
    }
}

public sealed class TableRepository(MenuMasterDbContext dbContext) : ITable
{
    public Task<Tables?> GetTablesAsync() =>
        dbContext.Tables
            .FromSqlInterpolated($"SELECT * FROM fn_get_tables()")
            .OrderBy(table => table.Number)
            .FirstOrDefaultAsync();

    public async Task<Tables?> GetTable(Tables table, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        return await dbContext.Tables
            .FromSqlInterpolated($"SELECT * FROM fn_get_table_by_id({table.Id})")
            .FirstOrDefaultAsync(ct);
    }

    public void add(Tables table, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        ct.ThrowIfCancellationRequested();
        if (table.Id == Guid.Empty)
            table.Id = Guid.NewGuid();

        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_create_table({table.Id}, {table.Number}, {table.Capacity}, {table.Status})");
    }

    public void delete(Tables table, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        ct.ThrowIfCancellationRequested();
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_delete_table({table.Id})");
    }
}

public sealed class BillRepository(MenuMasterDbContext dbContext) : IBill
{
    public async Task<Bills?> getBillBy(Guid id, CancellationToken ct = default)
    {
        var invoice = await dbContext.Invoices
            .FromSqlInterpolated($"SELECT * FROM vw_invoices WHERE bill_id = {id}")
            .FirstOrDefaultAsync(ct);

        return invoice is null
            ? null
            : new Bills
            {
                Id = invoice.BillId,
                OrderIde = invoice.OrderId,
                CashierId = invoice.CashierId,
                Subtotal = invoice.Subtotal,
                Tax = invoice.Tax,
                Tip = invoice.Tip,
                Total = invoice.Total,
                PaymentMethod = invoice.PaymentMethod,
                PaidAt = invoice.PaidAt
            };
    }

    public async Task<IReadOnlyList<Bills>> getPayments(CancellationToken ct = default)
    {
        var payments = await dbContext.Payments
            .FromSqlInterpolated($"SELECT * FROM vw_payments")
            .OrderByDescending(payment => payment.PaidAt)
            .ToListAsync(ct);

        return payments.Select(payment => new Bills
        {
            Id = payment.BillId,
            OrderIde = payment.OrderId,
            CashierId = payment.CashierId,
            Total = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaidAt = payment.PaidAt
        }).ToArray();
    }

    public void generateBill(Bills bills, BillDetails details)
    {
        ArgumentNullException.ThrowIfNull(bills);
        ArgumentNullException.ThrowIfNull(details);

        if (bills.Id == Guid.Empty)
            bills.Id = Guid.NewGuid();
        if (details.Id == Guid.Empty)
            details.Id = Guid.NewGuid();

        details.BillId = bills.Id;
        using var transaction = dbContext.Database.BeginTransaction();
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_create_bill({bills.Id}, {bills.OrderIde}, {bills.CashierId}, {bills.Subtotal}, {bills.Tax}, {bills.Tip}, {bills.PaymentMethod}, {bills.PaidAt})");
        dbContext.Database.ExecuteSqlInterpolated($"CALL sp_add_bill_detail({details.Id}, {bills.Id}, {details.MenuId}, {details.Quantity}, {details.UnitPrice})");
        transaction.Commit();
    }
}
