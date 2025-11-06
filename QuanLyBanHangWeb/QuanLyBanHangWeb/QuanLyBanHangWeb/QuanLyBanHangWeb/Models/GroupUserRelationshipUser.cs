using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

// Khóa chính tổng hợp được định nghĩa ở đây
[PrimaryKey("PartyId", "IdGroup")]
[Table("GROUP_USER_RELATIONSHIP_USER")]
public partial class GroupUserRelationshipUser
{
    // Loại bỏ [Key] để tránh dư thừa, giữ lại [Column] để định nghĩa kiểu DB
    [Column("PARTY_ID", TypeName = "numeric(18, 0)")]
    public decimal PartyId { get; set; }

    // Loại bỏ [Key], giữ lại [Column] để định nghĩa kiểu DB
    [Column("ID_GROUP", TypeName = "numeric(18, 0)")]
    public decimal IdGroup { get; set; }

    [ForeignKey("IdGroup")]
    [InverseProperty("GroupUserRelationshipUsers")]
    public virtual GroupUser IdGroupNavigation { get; set; } = null!;

    [ForeignKey("PartyId")]
    [InverseProperty("GroupUserRelationshipUsers")]
    public virtual Party Party { get; set; } = null!;

    [ForeignKey("PartyId, IdGroup")]
    [InverseProperty("GroupUserRelationshipUsers")]
    public virtual ICollection<MenuForm> IdMenuForms { get; set; } = new List<MenuForm>();
}