using System.Text.Json;
using TimeAssistant.Models;

namespace TimeAssistant.Services
{
    public class DataService : IDataService
    {
        private readonly string _timerRecordsPath;
        private readonly string _savedTimerPath;
        private readonly string _userProfilePath;

        public DataService()
        {
            var appDataPath = FileSystem.AppDataDirectory;
            _timerRecordsPath = Path.Combine(appDataPath, "timer_records.json");
            _savedTimerPath = Path.Combine(appDataPath, "saved_timer.json");
            _userProfilePath = Path.Combine(appDataPath, "user_profile.json");
        }

        public async Task<List<TimerRecord>> GetTimerRecordsAsync()
        {
            if (!File.Exists(_timerRecordsPath))
                return new List<TimerRecord>();

            var json = await File.ReadAllTextAsync(_timerRecordsPath);
            return JsonSerializer.Deserialize<List<TimerRecord>>(json) ?? new List<TimerRecord>();
        }

        public async Task<List<TimerRecord>> GetTimerRecordsByDateAsync(DateTime date)
        {
            var records = await GetTimerRecordsAsync();
            return records.Where(r => r.Date.Date == date.Date).ToList();
        }

        public async Task SaveTimerRecordAsync(TimerRecord record)
        {
            var records = await GetTimerRecordsAsync();
            record.Id = records.Count > 0 ? records.Max(r => r.Id) + 1 : 1;
            record.CreatedAt = DateTime.Now;
            records.Add(record);

            var json = JsonSerializer.Serialize(records);
            await File.WriteAllTextAsync(_timerRecordsPath, json);
        }

        public async Task<SavedTimerSetting> GetSavedTimerSettingAsync()
        {
            if (!File.Exists(_savedTimerPath))
                return new SavedTimerSetting { DurationSeconds = 300 };

            var json = await File.ReadAllTextAsync(_savedTimerPath);
            return JsonSerializer.Deserialize<SavedTimerSetting>(json) ?? new SavedTimerSetting { DurationSeconds = 300 };
        }

        public async Task SaveTimerSettingAsync(SavedTimerSetting setting)
        {
            setting.LastUpdated = DateTime.Now;
            var json = JsonSerializer.Serialize(setting);
            await File.WriteAllTextAsync(_savedTimerPath, json);
        }

        public async Task<UserProfile> GetUserProfileAsync()
        {
            if (!File.Exists(_userProfilePath))
                return new UserProfile();

            var json = await File.ReadAllTextAsync(_userProfilePath);
            return JsonSerializer.Deserialize<UserProfile>(json) ?? new UserProfile();
        }

        public async Task SaveUserProfileAsync(UserProfile profile)
        {
            var json = JsonSerializer.Serialize(profile);
            await File.WriteAllTextAsync(_userProfilePath, json);
        }
    }
}