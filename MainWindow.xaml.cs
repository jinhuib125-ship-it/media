using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Media.Core;
using System;
using WinRT.Interop;

namespace App29
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private async void OpenFileButton_Click(object sender, RoutedEventArgs e)
        {
            // 파일 선택 다이얼로그
            var picker = new FileOpenPicker();

            // WinUI3에서 필요한 초기화
            var hwnd = WindowNative.GetWindowHandle(this);
            InitializeWithWindow.Initialize(picker, hwnd);

            // 비디오 파일 필터
            picker.FileTypeFilter.Add(".mp4");
            picker.FileTypeFilter.Add(".avi");
            picker.FileTypeFilter.Add(".mkv");
            picker.FileTypeFilter.Add(".wmv");
            picker.FileTypeFilter.Add(".mov");

            // 파일 선택
            StorageFile file = await picker.PickSingleFileAsync();

            if (file != null)
            {
                // 파일 이름 표시
                FileNameText.Text = file.Name;

                // MediaPlayerElement에 파일 설정
                var mediaSource = MediaSource.CreateFromStorageFile(file);
                mediaPlayer.Source = mediaSource;
                mediaPlayer.MediaPlayer.Play();
            }
        }
    }
}