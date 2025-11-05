using System.Threading.Tasks;

namespace Test_Calendar.Services
{
    public interface IReminderService
    {
        Task ProcessRemindersAsync();
    }
}