using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1;

public partial class BookContext : DbContext
{
    public BookContext()
    {
    }

    public BookContext(DbContextOptions<BookContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<PublishingHouse> PublishingHouses { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=book;User ID=user6;Password=user6;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.CodeAuthor).HasName("PK__Authors__B66BEF265E935A98");

            entity.Property(e => e.CodeAuthor)
                .ValueGeneratedNever()
                .HasColumnName("Code_author");
            entity.Property(e => e.NameAuthor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("name_author");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.CodeBook).HasName("PK__Books__62C1190744CAD50A");

            entity.Property(e => e.CodeBook)
                .ValueGeneratedNever()
                .HasColumnName("Code_book");
            entity.Property(e => e.CodeAuthor).HasColumnName("Code_author");
            entity.Property(e => e.CodePublish).HasColumnName("Code_publish");
            entity.Property(e => e.TitleBook)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("Title_book");

            entity.HasOne(d => d.CodeAuthorNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodeAuthor)
                .HasConstraintName("FK__Books__Code_auth__403A8C7D");

            entity.HasOne(d => d.CodePublishNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodePublish)
                .HasConstraintName("FK__Books__Code_publ__412EB0B6");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.CodeDelivery).HasName("PK__Deliveri__76AA043B574597FA");

            entity.Property(e => e.CodeDelivery)
                .ValueGeneratedNever()
                .HasColumnName("Code_delivery");
            entity.Property(e => e.Address)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Inn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("INN");
            entity.Property(e => e.NameCompany)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Name_company");
            entity.Property(e => e.NameDelivery)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Name_delivery");
        });

        modelBuilder.Entity<PublishingHouse>(entity =>
        {
            entity.HasKey(e => e.CodePublish).HasName("PK__Publishi__565A668C4741D9AA");

            entity.ToTable("Publishing_house");

            entity.Property(e => e.CodePublish)
                .ValueGeneratedNever()
                .HasColumnName("Code_publish");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Publish)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.CodePurchase).HasName("PK__Purchase__9EAF55776565EA8D");

            entity.Property(e => e.CodePurchase)
                .ValueGeneratedNever()
                .HasColumnName("Code_purchase");
            entity.Property(e => e.CodeBook).HasColumnName("Code_book");
            entity.Property(e => e.CodeDelivery).HasColumnName("Code_delivery");
            entity.Property(e => e.DateOrder)
                .HasColumnType("datetime")
                .HasColumnName("Date_order");
            entity.Property(e => e.TypePurchase).HasColumnName("Type_purchase");

            entity.HasOne(d => d.CodeBookNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeBook)
                .HasConstraintName("FK__Purchases__Code___46E78A0C");

            entity.HasOne(d => d.CodeDeliveryNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeDelivery)
                .HasConstraintName("FK__Purchases__Code___47DBAE45");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
