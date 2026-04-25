using Microsoft.EntityFrameworkCore;
using KolokwiumApi.Entities;

namespace KolokwiumApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<SchoolGroup> SchoolGroups => Set<SchoolGroup>();

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Wedding> Weddings => Set<Wedding>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<WeddingService> WeddingServices => Set<WeddingService>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subject>(builder =>
        {
            builder.ToTable("Subjects");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Teacher>(builder =>
        {
            builder.ToTable("Teachers");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<Classroom>(builder =>
        {
            builder.ToTable("Classrooms");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Capacity).IsRequired();
        });

        modelBuilder.Entity<SchoolGroup>(builder =>
        {
            builder.ToTable("SchoolGroups");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(80).IsRequired();
            builder.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Lesson>(builder =>
        {
            builder.ToTable("Lessons");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedOn).IsRequired();

            builder.HasOne(x => x.Subject)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Teacher)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Classroom)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Group)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(builder =>
        {
            builder.ToTable("Clients");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Email).HasMaxLength(160).IsRequired();
            builder.Property(x => x.PhoneNumber).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Wedding>(builder =>
        {
            builder.ToTable("Weddings");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
            builder.Property(x => x.Budget).HasColumnType("TEXT").IsRequired();

            builder.HasOne(x => x.Client)
                .WithMany(x => x.Weddings)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Hall>(builder =>
        {
            builder.ToTable("Halls");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Address).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Capacity).IsRequired();
            builder.Property(x => x.RentalPrice).HasColumnType("TEXT").IsRequired();

            builder.HasOne(x => x.Wedding)
                .WithMany(x => x.Halls)
                .HasForeignKey(x => x.WeddingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Guest>(builder =>
        {
            builder.ToTable("Guests");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(120).IsRequired();
            builder.Property(x => x.MealPreference).HasMaxLength(80).IsRequired();

            builder.HasOne(x => x.Hall)
                .WithMany(x => x.Guests)
                .HasForeignKey(x => x.HallId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WeddingService>(builder =>
        {
            builder.ToTable("WeddingServices");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.ProviderName).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Price).HasColumnType("TEXT").IsRequired();

            builder.HasOne(x => x.Wedding)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.WeddingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Product>(builder =>
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            builder.Property(x => x.UnitPrice).HasColumnType("TEXT").IsRequired();

            builder.HasOne(x => x.WeddingService)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.WeddingServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
