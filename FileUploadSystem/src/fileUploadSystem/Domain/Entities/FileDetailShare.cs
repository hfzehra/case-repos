using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class FileDetailShare : Entity<int>
{
    public int FileDetailId;
    public int AccountId;
    public virtual Account Account { get; set; }
    public virtual FileDetail FileDetail { get; set; }
}
