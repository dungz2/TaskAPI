using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MyTaskFlowAPI.Models
{
    [Table("USERS")]
    public class User
    {
        [Key]
        [Column("ID")]
        public Guid ID { get; set; }

        [Column("EMAIL")]
        public string? Email { get; set; }

        [JsonIgnore]
        [Column("PasswordHash")]
        public string? PasswordHash { get; set; }

        [Column("FULLNAME")]
        public string? FullName { get; set; }

        [Column("GLOBAL_ROLE")]
        public int GlobalRole { get; set; }

        [Column("CREATE_AT")]
        public DateTime CreateAt { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        // navigation properties
        [JsonIgnore]
        public ICollection<WorkspaceMember>? WorkSpaceMemberships { get; set; }

        [JsonIgnore]
        public ICollection<WorkSpace>? OwnedWorkSpaces { get; set; }

        [JsonIgnore]
        public ICollection<Task_Item>? AssignedTasks { get; set; }
    }
}