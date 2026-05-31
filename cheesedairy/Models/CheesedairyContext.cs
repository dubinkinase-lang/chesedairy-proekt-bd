using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cheesedairy.Models;

public partial class CheesedairyContext : DbContext
{
    public CheesedairyContext()
    {
    }

    public CheesedairyContext(DbContextOptions<CheesedairyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccessLog> AccessLogs { get; set; }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<AuxiliaryMaterial> AuxiliaryMaterials { get; set; }

    public virtual DbSet<CheeseRecipe> CheeseRecipes { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<MaturationBatch> MaturationBatches { get; set; }

    public virtual DbSet<MaturationChamber> MaturationChambers { get; set; }

    public virtual DbSet<MilkBatch> MilkBatches { get; set; }

    public virtual DbSet<MilkYield> MilkYields { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<ProductionBatch> ProductionBatches { get; set; }

    public virtual DbSet<ProductionBatchMilkUsage> ProductionBatchMilkUsages { get; set; }

    public virtual DbSet<ProductionStage> ProductionStages { get; set; }

    public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    public virtual DbSet<RecipeStep> RecipeSteps { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleItem> SaleItems { get; set; }

    public virtual DbSet<VeterinaryRecord> VeterinaryRecords { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLserver;Initial Catalog=cheesedairy;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccessLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AccessLo__5E5499A82A6F697D");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.EventTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EventType).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(100);

            entity.HasOne(d => d.Employee).WithMany(p => p.AccessLogs)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AccessLog__Emplo__245D67DE");
        });

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.AnimalId).HasName("PK__Animals__A21A732727D2CF2D");

            entity.HasIndex(e => e.AnimalNumber, "UQ__Animals__20EA39921AF5E166").IsUnique();

            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.AnimalNumber).HasMaxLength(50);
            entity.Property(e => e.Breed).HasMaxLength(100);
            entity.Property(e => e.CurrentHealthStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Здоров");
            entity.Property(e => e.FatherId).HasColumnName("FatherID");
            entity.Property(e => e.MotherId).HasColumnName("MotherID");

            entity.HasOne(d => d.Father).WithMany(p => p.InverseFather)
                .HasForeignKey(d => d.FatherId)
                .HasConstraintName("FK__Animals__FatherI__4222D4EF");

            entity.HasOne(d => d.Mother).WithMany(p => p.InverseMother)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK__Animals__MotherI__412EB0B6");
        });

        modelBuilder.Entity<AuxiliaryMaterial>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("PK__Auxiliar__C5061317DD4FFF4E");

            entity.HasIndex(e => e.MaterialName, "UQ__Auxiliar__9C87053C3B8BD248").IsUnique();

            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.CurrentStock).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MinStock).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Unit).HasMaxLength(20);
        });

        modelBuilder.Entity<CheeseRecipe>(entity =>
        {
            entity.HasKey(e => e.RecipeId).HasName("PK__CheeseRe__FDD988D0BD87D7F7");

            entity.HasIndex(e => e.CheeseTypeName, "UQ__CheeseRe__CDCC0C05437126E3").IsUnique();

            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.CheeseTypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__Clients__E67E1A0424F3C9BA");

            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.ClientName).HasMaxLength(150);
            entity.Property(e => e.ClientType).HasMaxLength(30);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.DiscountPercent)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Priority).HasDefaultValue(1);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF1DF6E6FA3");

            entity.HasIndex(e => e.Login, "UQ__Employee__5E55825B6774DC15").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");

            entity.HasOne(d => d.Role).WithMany(p => p.Employees)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employees__RoleI__3B75D760");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK__Inventor__F5FDE6D3FD44B122");

            entity.ToTable("Inventory");

            entity.Property(e => e.InventoryId).HasColumnName("InventoryID");
            entity.Property(e => e.ItemType).HasMaxLength(30);
            entity.Property(e => e.LastMovementDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
        });

        modelBuilder.Entity<MaturationBatch>(entity =>
        {
            entity.HasKey(e => e.MaturationId).HasName("PK__Maturati__5651C67824782B13");

            entity.Property(e => e.MaturationId).HasColumnName("MaturationID");
            entity.Property(e => e.ChamberId).HasColumnName("ChamberID");
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Созревает");
            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");

            entity.HasOne(d => d.Chamber).WithMany(p => p.MaturationBatches)
                .HasForeignKey(d => d.ChamberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Maturatio__Chamb__7C4F7684");

            entity.HasOne(d => d.ProdBatch).WithMany(p => p.MaturationBatches)
                .HasForeignKey(d => d.ProdBatchId)
                .HasConstraintName("FK__Maturatio__ProdB__7B5B524B");
        });

        modelBuilder.Entity<MaturationChamber>(entity =>
        {
            entity.HasKey(e => e.ChamberId).HasName("PK__Maturati__2362FE8209B0731E");

            entity.HasIndex(e => e.ChamberName, "UQ__Maturati__42DB8A7E5A4117B2").IsUnique();

            entity.Property(e => e.ChamberId).HasColumnName("ChamberID");
            entity.Property(e => e.CapacityKg).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ChamberName).HasMaxLength(50);
            entity.Property(e => e.CurrentHumidity).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CurrentTemperature).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<MilkBatch>(entity =>
        {
            entity.HasKey(e => e.BatchId).HasName("PK__MilkBatc__5D55CE384F272FB5");

            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.FatContent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ProteinContent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ReceiptDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ResponsibleEmployeeId).HasColumnName("ResponsibleEmployeeID");
            entity.Property(e => e.SourceAnimalId).HasColumnName("SourceAnimalID");
            entity.Property(e => e.SourceType).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Принято");
            entity.Property(e => e.Temperature).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.ResponsibleEmployee).WithMany(p => p.MilkBatches)
                .HasForeignKey(d => d.ResponsibleEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MilkBatch__Respo__5629CD9C");

            entity.HasOne(d => d.SourceAnimal).WithMany(p => p.MilkBatches)
                .HasForeignKey(d => d.SourceAnimalId)
                .HasConstraintName("FK__MilkBatch__Sourc__5535A963");
        });

        modelBuilder.Entity<MilkYield>(entity =>
        {
            entity.HasKey(e => e.YieldId).HasName("PK__MilkYiel__5FBA54DCA12DA58E");

            entity.HasIndex(e => new { e.AnimalId, e.YieldDate }, "UQ_MilkYields_AnimalDate").IsUnique();

            entity.Property(e => e.YieldId).HasColumnName("YieldID");
            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.FatContent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ProteinContent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Volume).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Animal).WithMany(p => p.MilkYields)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("FK__MilkYield__Anima__4D94879B");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BAF867FED25");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SalesManagerId).HasColumnName("SalesManagerID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Новый");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__ClientID__0F624AF8");

            entity.HasOne(d => d.SalesManager).WithMany(p => p.Orders)
                .HasForeignKey(d => d.SalesManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__SalesMan__114A936A");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PK__OrderIte__57ED06A156DB221F");

            entity.Property(e => e.OrderItemId).HasColumnName("OrderItemID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PricePerKg).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__OrderItem__Order__160F4887");

            entity.HasOne(d => d.ProdBatch).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProdBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderItem__ProdB__17036CC0");
        });

        modelBuilder.Entity<ProductionBatch>(entity =>
        {
            entity.HasKey(e => e.ProdBatchId).HasName("PK__Producti__138243F52BEE683F");

            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.OutputQuantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.ResponsibleCheesemakerId).HasColumnName("ResponsibleCheesemakerID");
            entity.Property(e => e.StartDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("В работе");

            entity.HasOne(d => d.Recipe).WithMany(p => p.ProductionBatches)
                .HasForeignKey(d => d.RecipeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productio__Recip__66603565");

            entity.HasOne(d => d.ResponsibleCheesemaker).WithMany(p => p.ProductionBatches)
                .HasForeignKey(d => d.ResponsibleCheesemakerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productio__Respo__68487DD7");
        });

        modelBuilder.Entity<ProductionBatchMilkUsage>(entity =>
        {
            entity.HasKey(e => e.UsageId).HasName("PK__Producti__29B197C03E29A76B");

            entity.Property(e => e.UsageId).HasColumnName("UsageID");
            entity.Property(e => e.MilkBatchId).HasColumnName("MilkBatchID");
            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");
            entity.Property(e => e.UsedVolume).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.MilkBatch).WithMany(p => p.ProductionBatchMilkUsages)
                .HasForeignKey(d => d.MilkBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productio__MilkB__6E01572D");

            entity.HasOne(d => d.ProdBatch).WithMany(p => p.ProductionBatchMilkUsages)
                .HasForeignKey(d => d.ProdBatchId)
                .HasConstraintName("FK__Productio__ProdB__6D0D32F4");
        });

        modelBuilder.Entity<ProductionStage>(entity =>
        {
            entity.HasKey(e => e.StageId).HasName("PK__Producti__03EB7AF86C8665D6");

            entity.Property(e => e.StageId).HasColumnName("StageID");
            entity.Property(e => e.ActualEnd).HasColumnType("datetime");
            entity.Property(e => e.ActualStart).HasColumnType("datetime");
            entity.Property(e => e.ActualTemperature).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");
            entity.Property(e => e.StepId).HasColumnName("StepID");

            entity.HasOne(d => d.ProdBatch).WithMany(p => p.ProductionStages)
                .HasForeignKey(d => d.ProdBatchId)
                .HasConstraintName("FK__Productio__ProdB__71D1E811");

            entity.HasOne(d => d.Step).WithMany(p => p.ProductionStages)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productio__StepI__72C60C4A");
        });

        modelBuilder.Entity<RecipeIngredient>(entity =>
        {
            entity.HasKey(e => e.IngredientId).HasName("PK__RecipeIn__BEAEB27A21C4E760");

            entity.Property(e => e.IngredientId).HasColumnName("IngredientID");
            entity.Property(e => e.IngredientName).HasMaxLength(100);
            entity.Property(e => e.Proportion).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.Unit).HasMaxLength(20);

            entity.HasOne(d => d.Recipe).WithMany(p => p.RecipeIngredients)
                .HasForeignKey(d => d.RecipeId)
                .HasConstraintName("FK__RecipeIng__Recip__5FB337D6");
        });

        modelBuilder.Entity<RecipeStep>(entity =>
        {
            entity.HasKey(e => e.StepId).HasName("PK__RecipeSt__24343337FDF23F03");

            entity.HasIndex(e => new { e.RecipeId, e.StepNumber }, "UQ_RecipeSteps").IsUnique();

            entity.Property(e => e.StepId).HasColumnName("StepID");
            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.StepName).HasMaxLength(100);
            entity.Property(e => e.TemperatureMax).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.TemperatureMin).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Recipe).WithMany(p => p.RecipeSteps)
                .HasForeignKey(d => d.RecipeId)
                .HasConstraintName("FK__RecipeSte__Recip__6383C8BA");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3AC9BF5CF5");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B61607CDA9BF5").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__Sales__1EE3C41F8AADB8F6");

            entity.Property(e => e.SaleId).HasColumnName("SaleID");
            entity.Property(e => e.Channel).HasMaxLength(30);
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.SaleDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Client).WithMany(p => p.Sales)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK__Sales__ClientID__1CBC4616");

            entity.HasOne(d => d.Employee).WithMany(p => p.Sales)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sales__EmployeeI__1BC821DD");
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(e => e.SaleItemId).HasName("PK__SaleItem__C6059461687923FD");

            entity.Property(e => e.SaleItemId).HasColumnName("SaleItemID");
            entity.Property(e => e.PricePerKg).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProdBatchId).HasColumnName("ProdBatchID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SaleId).HasColumnName("SaleID");

            entity.HasOne(d => d.ProdBatch).WithMany(p => p.SaleItems)
                .HasForeignKey(d => d.ProdBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SaleItems__ProdB__2180FB33");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleItems)
                .HasForeignKey(d => d.SaleId)
                .HasConstraintName("FK__SaleItems__SaleI__208CD6FA");
        });

        modelBuilder.Entity<VeterinaryRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Veterina__FBDF78C9D106F72F");

            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.EventDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EventType).HasMaxLength(50);
            entity.Property(e => e.Result).HasMaxLength(100);
            entity.Property(e => e.VetEmployeeId).HasColumnName("VetEmployeeID");

            entity.HasOne(d => d.Animal).WithMany(p => p.VeterinaryRecords)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("FK__Veterinar__Anima__47DBAE45");

            entity.HasOne(d => d.VetEmployee).WithMany(p => p.VeterinaryRecords)
                .HasForeignKey(d => d.VetEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Veterinar__VetEm__49C3F6B7");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
