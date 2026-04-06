using System.Windows.Input;
using TimeAssistant.Models;
using TimeAssistant.Services;

namespace TimeAssistant.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly IDataService _dataService;

        private string? _avatarPath;
        private string _nickName = string.Empty;
        private string _bio = string.Empty;
        private string _selectedTheme = string.Empty;

        public string? AvatarPath
        {
            get => _avatarPath;
            set => SetProperty(ref _avatarPath, value);
        }

        public string NickName
        {
            get => _nickName;
            set => SetProperty(ref _nickName, value);
        }

        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }

        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                SetProperty(ref _selectedTheme, value);
                ApplyTheme();
            }
        }

        public List<string> Themes { get; } = new() { "浅色", "深色", "跟随系统" };

        public ICommand ChangeAvatarCommand { get; }
        public ICommand SaveProfileCommand { get; }

        public SettingsViewModel(IDataService dataService)
        {
            _dataService = dataService;

            ChangeAvatarCommand = new Command(ChangeAvatar);
            SaveProfileCommand = new Command(SaveProfile);

            LoadProfile();
        }

        private async void LoadProfile()
        {
            var profile = await _dataService.GetUserProfileAsync();
            AvatarPath = profile.AvatarPath;
            NickName = profile.NickName;
            Bio = profile.Bio;
            SelectedTheme = profile.Theme;
        }

        private async void SaveProfile()
        {
            var profile = new UserProfile
            {
                AvatarPath = AvatarPath,
                NickName = NickName,
                Bio = Bio,
                Theme = SelectedTheme
            };
            await _dataService.SaveUserProfileAsync(profile);
            await Application.Current!.MainPage!.DisplayAlert("成功", "个人资料已保存", "确定");
        }

        private async void ChangeAvatar()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "选择头像",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    var destinationPath = Path.Combine(FileSystem.AppDataDirectory, "avatar.jpg");
                    using var stream = await result.OpenReadAsync();
                    using var fileStream = File.Create(destinationPath);
                    await stream.CopyToAsync(fileStream);

                    AvatarPath = destinationPath;
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("错误", $"选择图片失败: {ex.Message}", "确定");
            }
        }

        private void ApplyTheme()
        {
            switch (SelectedTheme)
            {
                case "浅色":
                    Application.Current!.UserAppTheme = AppTheme.Light;
                    break;
                case "深色":
                    Application.Current!.UserAppTheme = AppTheme.Dark;
                    break;
                default:
                    Application.Current!.UserAppTheme = AppTheme.Unspecified;
                    break;
            }
        }
    }
}