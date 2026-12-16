using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Models
{    
    public abstract class EntityBase
    {
        public DateTime CreatedDate { get; set; } 
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastModifiedDate { get; set; } 
        public string? LastModifiedBy { get; set; }
    }

    public abstract class EntityBase<TKey> : EntityBase
    {
        public TKey Id { get; set; } = default!;
    }

}
