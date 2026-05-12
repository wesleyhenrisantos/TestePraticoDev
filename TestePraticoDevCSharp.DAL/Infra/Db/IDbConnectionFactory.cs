using System.Data;

namespace TestePraticoDevCSharp.Infra.Db
{
    public interface IDbConnectionFactory
    {
        IDbConnection Create();
    }
}
