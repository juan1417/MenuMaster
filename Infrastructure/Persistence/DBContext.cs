using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class MenuMasterDbContext(DbContextOptions<MenuMasterDbContext> options) : DbContext(options)
{
    public DbSet<BillDetails> BillDetails => Set<BillDetails>();
    public DbSet<Bills> Bills => Set<Bills>();
    public DbSet<Contacts> Contacts => Set<Contacts>();
    public DbSet<Inventary> Inventary => Set<Inventary>();
    public DbSet<Menu> Menu => Set<Menu>();
    public DbSet<MenuIngredients> MenuIngredients => Set<MenuIngredients>();
    public DbSet<MenuTypes> MenuTypes => Set<MenuTypes>();
    public DbSet<InvoiceViewRow> Invoices => Set<InvoiceViewRow>();
    public DbSet<PaymentViewRow> Payments => Set<PaymentViewRow>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();
    public DbSet<Orders> Orders => Set<Orders>();
    public DbSet<Tables> Tables => Set<Tables>();
    public DbSet<UserTypes> UserTypes => Set<UserTypes>();
    public DbSet<Users> Users => Set<Users>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InvoiceViewRow>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_invoices");
            entity.Property(row => row.BillId).HasColumnName("bill_id");
            entity.Property(row => row.OrderId).HasColumnName("order_id");
            entity.Property(row => row.CashierId).HasColumnName("cashier_id");
            entity.Property(row => row.CashierName).HasColumnName("cashier_name");
            entity.Property(row => row.PaymentMethod).HasColumnName("payment_method");
            entity.Property(row => row.PaidAt).HasColumnName("paid_at").HasColumnType("interval");
            entity.Property(row => row.Items).HasColumnName("items").HasColumnType("jsonb");
        });

        modelBuilder.Entity<PaymentViewRow>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_payments");
            entity.Property(row => row.PaymentId).HasColumnName("payment_id");
            entity.Property(row => row.BillId).HasColumnName("bill_id");
            entity.Property(row => row.OrderId).HasColumnName("order_id");
            entity.Property(row => row.CashierId).HasColumnName("cashier_id");
            entity.Property(row => row.CashierName).HasColumnName("cashier_name");
            entity.Property(row => row.PaymentMethod).HasColumnName("payment_method");
            entity.Property(row => row.PaidAt).HasColumnName("paid_at").HasColumnType("interval");
            entity.Property(row => row.Amount).HasColumnName("amount");
        });

        modelBuilder.Entity<BillDetails>(entity =>
        {
            entity.ToTable("BillDetails");
            entity.HasKey(detail => detail.Id);
            entity.Property(detail => detail.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasOne<Bills>().WithMany().HasForeignKey(detail => detail.BillId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Menu>().WithMany().HasForeignKey(detail => detail.MenuId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bills>(entity =>
        {
            entity.ToTable("Bills");
            entity.HasKey(bill => bill.Id);
            entity.Property(bill => bill.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(bill => bill.PaidAt).HasColumnType("interval");
            entity.HasOne<Orders>().WithMany().HasForeignKey(bill => bill.OrderIde).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Users>().WithMany().HasForeignKey(bill => bill.CashierId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Contacts>(entity =>
        {
            entity.ToTable("Contacts");
            entity.HasKey(contact => contact.Id);
            entity.Property(contact => contact.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<Inventary>(entity =>
        {
            entity.ToTable("Inventary");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(item => item.UpdatedAt).HasColumnType("interval");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.ToTable("Menu");
            entity.HasKey(menu => menu.Id);
            entity.Property(menu => menu.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasOne<MenuTypes>().WithMany().HasForeignKey(menu => menu.MenuTypeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MenuIngredients>(entity =>
        {
            entity.ToTable("MenuIngredients");
            entity.HasKey(ingredient => ingredient.Id);
            entity.Property(ingredient => ingredient.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasOne<Menu>().WithMany().HasForeignKey(ingredient => ingredient.MenuId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Inventary>().WithMany().HasForeignKey(ingredient => ingredient.InventaryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MenuTypes>(entity =>
        {
            entity.ToTable("MenuTypes");
            entity.HasKey(type => type.Id);
            entity.Property(type => type.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<OrderDetails>(entity =>
        {
            entity.ToTable("OrderDetails");
            entity.HasKey(detail => detail.Id);
            entity.Property(detail => detail.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasOne<Orders>().WithMany().HasForeignKey(detail => detail.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Menu>().WithMany().HasForeignKey(detail => detail.MenuId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Orders>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(order => order.TimeSpan).HasColumnType("interval");
            entity.HasOne<Tables>().WithMany().HasForeignKey(order => order.TableID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Users>().WithMany().HasForeignKey(order => order.WaiterID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tables>(entity =>
        {
            entity.ToTable("Tables");
            entity.HasKey(table => table.Id);
            entity.Property(table => table.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<UserTypes>(entity =>
        {
            entity.ToTable("UserTypes");
            entity.HasKey(type => type.Id);
            entity.Property(type => type.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<Users>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(user => user.CreatedAt).HasColumnType("interval");
            entity.HasOne<UserTypes>().WithMany().HasForeignKey(user => user.UserTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contacts>().WithMany().HasForeignKey(user => user.ContactId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}