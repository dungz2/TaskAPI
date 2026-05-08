using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MyTaskFlowAPI.Models
{
    [Table("WORKSPACE_MEMBER")]
    public class WorkspaceMember
    {
        [Column("WORKSPACEID")]
        public Guid? WORKSPACEID { get; set; }

        [JsonIgnore]
        public WorkSpace? WorkSpace { get; set; }

        [Column("USERID")]
        public Guid USERID { get; set; }

        public User? User { get; set; }

        [Column("ROLEINWORKSPACE")]
        public int ROLEINWORKSPACE { get; set; }

        [Column("JOINEDAT")]
        public DateTime JOINEDAT { get; set; }
    }
    
}