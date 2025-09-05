using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using HandyControl.Controls;

namespace Zsr.Tuse.UI.Dialogs;

public partial class RegionSelectorDialog : BlurWindow
{
    private bool _isSelecting;
    private System.Windows.Point _startPoint;
    private Rectangle _selectedRegion;

    public Rectangle SelectedRegion => _selectedRegion;
    public bool IsSelecting => _isSelecting;
    public System.Windows.Shapes.Rectangle SelectionRectangle => (System.Windows.Shapes.Rectangle)FindName("SelectionRect");

    public RegionSelectorDialog()
    {
        InitializeComponent();
        _selectedRegion = Rectangle.Empty;
        SetupFullScreenOverlay();
    }

    private void SetupFullScreenOverlay()
    {
        // 设置窗口覆盖所有屏幕
        var totalBounds = GetVirtualScreenBounds();
        Left = totalBounds.Left;
        Top = totalBounds.Top;
        Width = totalBounds.Width;
        Height = totalBounds.Height;
    }

    private System.Windows.Rect GetVirtualScreenBounds()
    {
        var left = SystemParameters.VirtualScreenLeft;
        var top = SystemParameters.VirtualScreenTop;
        var width = SystemParameters.VirtualScreenWidth;
        var height = SystemParameters.VirtualScreenHeight;
        
        return new System.Windows.Rect(left, top, width, height);
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                CancelSelection();
                break;
            case Key.Enter:
                if (_isSelecting)
                {
                    FinishSelection();
                }
                break;
        }
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            var position = e.GetPosition(this);
            StartSelection(position);
            CaptureMouse();
        }
        else if (e.ChangedButton == MouseButton.Right)
        {
            CancelSelection();
        }
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_isSelecting)
        {
            var currentPosition = e.GetPosition(this);
            UpdateSelection(currentPosition);
        }
    }

    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && _isSelecting)
        {
            ReleaseMouseCapture();
            FinishSelection();
        }
    }

    public void StartSelection(System.Windows.Point startPoint)
    {
        _isSelecting = true;
        _startPoint = startPoint;
        
        SelectionRectangle.Visibility = Visibility.Visible;
        var infoPanel = (Card)FindName("InfoPanel");
        if (infoPanel != null) infoPanel.Visibility = Visibility.Visible;
        
        UpdateSelection(startPoint);
    }

    public void UpdateSelection(System.Windows.Point currentPoint)
    {
        if (!_isSelecting) return;

        // 计算选择矩形的位置和大小
        var left = Math.Min(_startPoint.X, currentPoint.X);
        var top = Math.Min(_startPoint.Y, currentPoint.Y);
        var width = Math.Abs(currentPoint.X - _startPoint.X);
        var height = Math.Abs(currentPoint.Y - _startPoint.Y);

        // 更新选择矩形的位置
        Canvas.SetLeft(SelectionRectangle, left);
        Canvas.SetTop(SelectionRectangle, top);
        SelectionRectangle.Width = width;
        SelectionRectangle.Height = height;

        // 更新坐标信息
        var coordText = (TextBlock)FindName("CoordinateText");
        if (coordText != null) 
            coordText.Text = $"位置: ({left:F0}, {top:F0})  大小: {width:F0} × {height:F0}";
        
        // 更新内部区域记录
        _selectedRegion = new Rectangle((int)left, (int)top, (int)width, (int)height);
        
    }

    public bool FinishSelection()
    {
        if (!_isSelecting) return false;
        
        _isSelecting = false;
        
        // 如果选择区域太小，取消选择
        if (_selectedRegion.Width < 5 || _selectedRegion.Height < 5)
        {
            CancelSelection();
            return false;
        }
        
        DialogResult = true;
        Close();
        return true;
    }

    public void CancelSelection()
    {
        _isSelecting = false;
        _selectedRegion = Rectangle.Empty;
        DialogResult = false;
        Close();
    }

}