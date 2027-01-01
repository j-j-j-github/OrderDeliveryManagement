using Microsoft.EntityFrameworkCore;
using OrderDelivery.API.Entities;

namespace OrderDelivery.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<DeliveryStatusHistory> DeliveryStatusHistories => Set<DeliveryStatusHistory>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureRole(modelBuilder);
        ConfigureUser(modelBuilder);
        ConfigureProduct(modelBuilder);
        ConfigureOrder(modelBuilder);
        ConfigureOrderItem(modelBuilder);
        ConfigureOrderStatusHistory(modelBuilder);
        ConfigureDelivery(modelBuilder);
        ConfigureDeliveryStatusHistory(modelBuilder);
        ConfigureBill(modelBuilder);
        ConfigurePayment(modelBuilder);
    }

    private static void ConfigureRole(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");

            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(r => r.Name)
                .HasColumnName("name")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(r => r.Description)
                .HasColumnName("description")
                .HasMaxLength(150);

            entity.HasIndex(r => r.Name)
                .IsUnique()
                .HasDatabaseName("ux_roles_name");

            entity.HasData(
                new Role
                {
                    Id = 1,
                    Name = "Customer",
                    Description = "Places orders, tracks deliveries, and verifies delivery completion with a PIN."
                },
                new Role
                {
                    Id = 2,
                    Name = "Admin",
                    Description = "Processes orders, manages products, assigns delivery personnel, and monitors billing and payments."
                },
                new Role
                {
                    Id = 3,
                    Name = "DeliveryPersonnel",
                    Description = "Handles assigned deliveries, updates delivery status, and completes delivery with PIN verification."
                }
            );
        });
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(u => u.RoleId)
                .HasColumnName("role_id")
                .IsRequired();

            entity.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(u => u.Phone)
                .HasColumnName("phone")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(u => u.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValueSql("TRUE")
                .HasSentinel(true)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(u => u.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("ux_users_email");

            entity.HasIndex(u => u.RoleId)
                .HasDatabaseName("ix_users_role_id");

            entity.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", t =>
            {
                t.HasCheckConstraint("ck_products_unit_price_non_negative", "unit_price >= 0");
            });

            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasColumnName("description");

            entity.Property(p => p.UnitPrice)
                .HasColumnName("unit_price")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.Property(p => p.IsAvailable)
                .HasColumnName("is_available")
                .HasDefaultValueSql("TRUE")
                .HasSentinel(true)
                .IsRequired();

            entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(p => p.IsAvailable)
                .HasDatabaseName("ix_products_is_available");
        });
    }

    private static void ConfigureOrder(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders", t =>
            {
                t.HasCheckConstraint("ck_orders_total_amount_non_negative", "total_amount >= 0");
                t.HasCheckConstraint(
                    "ck_orders_status",
                    "status IN ('Pending', 'Confirmed', 'Processing', 'ReadyForDelivery', 'OutForDelivery', 'Delivered', 'Cancelled')");
            });

            entity.HasKey(o => o.Id);
            entity.Property(o => o.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(o => o.OrderNumber)
                .HasColumnName("order_number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(o => o.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            entity.Property(o => o.Status)
                .HasColumnName("status")
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pending'")
                .IsRequired();

            entity.Property(o => o.DeliveryAddress)
                .HasColumnName("delivery_address")
                .IsRequired();

            entity.Property(o => o.Notes)
                .HasColumnName("notes");

            entity.Property(o => o.TotalAmount)
                .HasColumnName("total_amount")
                .HasColumnType("numeric(12,2)")
                .HasDefaultValueSql("0.00")
                .IsRequired();

            entity.Property(o => o.PlacedAt)
                .HasColumnName("placed_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(o => o.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(o => o.OrderNumber)
                .IsUnique()
                .HasDatabaseName("ux_orders_order_number");

            entity.HasIndex(o => o.CustomerId)
                .HasDatabaseName("ix_orders_customer_id");

            entity.HasIndex(o => o.Status)
                .HasDatabaseName("ix_orders_status");

            entity.HasIndex(o => o.PlacedAt)
                .HasDatabaseName("ix_orders_placed_at");

            entity.HasOne(o => o.Customer)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureOrderItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items", t =>
            {
                t.HasCheckConstraint("ck_order_items_unit_price_non_negative", "unit_price_snapshot >= 0");
                t.HasCheckConstraint("ck_order_items_quantity_positive", "quantity > 0");
                t.HasCheckConstraint("ck_order_items_line_total_non_negative", "line_total >= 0");
                t.HasCheckConstraint("ck_order_items_line_total_matches", "line_total = unit_price_snapshot * quantity");
            });

            entity.HasKey(oi => oi.Id);
            entity.Property(oi => oi.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(oi => oi.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(oi => oi.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(oi => oi.ProductNameSnapshot)
                .HasColumnName("product_name_snapshot")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(oi => oi.UnitPriceSnapshot)
                .HasColumnName("unit_price_snapshot")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.Property(oi => oi.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            entity.Property(oi => oi.LineTotal)
                .HasColumnName("line_total")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.HasIndex(oi => new { oi.OrderId, oi.ProductId })
                .IsUnique()
                .HasDatabaseName("ux_order_items_order_id_product_id");

            entity.HasIndex(oi => oi.OrderId)
                .HasDatabaseName("ix_order_items_order_id");

            entity.HasIndex(oi => oi.ProductId)
                .HasDatabaseName("ix_order_items_product_id");

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureOrderStatusHistory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.ToTable("order_status_history", t =>
            {
                t.HasCheckConstraint(
                    "ck_order_status_history_new_status",
                    "new_status IN ('Pending', 'Confirmed', 'Processing', 'ReadyForDelivery', 'OutForDelivery', 'Delivered', 'Cancelled')");
                t.HasCheckConstraint(
                    "ck_order_status_history_old_status",
                    "old_status IS NULL OR old_status IN ('Pending', 'Confirmed', 'Processing', 'ReadyForDelivery', 'OutForDelivery', 'Delivered', 'Cancelled')");
            });

            entity.HasKey(h => h.Id);
            entity.Property(h => h.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(h => h.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(h => h.ChangedByUserId)
                .HasColumnName("changed_by_user_id")
                .IsRequired();

            entity.Property(h => h.OldStatus)
                .HasColumnName("old_status")
                .HasMaxLength(30);

            entity.Property(h => h.NewStatus)
                .HasColumnName("new_status")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(h => h.Remarks)
                .HasColumnName("remarks");

            entity.Property(h => h.ChangedAt)
                .HasColumnName("changed_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(h => new { h.OrderId, h.ChangedAt })
                .HasDatabaseName("ix_order_status_history_order_id_changed_at");

            entity.HasOne(h => h.Order)
                .WithMany(o => o.StatusHistory)
                .HasForeignKey(h => h.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.ChangedByUser)
                .WithMany(u => u.OrderStatusChanges)
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureDelivery(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.ToTable("deliveries", t =>
            {
                t.HasCheckConstraint(
                    "ck_deliveries_status",
                    "status IN ('Unassigned', 'Assigned', 'PickedUp', 'OutForDelivery', 'Delivered', 'Failed', 'Cancelled')");
                t.HasCheckConstraint("ck_deliveries_pin_failed_attempts_non_negative", "pin_failed_attempts >= 0");
            });

            entity.HasKey(d => d.Id);
            entity.Property(d => d.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(d => d.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(d => d.DeliveryPersonId)
                .HasColumnName("delivery_person_id");

            entity.Property(d => d.AssignedByAdminId)
                .HasColumnName("assigned_by_admin_id");

            entity.Property(d => d.Status)
                .HasColumnName("status")
                .HasMaxLength(30)
                .HasDefaultValueSql("'Unassigned'")
                .IsRequired();

            entity.Property(d => d.DeliveryPinHash)
                .HasColumnName("delivery_pin_hash")
                .HasMaxLength(255);

            entity.Property(d => d.PinExpiresAt)
                .HasColumnName("pin_expires_at")
                .HasColumnType("timestamptz");

            entity.Property(d => d.PinFailedAttempts)
                .HasColumnName("pin_failed_attempts")
                .HasDefaultValueSql("0")
                .IsRequired();

            entity.Property(d => d.PinVerifiedAt)
                .HasColumnName("pin_verified_at")
                .HasColumnType("timestamptz");

            entity.Property(d => d.AssignedAt)
                .HasColumnName("assigned_at")
                .HasColumnType("timestamptz");

            entity.Property(d => d.DeliveredAt)
                .HasColumnName("delivered_at")
                .HasColumnType("timestamptz");

            entity.Property(d => d.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(d => d.OrderId)
                .IsUnique()
                .HasDatabaseName("ux_deliveries_order_id");

            entity.HasIndex(d => d.DeliveryPersonId)
                .HasDatabaseName("ix_deliveries_delivery_person_id");

            entity.HasIndex(d => d.Status)
                .HasDatabaseName("ix_deliveries_status");

            entity.HasOne(d => d.Order)
                .WithOne(o => o.Delivery)
                .HasForeignKey<Delivery>(d => d.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.DeliveryPerson)
                .WithMany(u => u.AssignedDeliveries)
                .HasForeignKey(d => d.DeliveryPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.AssignedByAdmin)
                .WithMany(u => u.DeliveriesAssignedByAdmin)
                .HasForeignKey(d => d.AssignedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureDeliveryStatusHistory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeliveryStatusHistory>(entity =>
        {
            entity.ToTable("delivery_status_history", t =>
            {
                t.HasCheckConstraint(
                    "ck_delivery_status_history_new_status",
                    "new_status IN ('Unassigned', 'Assigned', 'PickedUp', 'OutForDelivery', 'Delivered', 'Failed', 'Cancelled')");
                t.HasCheckConstraint(
                    "ck_delivery_status_history_old_status",
                    "old_status IS NULL OR old_status IN ('Unassigned', 'Assigned', 'PickedUp', 'OutForDelivery', 'Delivered', 'Failed', 'Cancelled')");
            });

            entity.HasKey(h => h.Id);
            entity.Property(h => h.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(h => h.DeliveryId)
                .HasColumnName("delivery_id")
                .IsRequired();

            entity.Property(h => h.ChangedByUserId)
                .HasColumnName("changed_by_user_id")
                .IsRequired();

            entity.Property(h => h.OldStatus)
                .HasColumnName("old_status")
                .HasMaxLength(30);

            entity.Property(h => h.NewStatus)
                .HasColumnName("new_status")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(h => h.Remarks)
                .HasColumnName("remarks");

            entity.Property(h => h.ChangedAt)
                .HasColumnName("changed_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(h => new { h.DeliveryId, h.ChangedAt })
                .HasDatabaseName("ix_delivery_status_history_delivery_id_changed_at");

            entity.HasOne(h => h.Delivery)
                .WithMany(d => d.StatusHistory)
                .HasForeignKey(h => h.DeliveryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.ChangedByUser)
                .WithMany(u => u.DeliveryStatusChanges)
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureBill(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bill>(entity =>
        {
            entity.ToTable("bills", t =>
            {
                t.HasCheckConstraint("ck_bills_subtotal_non_negative", "subtotal >= 0");
                t.HasCheckConstraint("ck_bills_tax_amount_non_negative", "tax_amount >= 0");
                t.HasCheckConstraint("ck_bills_delivery_fee_non_negative", "delivery_fee >= 0");
                t.HasCheckConstraint("ck_bills_total_amount_non_negative", "total_amount >= 0");
                t.HasCheckConstraint("ck_bills_total_matches", "total_amount = subtotal + tax_amount + delivery_fee");
                t.HasCheckConstraint(
                    "ck_bills_status",
                    "status IN ('Unpaid', 'PartiallyPaid', 'Paid', 'Void')");
            });

            entity.HasKey(b => b.Id);
            entity.Property(b => b.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(b => b.BillNumber)
                .HasColumnName("bill_number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(b => b.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(b => b.Subtotal)
                .HasColumnName("subtotal")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.Property(b => b.TaxAmount)
                .HasColumnName("tax_amount")
                .HasColumnType("numeric(12,2)")
                .HasDefaultValueSql("0.00")
                .IsRequired();

            entity.Property(b => b.DeliveryFee)
                .HasColumnName("delivery_fee")
                .HasColumnType("numeric(12,2)")
                .HasDefaultValueSql("0.00")
                .IsRequired();

            entity.Property(b => b.TotalAmount)
                .HasColumnName("total_amount")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.Property(b => b.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValueSql("'Unpaid'")
                .IsRequired();

            entity.Property(b => b.IssuedAt)
                .HasColumnName("issued_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(b => b.BillNumber)
                .IsUnique()
                .HasDatabaseName("ux_bills_bill_number");

            entity.HasIndex(b => b.OrderId)
                .IsUnique()
                .HasDatabaseName("ux_bills_order_id");

            entity.HasIndex(b => b.Status)
                .HasDatabaseName("ix_bills_status");

            entity.HasOne(b => b.Order)
                .WithOne(o => o.Bill)
                .HasForeignKey<Bill>(b => b.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurePayment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("payments", t =>
            {
                t.HasCheckConstraint("ck_payments_amount_positive", "amount > 0");
                t.HasCheckConstraint(
                    "ck_payments_method",
                    "payment_method IN ('Cash', 'Card', 'UPI', 'BankTransfer')");
                t.HasCheckConstraint(
                    "ck_payments_status",
                    "status IN ('Pending', 'Recorded', 'Confirmed', 'Failed', 'Refunded')");
            });

            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(p => p.BillId)
                .HasColumnName("bill_id")
                .IsRequired();

            entity.Property(p => p.RecordedByUserId)
                .HasColumnName("recorded_by_user_id");

            entity.Property(p => p.Amount)
                .HasColumnName("amount")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.Property(p => p.PaymentMethod)
                .HasColumnName("payment_method")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(p => p.ReferenceNumber)
                .HasColumnName("reference_number")
                .HasMaxLength(100);

            entity.Property(p => p.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValueSql("'Recorded'")
                .IsRequired();

            entity.Property(p => p.PaidAt)
                .HasColumnName("paid_at")
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(p => p.Notes)
                .HasColumnName("notes");

            entity.HasIndex(p => p.BillId)
                .HasDatabaseName("ix_payments_bill_id");

            entity.HasIndex(p => p.Status)
                .HasDatabaseName("ix_payments_status");

            entity.HasOne(p => p.Bill)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.RecordedByUser)
                .WithMany(u => u.RecordedPayments)
                .HasForeignKey(p => p.RecordedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
