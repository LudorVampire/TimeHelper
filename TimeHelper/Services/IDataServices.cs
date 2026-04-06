using TimeAssistant.Models;

namespace TimeAssistant.Services
{
    public interface IDataService
    {
        Task<List<TimerRecord>> GetTimerRecordsAsync();
        Task<List<TimerRecord>> GetTimerRecordsByDateAsync(DateTime date);
        Task SaveTimerRecordAsync(TimerRecord record);
        Task<SavedTimerSetting> GetSavedTimerSettingAsync();
        Task SaveTimerSettingAsync(SavedTimerSetting setting);
        Task<UserProfile> GetUserProfileAsync();
        Task SaveUserProfileAsync(UserProfile profile);
    }
}`  