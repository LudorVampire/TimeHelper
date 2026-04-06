using TimeAssistant.Views;

namespace TimeAssistant
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new TabbedPage
            {
                Children =
                {
                    new TimerPage { Title = "倒计时", IconImageSource = "timer_icon.png" },
                    new CalendarPage { Title = "日历", IconImageSource = "calendar_icon.png" },
                    new SettingsPage { Title = "我的", IconImageSource = "settings_icon.png" }
                }
            };
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}