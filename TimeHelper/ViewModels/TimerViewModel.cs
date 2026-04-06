using System.Windows.Input;
using TimeAssistant.Models;
using TimeAssistant.Services;

namespace TimeAssistant.ViewModels
{
    public class TimerViewModel : BaseViewModel
    {
        private readonly IDataService _dataService;
        private CancellationTokenSource? _cancellationTokenSource;

        private int _remainingSeconds;
        private int _totalSeconds;
        private bool _isRunning;
        private string _timeDisplay = "00:00:00";
        private int _selectedPresetSeconds;

        public int RemainingSeconds
        {
            get => _remainingSeconds;
            set
            {
                SetProperty(ref _remainingSeconds, value);
                UpdateTimeDisplay();
            }
        }

        public bool IsRunning
        {
            get => _isRunning;
            set => SetProperty(ref _isRunning, value);
        }

        public string TimeDisplay
        {
            get => _timeDisplay;
            set => SetProperty(ref _timeDisplay, value);
        }

        public List<int> PresetTimes { get; } = new() { 60, 300, 600, 1800, 3600 };

        public int SelectedPresetSeconds
        {
            get => _selectedPresetSeconds;
            set
            {
                SetProperty(ref _selectedPresetSeconds, value);
                if (!IsRunning)
                {
                    RemainingSeconds = value;
                    _totalSeconds = value;
                }
            }
        }

        public ICommand StartCommand { get; }
        public ICommand PauseCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand SaveCurrentSettingCommand { get; }

        public TimerViewModel(IDataService dataService)
        {
            _dataService = dataService;

            StartCommand = new Command(StartTimer);
            PauseCommand = new Command(PauseTimer);
            ResetCommand = new Command(ResetTimer);
            SaveCurrentSettingCommand = new Command(SaveCurrentSetting);

            LoadSavedSetting();
        }

        private async void LoadSavedSetting()
        {
            var setting = await _dataService.GetSavedTimerSettingAsync();
            SelectedPresetSeconds = setting.DurationSeconds;
            _totalSeconds = setting.DurationSeconds;
        }

        private async void SaveCurrentSetting()
        {
            var setting = new SavedTimerSetting
            {
                DurationSeconds = SelectedPresetSeconds,
                LastUpdated = DateTime.Now
            };
            await _dataService.SaveTimerSettingAsync(setting);
            await Application.Current!.MainPage!.DisplayAlert("成功", "倒计时设置已保存", "确定");
        }

        private void StartTimer()
        {
            if (IsRunning) return;
            if (RemainingSeconds <= 0)
            {
                ResetTimer();
                return;
            }

            IsRunning = true;
            _cancellationTokenSource = new CancellationTokenSource();
            RunTimer(_cancellationTokenSource.Token);
        }

        private async void RunTimer(CancellationToken token)
        {
            try
            {
                while (RemainingSeconds > 0 && !token.IsCancellationRequested)
                {
                    await Task.Delay(1000, token);
                    RemainingSeconds--;
                }

                if (RemainingSeconds == 0 && !token.IsCancellationRequested)
                {
                    await TimerCompleted();
                }
            }
            catch (TaskCanceledException)
            {
                // 正常取消
            }
            finally
            {
                IsRunning = false;
            }
        }

        private async Task TimerCompleted()
        {
            var record = new TimerRecord
            {
                Date = DateTime.Now,
                DurationSeconds = _totalSeconds
            };
            await _dataService.SaveTimerRecordAsync(record);
            await Application.Current!.MainPage!.DisplayAlert("倒计时结束", "时间到！", "确定");
        }

        private void PauseTimer()
        {
            if (!IsRunning) return;
            _cancellationTokenSource?.Cancel();
            IsRunning = false;
        }

        private void ResetTimer()
        {
            PauseTimer();
            RemainingSeconds = SelectedPresetSeconds;
            _totalSeconds = SelectedPresetSeconds;
        }

        private void UpdateTimeDisplay()
        {
            var timeSpan = TimeSpan.FromSeconds(RemainingSeconds);
            TimeDisplay = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
        }
    }
}