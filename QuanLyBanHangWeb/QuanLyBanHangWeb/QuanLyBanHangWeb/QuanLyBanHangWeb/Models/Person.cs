using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("PERSON")]
public partial class Person
{
    [Key]
    [Column("PARTY_ID", TypeName = "numeric(18, 0)")]
    public decimal PartyId { get; set; }

    [Column("CURRENT_LAST_NAME")]
    [StringLength(50)]
    public string? CurrentLastName { get; set; }

    [Column("CURRENT_FIRST_NAME")]
    [StringLength(50)]
    public string? CurrentFirstName { get; set; }

    [Column("CURRENT_MIDDLE_NAME")]
    [StringLength(50)]
    public string? CurrentMiddleName { get; set; }

    [Column("CURRENT_NICKNAME")]
    [StringLength(50)]
    public string? CurrentNickname { get; set; }

    [Column("CURRENT_GENDER_TYPE_ID", TypeName = "numeric(18, 0)")]
    public decimal? CurrentGenderTypeId { get; set; }

    [Column("BIRTH_DATE", TypeName = "datetime")]
    public DateTime? BirthDate { get; set; }

    [Column("PEOPLE_ID_NUMBER")]
    [StringLength(50)]
    public string? PeopleIdNumber { get; set; }

    [Column("PEOPLE_ID_ISSUE_DATE", TypeName = "datetime")]
    public DateTime? PeopleIdIssueDate { get; set; }

    [Column("PEOPLE_ID_ISSUE_PLACE")]
    [StringLength(50)]
    public string? PeopleIdIssuePlace { get; set; }

    [Column("CURRENT_PHONE_NUMBER")]
    [StringLength(100)]
    public string? CurrentPhoneNumber { get; set; }

    [Column("CURRENT_EMAIL")]
    [StringLength(100)]
    public string? CurrentEmail { get; set; }

    [Column("PERSON_IMAGE")]
    [StringLength(50)]
    public string? PersonImage { get; set; }

    [ForeignKey("PartyId")]
    [InverseProperty("Person")]
    public virtual Party Party { get; set; } = null!;
}
