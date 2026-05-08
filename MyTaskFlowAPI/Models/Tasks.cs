using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MyTaskFlowAPI.Models
{
    [Table("TASK_ITEMS")]
    public class Task_Item
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Required]
        [Column("TITLE")]
        public string? Title { get; set; }

        [Column("_DESCRIPTION")]
        public string? _Description { get; set; }

        [Column("_STATUS")]
        public int _Status { get; set; }

        [Column("_PRIORITY")]
        public int _Priority { get; set; }

        [Column("DUEDATE")]
        public DateTime? DUEDATE { get; set; }
        [Column("WORKSPACEID")]
        public Guid WorkSpaceId { get; set; }

        [JsonIgnore]
        public WorkSpace? WorkSpace { get; set; }

        [Column("ASSIGNED_USERID")]
        public Guid? ASSIGNED_USERID { get; set; }

        public User? AssignedUser { get; set; }
        
        [Column("CREATE_AT")]
        public DateTime CREATE_AT { get; set; }

        [Column("UPDATE_AT")]
        public DateTime? UPDATE_AT { get; set; }

        [Column("IS_DELETE")]
        public bool IS_DELETE { get; set; }
    }
}