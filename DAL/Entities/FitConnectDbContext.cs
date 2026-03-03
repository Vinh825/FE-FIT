using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class FitConnectDbContext : DbContext
{
    public FitConnectDbContext()
    {
    }

    public FitConnectDbContext(DbContextOptions<FitConnectDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CoachPaymentInfo> CoachPaymentInfos { get; set; }

    public virtual DbSet<CoachProfile> CoachProfiles { get; set; }

    public virtual DbSet<CoachSubscription> CoachSubscriptions { get; set; }

    public virtual DbSet<CoachSubscriptionPlan> CoachSubscriptionPlans { get; set; }

    public virtual DbSet<CoachSubscriptionPrice> CoachSubscriptionPrices { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<PlanSchedule> PlanSchedules { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Sport> Sports { get; set; }

    public virtual DbSet<TrainingPlan> TrainingPlans { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MAAB9CE;Database=FitConnectV1;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CoachPaymentInfo>(entity =>
        {
            entity.HasKey(e => e.CoachId).HasName("PK__CoachPay__F411D9417FA7B4D9");

            entity.ToTable("CoachPaymentInfo");

            entity.Property(e => e.CoachId).ValueGeneratedNever();
            entity.Property(e => e.AccountHolder).HasMaxLength(100);
            entity.Property(e => e.AccountNumber).HasMaxLength(50);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.QrcodeUrl)
                .HasMaxLength(255)
                .HasColumnName("QRCodeUrl");

            entity.HasOne(d => d.Coach).WithOne(p => p.CoachPaymentInfo)
                .HasForeignKey<CoachPaymentInfo>(d => d.CoachId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CoachPaym__Coach__6754599E");
        });

        modelBuilder.Entity<CoachProfile>(entity =>
        {
            entity.HasKey(e => e.CoachId).HasName("PK__CoachPro__F411D941DCA74501");

            entity.Property(e => e.CoachId).ValueGeneratedNever();
            entity.Property(e => e.Area).HasMaxLength(100);
            entity.Property(e => e.Certificates).HasMaxLength(255);
            entity.Property(e => e.Experience).HasMaxLength(255);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.PriceFrom).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TrainingType).HasMaxLength(50);

            entity.HasOne(d => d.Coach).WithOne(p => p.CoachProfile)
                .HasForeignKey<CoachProfile>(d => d.CoachId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CoachProf__Coach__68487DD7");

            entity.HasMany(d => d.Sports).WithMany(p => p.Coaches)
                .UsingEntity<Dictionary<string, object>>(
                    "CoachSport",
                    r => r.HasOne<Sport>().WithMany()
                        .HasForeignKey("SportId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoachSpor__Sport__6A30C649"),
                    l => l.HasOne<CoachProfile>().WithMany()
                        .HasForeignKey("CoachId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoachSpor__Coach__693CA210"),
                    j =>
                    {
                        j.HasKey("CoachId", "SportId").HasName("PK__CoachSpo__23B5C3B26C3FB994");
                        j.ToTable("CoachSports");
                    });
        });

        modelBuilder.Entity<CoachSubscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__CoachSub__9A2B249D8B94001A");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentStatus).HasMaxLength(50);
            entity.Property(e => e.PriceAtPurchase).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.Coach).WithMany(p => p.CoachSubscriptions)
                .HasForeignKey(d => d.CoachId)
                .HasConstraintName("FK__CoachSubs__Coach__6C190EBB");

            entity.HasOne(d => d.Plan).WithMany(p => p.CoachSubscriptions)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("FK__CoachSubs__PlanI__6D0D32F4");
        });

        modelBuilder.Entity<CoachSubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__CoachSub__755C22B7C869690D");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PlanName).HasMaxLength(100);
        });

        modelBuilder.Entity<CoachSubscriptionPrice>(entity =>
        {
            entity.HasKey(e => e.PriceId).HasName("PK__CoachSub__49575BAFDC6BA1A9");

            entity.Property(e => e.EffectiveFrom).HasColumnType("datetime");
            entity.Property(e => e.EffectiveTo).HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Plan).WithMany(p => p.CoachSubscriptionPrices)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("FK__CoachSubs__PlanI__6B24EA82");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__Comments__C3B4DFCAE7C8C6D9");

            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Post).WithMany(p => p.Comments)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("FK__Comments__PostId__6E01572D");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Comments__UserId__6EF57B66");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.ConversationId).HasName("PK__Conversa__C050D8777AB70FCD");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User1).WithMany(p => p.ConversationUser1s)
                .HasForeignKey(d => d.User1Id)
                .HasConstraintName("FK__Conversat__User1__6FE99F9F");

            entity.HasOne(d => d.User2).WithMany(p => p.ConversationUser2s)
                .HasForeignKey(d => d.User2Id)
                .HasConstraintName("FK__Conversat__User2__70DDC3D8");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9C18841286");

            entity.Property(e => e.IsSeen).HasDefaultValue(false);
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK__Messages__Conver__71D1E811");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK__Messages__Sender__72C60C4A");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E1269AE2FF6");

            entity.Property(e => e.Content).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsRead).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__UserI__73BA3083");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BCFD9C9BA15");

            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.PaymentNote).HasMaxLength(255);
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Unpaid");

            entity.HasOne(d => d.Plan).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("FK__Orders__PlanId__74AE54BC");

            entity.HasOne(d => d.Trainee).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TraineeId)
                .HasConstraintName("FK__Orders__TraineeI__75A278F5");
        });

        modelBuilder.Entity<PlanSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__PlanSche__9C8A5B49E3E7CBAC");

            entity.Property(e => e.Activity).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DayOfWeek).HasMaxLength(20);
            entity.Property(e => e.Session).HasMaxLength(50);

            entity.HasOne(d => d.Order).WithMany(p => p.PlanSchedules)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__PlanSched__Order__08B54D69");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.PostId).HasName("PK__Posts__AA12601838D17D4B");

            entity.Property(e => e.Area).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.PostType).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Sport).WithMany(p => p.Posts)
                .HasForeignKey(d => d.SportId)
                .HasConstraintName("FK__Posts__SportId__76969D2E");

            entity.HasOne(d => d.User).WithMany(p => p.Posts)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Posts__UserId__778AC167");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__Reports__D5BD480558ED36D2");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Reason).HasMaxLength(255);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TargetType).HasMaxLength(20);

            entity.HasOne(d => d.Reporter).WithMany(p => p.Reports)
                .HasForeignKey(d => d.ReporterId)
                .HasConstraintName("FK__Reports__Reporte__787EE5A0");
        });

        modelBuilder.Entity<Sport>(entity =>
        {
            entity.HasKey(e => e.SportId).HasName("PK__Sports__7A41AF3C7D564537");

            entity.Property(e => e.SportName).HasMaxLength(50);
        });

        modelBuilder.Entity<TrainingPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__Training__755C22B7E568BEBC");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanType).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Coach).WithMany(p => p.TrainingPlans)
                .HasForeignKey(d => d.CoachId)
                .HasConstraintName("FK__TrainingP__Coach__797309D9");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C752B071B");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053488AFD38B").IsUnique();

            entity.Property(e => e.AvatarUrl).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
