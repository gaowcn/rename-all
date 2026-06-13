using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace renameAll;

/// <summary>
/// 批量重命名工具主窗口
/// </summary>
public partial class MainWindow : Window
{
    // 文件列表
    private List<FileInfo> _files = new();
    private List<FileRenameItem> _previewItems = new();
    
    // 文件类型输入延迟刷新计时器
    private System.Windows.Threading.DispatcherTimer? _fileTypeRefreshTimer;

    // 常见文件类型（包含自定义选项提示）
    private readonly string[] _commonFileTypes = new[]
    {
        "全部文件",
        "jpg", "jpeg", "png", "gif", "bmp", "ico",
        "doc", "docx", "xls", "xlsx", "ppt", "pptx", "pdf",
        "txt", "rtf", "csv",
        "mp3", "mp4", "avi", "mkv", "wav",
        "zip", "rar", "7z",
        "exe", "msi"
    };

    public MainWindow()
    {
        InitializeComponent();
        InitializeControls();
    }

    /// <summary>
    /// 初始化控件
    /// </summary>
    private void InitializeControls()
    {
        // 初始化文件类型下拉框（可编辑，支持自定义输入）
        cboFileType.ItemsSource = _commonFileTypes;
        cboFileType.SelectedIndex = 0;

        // 初始化文件类型延迟刷新计时器
        _fileTypeRefreshTimer = new System.Windows.Threading.DispatcherTimer();
        _fileTypeRefreshTimer.Interval = TimeSpan.FromMilliseconds(500); // 500毫秒延迟
        _fileTypeRefreshTimer.Tick += FileTypeRefreshTimer_Tick;

        // 设置作者信息
        txtQQ.Text = "513342847";
        txtEmail.Text = "gaow_tools@163.com";

        // 加载二维码图片
        LoadQrCodeImages();
    }

    /// <summary>
    /// 微信二维码点击放大
    /// </summary>
    private void imgWeChat_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        ShowImageDialog(imgWeChat, "微信收款码");
    }

    /// <summary>
    /// QQ二维码点击放大
    /// </summary>
    private void imgQQ_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        ShowImageDialog(imgQQ, "QQ收款码");
    }

    /// <summary>
    /// 显示图片放大对话框
    /// </summary>
    private void ShowImageDialog(System.Windows.Controls.Image sourceImage, string title)
    {
        if (sourceImage.Source == null) return;

        var dialog = new System.Windows.Window
        {
            Title = title,
            Width = 400,
            Height = 450,
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
            Owner = this,
            Background = System.Windows.Media.Brushes.White
        };

        var image = new System.Windows.Controls.Image
        {
            Source = sourceImage.Source,
            Stretch = System.Windows.Media.Stretch.Uniform,
            Margin = new Thickness(20)
        };

        dialog.Content = image;
        dialog.ShowDialog();
    }

    /// <summary>
    /// QQ号点击复制
    /// </summary>
    private void txtQQ_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        try
        {
            System.Windows.Clipboard.SetText(txtQQ.Text);
            System.Windows.MessageBox.Show($"QQ号已复制到剪贴板：{txtQQ.Text}", "复制成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch
        {
            // 忽略复制失败
        }
    }

    /// <summary>
    /// 邮箱点击复制
    /// </summary>
    private void txtEmail_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        try
        {
            System.Windows.Clipboard.SetText(txtEmail.Text);
            System.Windows.MessageBox.Show($"邮箱已复制到剪贴板：{txtEmail.Text}", "复制成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch
        {
            // 忽略复制失败
        }
    }

    /// <summary>
    /// 文件类型延迟刷新计时器触发事件
    /// </summary>
    private void FileTypeRefreshTimer_Tick(object? sender, EventArgs e)
    {
        _fileTypeRefreshTimer?.Stop();
        if (!string.IsNullOrEmpty(txtFolderPath.Text))
        {
            LoadFiles();
            GeneratePreview();
        }
    }

    /// <summary>
    /// 加载二维码图片
    /// </summary>
    private void LoadQrCodeImages()
    {
        try
        {
            var qqUri = new Uri("pack://application:,,,/Resources/QQ.jpg");
            var wechatUri = new Uri("pack://application:,,,/Resources/WX.jpg");

            try
            {
                imgQQ.Source = new System.Windows.Media.Imaging.BitmapImage(qqUri);
            }
            catch
            {
                imgQQ.Source = CreatePlaceholderImage("QQ收款码");
            }

            try
            {
                imgWeChat.Source = new System.Windows.Media.Imaging.BitmapImage(wechatUri);
            }
            catch
            {
                imgWeChat.Source = CreatePlaceholderImage("微信收款码");
            }
        }
        catch
        {
            // 忽略加载错误
        }
    }

    /// <summary>
    /// 创建占位图片
    /// </summary>
    private System.Windows.Media.Imaging.BitmapSource CreatePlaceholderImage(string text)
    {
        int width = 150;
        int height = 150;

        var visual = new System.Windows.Media.DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(System.Windows.Media.Brushes.LightGray, null, new Rect(0, 0, width, height));
            dc.DrawRectangle(null, new System.Windows.Media.Pen(System.Windows.Media.Brushes.Gray, 2), new Rect(1, 1, width - 2, height - 2));

            var formattedText = new System.Windows.Media.FormattedText(
                text,
                System.Globalization.CultureInfo.CurrentCulture,
                System.Windows.FlowDirection.LeftToRight,
                new System.Windows.Media.Typeface("Microsoft YaHei"),
                14,
                System.Windows.Media.Brushes.DarkGray,
                1.0);

            var textPos = new Point((width - formattedText.Width) / 2, (height - formattedText.Height) / 2);
            dc.DrawText(formattedText, textPos);
        }

        var renderTarget = new System.Windows.Media.Imaging.RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        renderTarget.Render(visual);
        renderTarget.Freeze();

        return renderTarget;
    }

    /// <summary>
    /// 选择文件夹按钮点击事件
    /// </summary>
    private void btnSelectFolder_Click(object sender, RoutedEventArgs e)
    {
        using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
        {
            dialog.Description = "选择要重命名文件的文件夹";
            dialog.ShowNewFolderButton = true;
            
            // 设置初始目录为当前选择的路径
            if (!string.IsNullOrEmpty(txtFolderPath.Text) && Directory.Exists(txtFolderPath.Text))
            {
                dialog.SelectedPath = txtFolderPath.Text;
            }

            // 显示对话框
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtFolderPath.Text = dialog.SelectedPath;
                LoadFiles();
                UpdateButtonStates();
                GeneratePreview(true);  // 选择文件夹后自动生成预览
            }
        }
    }

    /// <summary>
    /// 获取当前选中的文件类型（支持自定义输入）
    /// </summary>
    private string GetSelectedFileType()
    {
        string type = cboFileType.Text.Trim();
        if (string.IsNullOrEmpty(type))
        {
            return "全部文件";
        }
        return type;
    }

    /// <summary>
    /// 加载文件列表
    /// </summary>
    private void LoadFiles()
    {
        if (string.IsNullOrEmpty(txtFolderPath.Text) || !Directory.Exists(txtFolderPath.Text))
        {
            return;
        }

        try
        {
            var selectedType = GetSelectedFileType();
            string searchPattern = selectedType == "全部文件" ? "*" : $"*.{selectedType}";

            var directory = new DirectoryInfo(txtFolderPath.Text);
            _files = directory.GetFiles(searchPattern)
                .Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden) && !f.Attributes.HasFlag(FileAttributes.System))
                .OrderBy(f => f.Name, new NaturalStringComparer())
                .ToList();

            UpdateStatus($"已加载 {_files.Count} 个文件");
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载文件失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// 文件类型下拉框回车事件（支持自定义输入后按回车确认）
    /// </summary>
    private void cboFileType_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        // 每次按键后启动延迟刷新计时器
        _fileTypeRefreshTimer?.Stop();
        _fileTypeRefreshTimer?.Start();
        
        if (e.Key == Key.Enter)
        {
            _fileTypeRefreshTimer?.Stop();
            if (!string.IsNullOrEmpty(txtFolderPath.Text))
            {
                LoadFiles();
                GeneratePreview();
            }
            e.Handled = true;
        }
    }

    /// <summary>
    /// 修改后缀复选框变更事件
    /// </summary>
    private void chkChangeExt_CheckedChanged(object sender, RoutedEventArgs e)
    {
        bool isChecked = chkChangeExt.IsChecked == true;
        lblNewExt.Visibility = isChecked ? Visibility.Visible : Visibility.Collapsed;
        txtNewExt.Visibility = isChecked ? Visibility.Visible : Visibility.Collapsed;

        if (_files.Count > 0)
        {
            GeneratePreview();
        }
    }

    /// <summary>
    /// 序号位数输入验证（只允许数字）
    /// </summary>
    private void txtDigitCount_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
    }

    /// <summary>
    /// 刷新预览按钮点击事件（重新加载文件并生成预览）
    /// </summary>
    private void btnPreview_Click(object sender, RoutedEventArgs e)
    {
        LoadFiles();
        GeneratePreview(true);
    }

    /// <summary>
    /// 生成预览
    /// </summary>
    /// <param name="validateOnly">是否仅验证（用于预览按钮点击）</param>
    private void GeneratePreview(bool validateOnly = false)
    {
        if (_files.Count == 0)
        {
            lvFiles.ItemsSource = null;
            return;
        }

        string template = txtTemplateName.Text.Trim();
        if (string.IsNullOrEmpty(template))
        {
            if (validateOnly)
            {
                System.Windows.MessageBox.Show("请输入文件名模板", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return;
        }

        if (!template.Contains("{n}"))
        {
            if (validateOnly)
            {
                System.Windows.MessageBox.Show("文件名模板必须包含 {n} 占位符", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return;
        }

        // 序号位数：不填则默认为0，表示不填充零（从1开始无固定位数）
        int digitCount = 0;
        string digitText = txtDigitCount.Text.Trim();
        if (!string.IsNullOrEmpty(digitText))
        {
            if (!int.TryParse(digitText, out digitCount) || digitCount < 1 || digitCount > 8)
            {
                if (validateOnly)
                {
                    System.Windows.MessageBox.Show("序号位数必须是1-8之间的整数，或留空不填充", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                return;
            }
        }

        bool changeExt = chkChangeExt.IsChecked == true;
        string newExt = txtNewExt.Text.Trim();
        if (changeExt && string.IsNullOrEmpty(newExt))
        {
            if (validateOnly)
            {
                System.Windows.MessageBox.Show("请输入新后缀", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return;
        }

        // 确保新后缀以点开头
        if (changeExt && !newExt.StartsWith("."))
        {
            newExt = "." + newExt;
        }

        _previewItems = new List<FileRenameItem>();
        var usedNames = new HashSet<string>();

        for (int i = 0; i < _files.Count; i++)
        {
            var file = _files[i];
            int index = i + 1;

            // 序号：不填位数则直接显示数字，填了则填充零
            string indexStr = digitCount > 0 ? index.ToString().PadLeft(digitCount, '0') : index.ToString();

            string newName = template.Replace("{n}", indexStr);
            string extension = changeExt ? newExt : file.Extension;
            newName = newName + extension;

            string fullPath = Path.Combine(file.DirectoryName!, newName);

            string status = "待处理";

            // 检查文件名是否重复
            if (usedNames.Contains(newName.ToLower()))
            {
                status = "文件名重复";
            }
            else if (File.Exists(fullPath) && fullPath.ToLower() != file.FullName.ToLower())
            {
                status = "目标文件已存在";
            }

            usedNames.Add(newName.ToLower());

            _previewItems.Add(new FileRenameItem
            {
                Index = index,
                OldName = file.Name,
                NewName = newName,
                Status = status,
                FullPath = file.FullName,
                NewFullPath = fullPath
            });
        }

        lvFiles.ItemsSource = _previewItems;
    }

    /// <summary>
    /// 开始重命名按钮点击事件
    /// </summary>
    private async void btnRename_Click(object sender, RoutedEventArgs e)
    {
        if (_previewItems.Count == 0)
        {
            GeneratePreview();
            if (_previewItems.Count == 0) return;
        }

        // 检查是否有重复文件名
        var duplicates = _previewItems.Where(x => x.Status == "文件名重复" || x.Status == "目标文件已存在").ToList();
        if (duplicates.Count > 0)
        {
            var result = System.Windows.MessageBox.Show(
                $"存在 {duplicates.Count} 个文件名冲突，这些文件将被跳过。\n是否继续处理其他文件？",
                "文件名冲突",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;
        }

        // 禁用按钮
        btnRename.IsEnabled = false;
        btnPreview.IsEnabled = false;
        btnSelectFolder.IsEnabled = false;

        pbProgress.Value = 0;
        pbProgress.Maximum = _previewItems.Count;

        int successCount = 0;
        int skipCount = 0;
        int errorCount = 0;

        await Task.Run(() =>
        {
            for (int i = 0; i < _previewItems.Count; i++)
            {
                var item = _previewItems[i];

                // 更新进度
                Dispatcher.Invoke(() =>
                {
                    pbProgress.Value = i + 1;
                    UpdateStatus($"正在处理: {item.OldName}");
                });

                // 跳过有问题的文件
                if (item.Status != "待处理")
                {
                    skipCount++;
                    continue;
                }

                try
                {
                    // 检查源文件是否存在
                    if (!File.Exists(item.FullPath))
                    {
                        item.Status = "源文件不存在";
                        errorCount++;
                        continue;
                    }

                    // 检查目标文件是否已存在
                    if (File.Exists(item.NewFullPath) && item.NewFullPath.ToLower() != item.FullPath.ToLower())
                    {
                        item.Status = "目标文件已存在";
                        skipCount++;
                        continue;
                    }

                    // 执行重命名
                    File.Move(item.FullPath, item.NewFullPath);
                    item.Status = "成功";
                    successCount++;
                }
                catch (Exception ex)
                {
                    item.Status = $"失败: {ex.Message}";
                    errorCount++;
                }

                // 小延迟以显示进度
                Thread.Sleep(50);
            }
        });

        // 刷新列表显示
        lvFiles.Items.Refresh();

        // 显示结果
        UpdateStatus($"完成！成功: {successCount}, 跳过: {skipCount}, 失败: {errorCount}");
        System.Windows.MessageBox.Show(
            $"重命名完成！\n成功: {successCount}\n跳过: {skipCount}\n失败: {errorCount}",
            "完成",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        // 重新加载文件列表
        LoadFiles();
        GeneratePreview();

        // 恢复按钮
        UpdateButtonStates();
        btnSelectFolder.IsEnabled = true;
    }

    /// <summary>
    /// 文件类型选择变化事件（立即生效）
    /// </summary>
    private void cboFileType_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(txtFolderPath.Text))
        {
            LoadFiles();
            GeneratePreview();
        }
    }

    /// <summary>
    /// 文件类型输入框失去焦点事件（立即生效，支持自定义输入）
    /// </summary>
    private void cboFileType_LostFocus(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(txtFolderPath.Text))
        {
            LoadFiles();
            GeneratePreview();
        }
    }

    /// <summary>
    /// 序号位数变化事件（立即生效）
    /// </summary>
    private void txtDigitCount_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_files.Count > 0)
        {
            GeneratePreview();
        }
    }

    /// <summary>
    /// 文件名模板变化事件（立即生效）
    /// </summary>
    private void txtTemplateName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_files.Count > 0)
        {
            GeneratePreview();
        }
    }

    /// <summary>
    /// 新后缀变化事件（立即生效）
    /// </summary>
    private void txtNewExt_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_files.Count > 0 && chkChangeExt.IsChecked == true)
        {
            GeneratePreview();
        }
    }

    /// <summary>
    /// 使用说明按钮点击事件
    /// </summary>
    private void btnHelp_Click(object sender, RoutedEventArgs e)
    {
        var helpWindow = new HelpWindow();
        helpWindow.Owner = this;
        helpWindow.ShowDialog();
    }

    /// <summary>
    /// 更新状态文本
    /// </summary>
    private void UpdateStatus(string message)
    {
        lblStatus.Text = message;
    }

    /// <summary>
    /// 更新按钮状态
    /// </summary>
    private void UpdateButtonStates()
    {
        bool hasFiles = _files.Count > 0;
        btnPreview.IsEnabled = hasFiles;
        btnRename.IsEnabled = hasFiles;
    }
}

/// <summary>
/// 文件重命名项
/// </summary>
public class FileRenameItem
{
    public int Index { get; set; }
    public string OldName { get; set; } = "";
    public string NewName { get; set; } = "";
    public string Status { get; set; } = "";
    public string FullPath { get; set; } = "";
    public string NewFullPath { get; set; } = "";
}

/// <summary>
/// 自然字符串比较器（用于文件名排序）
/// </summary>
public class NaturalStringComparer : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        // 使用Windows默认的字符串比较方式
        return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
    }
}
