using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblWallet : IEntity
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public double Balance { get; set; } = 0;
        public double PendingEarnings { get; set; } = 0;
        public double LifetimeEarnings { get; set; } = 0;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public virtual tblPlayer Player { get; set; }
    }
}
