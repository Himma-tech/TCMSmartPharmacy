using HandyControl.Tools;
using System;
using System.Windows;
namespace TCMSmartPharmacy
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 设置语言
            ConfigHelper.Instance.SetLang("zh-cn");

            // 加载主题资源
            Application.Current.Resources.MergedDictionaries.Add(
                new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml")
                });
        }
    }
}
