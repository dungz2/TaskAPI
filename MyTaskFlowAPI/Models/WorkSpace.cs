using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTaskFlowAPI.Models
{
    [Table("WORKSPACE")]
    public class WorkSpace
    {
        [Key]
        [Column("ID")]
        public Guid ID { get; set; }

        [Column("NAME")]
        public string? NAME { get; set; }

        [Column("OWNER_ID")]

        public Guid? OWNER_ID { get; set; }

        public User? Owner { get; set; }

        [Column("CREATE_AT")]
        public DateTime CREATE_AT { get; set; }

        [Column("IS_DELETE")]
        public bool IS_DELETE { get; set; }

        // navigation
        // navigation
        public ICollection<WorkspaceMember>? Members { get; set; }
        public ICollection<Task_Item>? Tasks { get; set; }
    }
}