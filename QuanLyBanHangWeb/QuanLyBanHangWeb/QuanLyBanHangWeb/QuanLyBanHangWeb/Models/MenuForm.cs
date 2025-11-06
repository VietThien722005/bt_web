using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("MENU_FORM")]
public partial class MenuForm
{
    [Key]
    [Column("ID_MENU_FORM", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: Khóa Chính đúng
    public decimal IdMenuForm { get; set; }

    [Column("MENU_FORM_NAME")]
    [StringLength(300)]
    public string? MenuFormName { get; set; }

    [Column("MENU_FORM_URL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? MenuFormUrl { get; set; }

    [Column("MOTA")]
    [StringLength(500)]
    public string? Mota { get; set; }

    [Column("SORT_PARENT")]
    public byte? SortParent { get; set; }

    [Column("SORT")]
    public byte? Sort { get; set; }

    [Column("ID_MENU_FORM_PARENT", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: Khóa Ngoại đúng
    public decimal? IdMenuFormParent { get; set; }

    [Column("DANH_MUC")]
    public bool? DanhMuc { get; set; }

    [Column("VISIBLE")]
    public bool? Visible { get; set; }

    [ForeignKey("IdMenuFormParent")]
    [InverseProperty("InverseIdMenuFormParentNavigation")]
    public virtual MenuForm? IdMenuFormParentNavigation { get; set; }

    [InverseProperty("IdMenuFormParentNavigation")]
    public virtual ICollection<MenuForm> InverseIdMenuFormParentNavigation { get; set; } = new List<MenuForm>();

    [ForeignKey("IdMenuForm")]
    [InverseProperty("IdMenuForms")]
    public virtual ICollection<GroupUserRelationshipUser> GroupUserRelationshipUsers { get; set; } = new List<GroupUserRelationshipUser>();

    [ForeignKey("IdMenuForm")]
    [InverseProperty("IdMenuForms")]
    public virtual ICollection<Application> IdApplications { get; set; } = new List<Application>();
}