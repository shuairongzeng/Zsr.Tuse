using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Zsr.Tuse.UI.Models
{
    /// <summary>
    /// 表示图片列表中的一个图片项
    /// </summary>
    public class ImageItem : INotifyPropertyChanged
    {
        private string _name;
        private string _imagePath;
        private DateTime _createdTime;
        private long _fileSize;
        private bool _isLoading;
        private bool _loadFailed;
        
        /// <summary>
        /// 图片名称
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }
        
        /// <summary>
        /// 图片文件路径
        /// </summary>
        public string ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged();
                }
            }
        }
        
        /// <summary>
        /// 图片创建时间
        /// </summary>
        public DateTime CreatedTime
        {
            get => _createdTime;
            set
            {
                if (_createdTime != value)
                {
                    _createdTime = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CreatedTimeText));
                }
            }
        }
        
        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long FileSize
        {
            get => _fileSize;
            set
            {
                if (_fileSize != value)
                {
                    _fileSize = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FileSizeText));
                }
            }
        }
        
        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }
        
        /// <summary>
        /// 加载是否失败
        /// </summary>
        public bool LoadFailed
        {
            get => _loadFailed;
            set
            {
                if (_loadFailed != value)
                {
                    _loadFailed = value;
                    OnPropertyChanged();
                }
            }
        }
        
        /// <summary>
        /// 格式化的创建时间文本
        /// </summary>
        public string CreatedTimeText => CreatedTime.ToString("yyyy-MM-dd HH:mm:ss");
        
        /// <summary>
        /// 格式化的文件大小文本
        /// </summary>
        public string FileSizeText
        {
            get
            {
                if (FileSize < 1024)
                    return $"{FileSize} B";
                if (FileSize < 1024 * 1024)
                    return $"{FileSize / 1024.0:F1} KB";
                if (FileSize < 1024 * 1024 * 1024)
                    return $"{FileSize / (1024.0 * 1024.0):F1} MB";
                return $"{FileSize / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }
        }
        
        /// <summary>
        /// 显示名称，用于UI绑定
        /// </summary>
        public string DisplayName => string.IsNullOrEmpty(Name) 
            ? System.IO.Path.GetFileNameWithoutExtension(ImagePath) 
            : Name;
        
        public event PropertyChangedEventHandler PropertyChanged;
        
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        public override string ToString()
        {
            return DisplayName;
        }
        
        public override bool Equals(object obj)
        {
            if (obj is ImageItem other)
            {
                return string.Equals(ImagePath, other.ImagePath, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
        
        public override int GetHashCode()
        {
            return ImagePath?.GetHashCode(StringComparison.OrdinalIgnoreCase) ?? 0;
        }
    }
}