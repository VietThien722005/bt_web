using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("GENDER_TYPE")]
public partial class GenderType
{
    [Key]
    [Column("GENDER_TYPE_ID", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: TypeName đã được định nghĩa chính xác.
    public decimal GenderTypeId { get; set; }

    [Column("GENDER_TYPE_NAME")]
    [StringLength(10)]
    public string GenderTypeName { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Description { get; set; }

    [InverseProperty("GenderType")]
    public virtual ICollection<Gender> Genders { get; set; } = new List<Gender>();
}