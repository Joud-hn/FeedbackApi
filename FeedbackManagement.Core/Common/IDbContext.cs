using System.Data.Common;

namespace FeedbackManagement.Core.Common
{
    public interface IDbContext
    {
        public DbConnection Connection { get; }
    }
}
