using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("APPLICATIONS")]
public partial class Application
{
    [Key]
    [Column("ID_APPLICATION", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: TypeName đã được định nghĩa chính xác.
    public decimal IdApplication { get; set; }

    [Column("APPLICATION_NAME")]
    [StringLength(100)]
    public string? ApplicationName { get; set; }

    [Column("DESCRIPTION")]
    [StringLength(255)]
    public string? Description { get; set; }

    [ForeignKey("IdApplication")]
    [InverseProperty("IdApplications")]
    public virtual ICollection<MenuForm> IdMenuForms { get; set; } = new List<MenuForm>();
}