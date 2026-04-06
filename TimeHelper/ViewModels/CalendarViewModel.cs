using System.Windows.Input;
using TimeAssistant.Models;
using TimeAssistant.Services;

using Systeusing System.Collections.ObjectModel;
using System.Windows.Input;
using TimeAssistant.Models;
using TimeAssistant.Services;

namespace TimeAssistant.ViewModels
{
    public class CalendarViewModel : BaseViewModel
    {
        private readonly IDataService _dataService;

        private DateTime _currentMonth;
        private List<DateTime> _daysInMonth = new();
        private Dictionary<DateTime, List<TimerRecord>> _recordsByDate = new();
        private TimerRecord? _selectedDayRecord;
        private bool _isDetailVisible;

        public DateTime CurrentMonth
        {
            get => _currentMonth;
            set
            {
                SetProperty(ref _currentMonth, value);
                LoadMonthData();
            }
        }

        public List<DateTime> DaysInMonth
        {
            get => _daysInMonth;
            set => SetProperty(ref _daysInMonth, value);
        }

        public Dictionary<DateTime, List<TimerRecord>> RecordsByDate
        {
            get => _recordsByDate;
            set => SetProperty(ref _recordsByDate, value);
        }

        public TimerRecord? SelectedDayRecord
        {
            get => _selectedDayRecord;
            set => SetProperty(ref _selectedDayRecord, value);
        }

        public bool IsDetailVisible
        {
            get => _isDetailVisible;
            set => SetProperty(ref _isDetailVisible, value);
        }

        public ICommand SelectDateCommand { get; }
        public ICommand PreviousMonthCommand { get; }
        public ICommand NextMonthCommand { get; }
        public ICommand CloseDetailCommand { get; }

        public CalendarViewModel(IDataService dataService)
        {
            _dataService = dataService;
            CurrentMonth = DateTime.Now;

            SelectDateCommand = new Command<DateTime>(SelectDate);
            PreviousMonthCommand = new Command(PreviousMonth);
            NextMonthCommand = new Command(NextMonth);
            CloseDetailCommand = new Command(() => IsDetailVisible = false);
        }

        private async void LoadMonthData()
        {
            var firstDay = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            var daysInMonth = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);

            DaysInMonth = Enumerable.Range(0, daysInMonth)
                .Select(i => firstDay.AddDays(i))
                .ToList();

            var allRecords = await _dataService.GetTimerRecordsAsync();
            RecordsByDate = allRecords
                .Where(r => r.Date.Year == CurrentMonth.Year && r.Date.Month == CurrentMonth.Month)
                .GroupBy(r => r.Date.Date)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        private async void SelectDate(DateTime date)
        {
            var records = await _dataService.GetTimerRecordsByDateAsync(date);
            if (records.Any())
            {
                SelectedDayRecord = records.First();
                IsDetailVisible = true;
            }
        }

        private void PreviousMonth()
        {
            CurrentMonth = CurrentMonth.AddMonths(-1);
        }

        private void NextMonth()
        {
            CurrentMonth = CurrentMonth.AddMonths(1);
        }

        public bool HasRecordOnDate(DateTime date)
        {
            return RecordsByDate?.ContainsKey(date) == true;
        }

        public string GetRecordsSummary(DateTime date)
        {
            if (RecordsByDate?.TryGetValue(date, out var records) == true)
            {
                var totalSeconds = records.Sum(r => r.DurationSeconds);
                var totalMinutes = totalSeconds / 60;
                return $"{totalMinutes}分钟";
            }
            return "";
        }
    }
}