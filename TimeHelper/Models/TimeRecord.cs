namespace TimeAssistant.Models
{
    public class TimerRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int DurationSeconds { get; set; }
        public DateTime CreatedAt { get; set; }

        public string DurationDisplay => FormatDuration(DurationSeconds);

        private string FormatDuration(int seconds)
        {
            var timeSpan = TimeSpan.FromSeconds(seconds);
            if (timeSpan.Hours > 0)
                return $"{timeSpan.Hours}小时{timeSpan.Minutes}分钟";
            else if (timeSpan.Minutes > 0)
                return $"{timeSpan.Minutes}分钟{timeSpan.Seconds}秒";
            else
                return $"{timeSpan.Seconds}秒";
        }
    }

    public class SavedTimerSetting
    {
        public int DurationSeconds { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class UserProfile
    {
        public string? AvatarPath { get; set; }
        public string NickName { get; set; } = "时间管理员";
        public string Bio { get; set; } = "专注时间管理";
        public string Theme { get; set; } = "System";
    }
}