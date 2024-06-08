using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class FileDetail : Entity<Guid>
{
    public string FileName { get; set; }
    public string FileURL { get; set; }

    public virtual ICollection<FileDetailShare> FileDetailShares { get; set; }
}
