using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("PARTY")]
public partial class Party
{
    [Key]
    [Column("PARTY_ID", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: Thêm TypeName để định rõ Precision/Scale
    public decimal PartyId { get; set; }

    [Column("TYPE_OF_PARTY")]
    [StringLength(50)]
    public string TypeOfParty { get; set; } = null!;

    [Column("DEPARTMENT_ID")]
    public int? DepartmentId { get; set; }

    [Column("USERNAME")]
    [StringLength(20)]
    public string? Username { get; set; }

    [Column("PASSWORD")]
    [StringLength(20)]
    public string? Password { get; set; }

    [Column("USERNAME_H")]
    [StringLength(300)]
    public string? UsernameH { get; set; }

    [Column("PASSWORD_H")]
    [StringLength(300)]
    public string? PasswordH { get; set; }

    [InverseProperty("Party")]
    public virtual ICollection<GroupUserRelationshipUser> GroupUserRelationshipUsers { get; set; } = new List<GroupUserRelationshipUser>();

    [InverseProperty("Party")]
    public virtual Person? Person { get; set; }

    [InverseProperty("Makhachhang1")]
    public virtual ICollection<TbHoadon> TbHoadons { get; set; } = new List<TbHoadon>();
}