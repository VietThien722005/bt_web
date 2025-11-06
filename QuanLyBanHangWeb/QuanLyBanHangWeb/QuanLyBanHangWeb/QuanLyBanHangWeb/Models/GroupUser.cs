using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("GROUP_USER")]
public partial class GroupUser
{
    [Key]
    [Column("ID_GROUP", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: TypeName đã được định nghĩa chính xác.
    public decimal IdGroup { get; set; }

    [Column("GROUP_NAME")]
    [StringLength(300)]
    public string? GroupName { get; set; }

    [Column("DESCRIPTION")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [InverseProperty("IdGroupNavigation")]
    public virtual ICollection<GroupUserRelationshipUser> GroupUserRelationshipUsers { get; set; } = new List<GroupUserRelationshipUser>();
}