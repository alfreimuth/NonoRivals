using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblDifficulty : IEntity
    {
        public Guid Id { get; set; }
        public int Ids { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<tblGrid> Grids { get; set; }
    }
}
