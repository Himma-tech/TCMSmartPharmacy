using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using TCMSmartPharmacy.Models;
using TCMSmartPharmacy.Services;

namespace TCMSmartPharmacy.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ModbusService _modbusService;
        //private readonly ConfigurationService _configService;
        private readonly DispatcherTimer _slideTimer;       
        private ObservableCollection<BitmapImage> _slideImages;
        private BitmapImage _currentSlideImage;
        private int _currentSlideIndex;
        private string _systemTitle;
        private string _statusMessage;
        private ObservableCollection<DeviceModel> _devices;

        public MainViewModel()
        {
            _modbusService = new ModbusService();
            //_configService = new ConfigurationService();
            _slideTimer = new DispatcherTimer();

            InitializeCommands();
            InitializeSlideShow();
            LoadConfiguration();

            SystemTitle = "中医药智能药房管理系统";
            StatusMessage = "系统就绪";
        }

        #region Properties

        public ObservableCollection<BitmapImage> SlideImages
        {
            get => _slideImages;
            set => SetProperty(ref _slideImages, value, nameof(SlideImages));
        }

        public BitmapImage CurrentSlideImage
        {
            get => _currentSlideImage;
            set => SetProperty(ref _currentSlideImage, value, nameof(CurrentSlideImage));
        }

        public int CurrentSlideIndex
        {
            get => _currentSlideIndex;
            set => SetProperty(ref _currentSlideIndex, value, nameof(CurrentSlideIndex));
        }

        public string SystemTitle
        {
            get => _systemTitle;
            set => SetProperty(ref _systemTitle, value, nameof(SystemTitle));
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value, nameof(StatusMessage));
        }

        public ObservableCollection<DeviceModel> Devices
        {
            get => _devices;
            set => SetProperty(ref _devices, value, nameof(Devices));
        }

        #endregion

        #region Commands

        public ICommand StartSystemCommand { get; private set; }
        public ICommand StopSystemCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }
        public ICommand SettingsCommand { get; private set; }
        public ICommand ReviewStationCommand { get; private set; }
        public ICommand SupplementStationCommand { get; private set; }
        private void InitializeCommands()
        {
            StartSystemCommand = new RelayCommand(StartSystem);
            StopSystemCommand = new RelayCommand(StopSystem);
            RefreshCommand = new RelayCommand(RefreshData);
            SettingsCommand = new RelayCommand(OpenSettings);
            StartSystemCommand = new RelayCommand(StartSystem);
            StopSystemCommand = new RelayCommand(StopSystem);
            RefreshCommand = new RelayCommand(RefreshData);
            SettingsCommand = new RelayCommand(OpenSettings);
            ReviewStationCommand = new RelayCommand(OpenReviewStation);
            SupplementStationCommand = new RelayCommand(OpenSupplementStation);
        }

        #endregion

        #region Methods

        private void InitializeSlideShow()
        {
            SlideImages = new ObservableCollection<BitmapImage>();
            LoadSlideImages();

            if (SlideImages.Count > 0)
            {
                CurrentSlideIndex = 0;
                CurrentSlideImage = SlideImages[0];

                _slideTimer.Interval = TimeSpan.FromSeconds(3); // 3秒切换一次
                _slideTimer.Tick += SlideTimer_Tick;
                _slideTimer.Start();
            }
        }

        private void LoadSlideImages()
        {
            try
            {
                string imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");

                for (int i = 1; i <= 7; i++)
                {
                    string imagePath = Path.Combine(imagesPath, $"image{i}.png");
                    if (File.Exists(imagePath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        SlideImages.Add(bitmap);
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载图片失败: {ex.Message}";
            }
        }

        private void SlideTimer_Tick(object sender, EventArgs e)
        {
            if (SlideImages.Count > 0)
            {
                CurrentSlideIndex = (CurrentSlideIndex + 1) % SlideImages.Count;
                CurrentSlideImage = SlideImages[CurrentSlideIndex];
            }
        }

        private void LoadConfiguration()
        {
            try
            {
                Devices = new ObservableCollection<DeviceModel>
                {
                    new DeviceModel { Name = "复核台设备", IpAddress = "192.168.1.100", Port = 502 },
                    new DeviceModel { Name = "补缺台设备", IpAddress = "192.168.1.101", Port = 502 }
                };
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载配置失败: {ex.Message}";
            }
        }
        private void OpenReviewStation()
        {
            StatusMessage = "打开复核台操作界面";
            // 这里可以打开复核台的具体操作窗口
        }

        private void OpenSupplementStation()
        {
            StatusMessage = "打开补缺台操作界面";
            // 这里可以打开补缺台的具体操作窗口
        }
        private void StartSystem()
        {
            try
            {
                // 启动系统逻辑
                StatusMessage = "系统启动中...";

                foreach (var device in Devices)
                {
                    _modbusService.Connect(device.IpAddress, device.Port);
                    device.IsConnected = true;
                }

                StatusMessage = "系统运行中";
            }
            catch (Exception ex)
            {
                StatusMessage = $"系统启动失败: {ex.Message}";
            }
        }

        private void StopSystem()
        {
            try
            {
                StatusMessage = "系统停止中...";

                foreach (var device in Devices)
                {
                    device.IsConnected = false;
                }

                _modbusService.Disconnect();
                StatusMessage = "系统已停止";
            }
            catch (Exception ex)
            {
                StatusMessage = $"系统停止失败: {ex.Message}";
            }
        }

        private void RefreshData()
        {
            StatusMessage = "刷新数据中...";
            // 刷新数据逻辑
            StatusMessage = "数据刷新完成";
        }

        private void OpenSettings()
        {
            // 打开设置窗口
            StatusMessage = "打开系统设置";
        }

        #endregion
    }

    // 简单的RelayCommand实现
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();
    }
}
