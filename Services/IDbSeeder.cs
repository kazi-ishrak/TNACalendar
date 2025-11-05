using System.Threading.Tasks;

namespace Test_Calendar.Services
{
    public interface IDbSeeder
    {
        Task SeedAsync();
    }
}