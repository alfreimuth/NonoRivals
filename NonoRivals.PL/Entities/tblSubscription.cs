using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblSubscription : IEntity
    {
        public Guid Id { get; set; }

        public Guid PlayerId { get; set; }
        public Guid SubscriptionStatusId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public DateTime? HoldUntil { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public virtual tblPlayer Player { get; set; }
        public virtual tblSubscriptionStatus Status { get; set; }
    }
}
