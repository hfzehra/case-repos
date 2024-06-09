using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Account : Entity<int>
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public virtual ICollection<FileDetailShare> FileDetailShares { get; set; }
}
