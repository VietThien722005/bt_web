using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[PrimaryKey("PartyId", "GenderTypeId", "FromDate")]
[Table("GENDER")]
public partial class Gender
{
    [Key]
    [Column("PARTY_ID", TypeName = "numeric(18, 0)")]
    public decimal PartyId { get; set; }

    [Key]
    [Column("GENDER_TYPE_ID", TypeName = "numeric(18, 0)")]
    public decimal GenderTypeId { get; set; }

    [Key]
    [Column("FROM_DATE", TypeName = "datetime")]
    public DateTime FromDate { get; set; }

    [Column("THRU_DATE", TypeName = "datetime")]
    public DateTime? ThruDate { get; set; }

    [ForeignKey("GenderTypeId")]
    [InverseProperty("Genders")]
    public virtual GenderType GenderType { get; set; } = null!;
}
