using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // <<< ĐÃ THÊM: Cần thiết cho Identity
using Microsoft.AspNetCore.Identity; // <<< ĐÃ THÊM: Cần thiết cho IdentityUser

namespace QuanLyBanHangWeb.Models;

// <<< SỬA: Kế thừa từ IdentityDbContext thay vì DbContext
public partial class QuanLyBanHangDbContext : IdentityDbContext<IdentityUser>
{
    public QuanLyBanHangDbContext()
    {
    }

    // Constructor đã được thay đổi để chấp nhận DbContextOptions (Đúng cho Identity)
    public QuanLyBanHangDbContext(DbContextOptions<QuanLyBanHangDbContext> options)
        : base(options)
    {
    }

    // Các DbSet ứng dụng (Giữ nguyên)
    public virtual DbSet<Application> Applications { get; set; }
    public virtual DbSet<Gender> Genders { get; set; }
    public virtual DbSet<GenderType> GenderTypes { get; set; }
    public virtual DbSet<GroupUser> GroupUsers { get; set; }
    public virtual DbSet<GroupUserRelationshipUser> GroupUserRelationshipUsers { get; set; }
    public virtual DbSet<MenuForm> MenuForms { get; set; }
    public virtual DbSet<Party> Parties { get; set; }
    public virtual DbSet<Person> People { get; set; }
    public virtual DbSet<TbChitiethoadon> TbChitiethoadons { get; set; }
    public virtual DbSet<TbDanhmuc> TbDanhmucs { get; set; }
    public virtual DbSet<TbHoadon> TbHoadons { get; set; }
    public virtual DbSet<TbKhanhhang> TbKhanhhangs { get; set; }
    public virtual DbSet<TbSanpham> TbSanphams { get; set; }

    // <<< KHUYẾN CÁO: DI CHUYỂN CONNECTION STRING RA NGOÀI appsettings.json
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Vô hiệu hóa warning vì chúng ta đang xử lý nó trong Program.cs bằng AddDbContext
        // Tuy nhiên, nếu bạn không cấu hình nó trong Program.cs, dòng này sẽ được dùng.
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // BƯỚC 1: Gọi phương thức base.OnModelCreating() CỦA IdentityDbContext
        // Điều này là BẮT BUỘC để Identity tạo các schema (bảng AspNet*)
        base.OnModelCreating(modelBuilder);

        // BƯỚC 2: Loại bỏ hoặc sửa đổi các cấu hình đã được fix bằng Data Annotations

        modelBuilder.Entity<Application>(entity =>
        {
            entity.Property(e => e.IdApplication).ValueGeneratedOnAdd();
        });

        // Giữ nguyên các cấu hình khác (đã được fix bằng Data Annotations trong Model)
        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => new { e.PartyId, e.GenderTypeId, e.FromDate }).HasName("PK__GENDER__3F865F66");

            entity.HasOne(d => d.GenderType).WithMany(p => p.Genders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName(" FK__GENDER__GENDER_T__416EA7D8");
        });

        modelBuilder.Entity<GenderType>(entity =>
        {
            entity.HasKey(e => e.GenderTypeId).HasName("PK__GENDER_TYPE__3D9E16F4");
        });

        modelBuilder.Entity<GroupUser>(entity =>
        {
            entity.Property(e => e.IdGroup).ValueGeneratedOnAdd();
        });

        // <<< SỬA: Loại bỏ các cấu hình IndexerProperty (numeric(18,0)) vì đã fix trong Model
        modelBuilder.Entity<GroupUserRelationshipUser>(entity =>
        {
            entity.HasKey(e => new { e.PartyId, e.IdGroup }).HasName("PK_GROUP_USER_RELATIONSHIP_USER_1");

            entity.HasOne(d => d.IdGroupNavigation).WithMany(p => p.GroupUserRelationshipUsers).HasConstraintName("FK_GROUP_USER_RELATIONSHIP_USER_GROUP_USER");

            entity.HasOne(d => d.Party).WithMany(p => p.GroupUserRelationshipUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GROUP_USER_RELATIONSHIP_USER_PARTY");

            entity.HasMany(d => d.IdMenuForms).WithMany(p => p.GroupUserRelationshipUsers)
                .UsingEntity<Dictionary<string, object>>(
                    "GroupRelationshipMenuForm",
                    r => r.HasOne<MenuForm>().WithMany()
                        .HasForeignKey("IdMenuForm")
                        .HasConstraintName("FK_GROUP_RELATIONSHIP_MENU_FORM_MENU_FORM"),
                    l => l.HasOne<GroupUserRelationshipUser>().WithMany()
                        .HasForeignKey("PartyId", "IdGroup")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_GROUP_RELATIONSHIP_MENU_FORM_GROUP_USER_RELATIONSHIP_USER"),
                    j =>
                    {
                        j.HasKey("PartyId", "IdGroup", "IdMenuForm");
                        j.ToTable("GROUP_RELATIONSHIP_MENU_FORM");

                        // <<< ĐÃ LOẠI BỎ IndexerProperty Mapping vì đã fix trong Model GroupUserRelationshipUser
                        // j.IndexerProperty<decimal>("PartyId").HasColumnType("numeric(18, 0)").HasColumnName("PARTY_ID");
                        // j.IndexerProperty<decimal>("IdGroup").HasColumnType("numeric(18, 0)").HasColumnName("ID_GROUP");
                        // j.IndexerProperty<decimal>("IdMenuForm").HasColumnType("numeric(18, 0)").HasColumnName("ID_MENU_FORM");
                    });
        });

        // <<< SỬA: Loại bỏ các cấu hình IndexerProperty (numeric(18,0)) vì đã fix trong Model
        modelBuilder.Entity<MenuForm>(entity =>
        {
            entity.Property(e => e.IdMenuForm).ValueGeneratedOnAdd();
            entity.Property(e => e.DanhMuc).HasDefaultValue(false);
            entity.Property(e => e.Visible).HasDefaultValue(true);

            entity.HasOne(d => d.IdMenuFormParentNavigation).WithMany(p => p.InverseIdMenuFormParentNavigation).HasConstraintName("FK_MENU_FORM_MENU_FORM");

            entity.HasMany(d => d.IdApplications).WithMany(p => p.IdMenuForms)
                .UsingEntity<Dictionary<string, object>>(
                    "ApplicationsMenuFormRelation",
                    r => r.HasOne<Application>().WithMany()
                        .HasForeignKey("IdApplication")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_APPLICATIONS_MENU_FORM_RELATIONS_APPLICATIONS"),
                    l => l.HasOne<MenuForm>().WithMany()
                        .HasForeignKey("IdMenuForm")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_APPLICATIONS_MENU_FORM_RELATIONS_MENU_FORM"),
                    j =>
                    {
                        j.HasKey("IdMenuForm", "IdApplication");
                        j.ToTable("APPLICATIONS_MENU_FORM_RELATIONS");

                        // <<< ĐÃ LOẠI BỎ IndexerProperty Mapping vì đã fix trong Model MenuForm và Application
                        // j.IndexerProperty<decimal>("IdMenuForm").HasColumnType("numeric(18, 0)").HasColumnName("ID_MENU_FORM");
                        // j.IndexerProperty<decimal>("IdApplication").HasColumnType("numeric(18, 0)").HasColumnName("ID_APPLICATION");
                    });
        });

        modelBuilder.Entity<Party>(entity =>
        {
            entity.HasKey(e => e.PartyId).HasName("PK_PARTY_1");

            entity.Property(e => e.PartyId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasOne(d => d.Party).WithOne(p => p.Person)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PERSON_PARTY");
        });

        modelBuilder.Entity<TbChitiethoadon>(entity =>
        {
            entity.HasOne(d => d.MahoadonNavigation).WithMany(p => p.TbChitiethoadons).HasConstraintName("FK_tbCHITIETHOADON_tbHOADON");

            entity.HasOne(d => d.MasanphamNavigation).WithMany(p => p.TbChitiethoadons).HasConstraintName("FK_tbCHITIETHOADON_tbSANPHAM");
        });

        modelBuilder.Entity<TbDanhmuc>(entity =>
        {
            entity.HasKey(e => e.Madanhmuc).HasName("PK__tbDANHMU__804E2884AA1EC7EE");
        });

        modelBuilder.Entity<TbHoadon>(entity =>
        {
            entity.Property(e => e.Mahoadon).ValueGeneratedNever();

            entity.HasOne(d => d.MakhachhangNavigation).WithMany(p => p.TbHoadons).HasConstraintName("FK_tbHOADON_tbKHANHHANG");

            entity.HasOne(d => d.Makhachhang1).WithMany(p => p.TbHoadons).HasConstraintName("FK_tbHOADON_PARTY");
        });

        modelBuilder.Entity<TbKhanhhang>(entity =>
        {
            entity.Property(e => e.Email).IsFixedLength();
        });

        modelBuilder.Entity<TbSanpham>(entity =>
        {
            entity.HasKey(e => e.Masanpham).HasName("PK__tbSANPHA__9534C892A4260EBD");

            entity.HasOne(d => d.MadanhmucNavigation).WithMany(p => p.TbSanphams).HasConstraintName("FK_tbSANPHAM_tbDANHMUC");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    // Vô hiệu hóa warning để không bị hiển thị liên tục trong IDE
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
}