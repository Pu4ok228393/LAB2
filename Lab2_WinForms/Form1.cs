using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Lab2_WinForms;

public sealed class Form1 : Form
{
    private readonly NumericUpDown numWidth = new() { Minimum = 100, Maximum = 3000, Value = 600, Width = 75 };
    private readonly NumericUpDown numHeight = new() { Minimum = 100, Maximum = 3000, Value = 450, Width = 75 };
    private readonly NumericUpDown numRadius = new() { Minimum = 5, Maximum = 1000, Value = 70, Width = 75 };
    private readonly PictureBox pictureSource = new();
    private readonly PictureBox pictureResult = new();
    private Bitmap? sourceBitmap;
    private Bitmap? resultBitmap;
    private int sourceCenterX, sourceCenterY, resultCenterX, resultCenterY;

    public Form1()
    {
        Text = "Лабораторная работа № 2 — Формирование изображений (вариант 9)";
        Width = 1250;
        Height = 820;
        MinimumSize = new Size(950, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BuildInterface();
        FormClosing += (_, _) =>
        {
            sourceBitmap?.Dispose();
            resultBitmap?.Dispose();
        };
    }

    private void BuildInterface()
    {
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, WrapContents = true,
            Padding = new Padding(8), BackColor = Color.FromArgb(240, 243, 247)
        };

        top.Controls.Add(new Label { Text = "Ширина:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        top.Controls.Add(numWidth);
        top.Controls.Add(new Label { Text = "Высота:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        top.Controls.Add(numHeight);
        top.Controls.Add(MakeButton("1. Создать изображение", CreateImage));
        top.Controls.Add(MakeButton("2. Открыть исходное фото", OpenSource));
        top.Controls.Add(new Label { Text = "Радиус круга:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        top.Controls.Add(numRadius);
        top.Controls.Add(MakeButton("3. Перенести круг", CopyCircle));
        top.Controls.Add(MakeButton("4. Оси координат", DrawAxes));
        top.Controls.Add(MakeButton("5. График √x", DrawFunction));
        top.Controls.Add(MakeButton("6. Сохранить результат", SaveResult));

        var images = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(8)
        };
        images.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        images.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        images.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        images.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        images.Controls.Add(new Label { Text = "Исходное изображение", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
        images.Controls.Add(new Label { Text = "Новое изображение / результат", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 1, 0);
        ConfigurePreview(pictureSource);
        ConfigurePreview(pictureResult);
        images.Controls.Add(pictureSource, 0, 1);
        images.Controls.Add(pictureResult, 1, 1);

        Controls.Add(images);
        Controls.Add(top);
    }

    private static void ConfigurePreview(PictureBox picture)
    {
        picture.Dock = DockStyle.Fill;
        picture.BorderStyle = BorderStyle.FixedSingle;
        picture.BackColor = Color.White;
        picture.SizeMode = PictureBoxSizeMode.Zoom;
    }

    private static Button MakeButton(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 32, Margin = new Padding(4) };
        button.Click += (_, _) =>
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        return button;
    }

    private void CreateImage()
    {
        resultBitmap?.Dispose();
        resultBitmap = new Bitmap((int)numWidth.Value, (int)numHeight.Value, PixelFormat.Format24bppRgb);
        using (Graphics graphics = Graphics.FromImage(resultBitmap))
            graphics.Clear(Color.White);
        pictureResult.Image = resultBitmap;
        resultCenterX = resultBitmap.Width / 2;
        resultCenterY = resultBitmap.Height * 3 / 4;
    }

    private void OpenSource()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Выберите исходное изображение",
            Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|Все файлы|*.*"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        sourceBitmap?.Dispose();
        using var loaded = new Bitmap(dialog.FileName);
        sourceBitmap = new Bitmap(loaded.Width, loaded.Height, PixelFormat.Format24bppRgb);
        using (Graphics graphics = Graphics.FromImage(sourceBitmap))
            graphics.DrawImage(loaded, 0, 0, loaded.Width, loaded.Height);

        pictureSource.Image = sourceBitmap;
        // Вариант 9: круговой фрагмент располагается в нижней центральной части исходного изображения.
        sourceCenterX = sourceBitmap.Width / 2;
        sourceCenterY = sourceBitmap.Height * 3 / 4;
    }

    private void CopyCircle()
    {
        if (sourceBitmap == null) throw new InvalidOperationException("Сначала откройте исходное изображение.");
        if (resultBitmap == null) throw new InvalidOperationException("Сначала создайте новое изображение.");

        int radius = (int)numRadius.Value;
        int dx = resultCenterX - sourceCenterX;
        int dy = resultCenterY - sourceCenterY;

        for (int y = Math.Max(0, resultCenterY - radius); y <= Math.Min(resultBitmap.Height - 1, resultCenterY + radius); y++)
        {
            for (int x = Math.Max(0, resultCenterX - radius); x <= Math.Min(resultBitmap.Width - 1, resultCenterX + radius); x++)
            {
                int ox = x - resultCenterX;
                int oy = y - resultCenterY;
                if (ox * ox + oy * oy > radius * radius) continue;

                int sx = x - dx;
                int sy = y - dy;
                if (sx >= 0 && sy >= 0 && sx < sourceBitmap.Width && sy < sourceBitmap.Height)
                    resultBitmap.SetPixel(x, y, sourceBitmap.GetPixel(sx, sy));
                else
                    resultBitmap.SetPixel(x, y, Color.Black);
            }
        }

        using (Graphics graphics = Graphics.FromImage(resultBitmap))
        using (var pen = new Pen(Color.LimeGreen, 2))
            graphics.DrawEllipse(pen, resultCenterX - radius, resultCenterY - radius, radius * 2, radius * 2);

        pictureResult.Image = resultBitmap;
    }

    private void DrawAxes()
    {
        if (resultBitmap == null) throw new InvalidOperationException("Сначала создайте новое изображение.");
        using Graphics graphics = Graphics.FromImage(resultBitmap);
        using var axisPen = new Pen(Color.Black, 1);
        using var tickPen = new Pen(Color.Gray, 1);
        int left = 35, right = resultBitmap.Width - 15;
        int top = 15, bottom = resultBitmap.Height - 20;
        int centerY = resultBitmap.Height / 2;

        graphics.DrawLine(axisPen, left, bottom, left, top);
        graphics.DrawLine(axisPen, left, centerY, right, centerY);
        graphics.DrawLine(axisPen, left - 5, top + 8, left, top);
        graphics.DrawLine(axisPen, left + 5, top + 8, left, top);
        graphics.DrawLine(axisPen, right - 8, centerY - 5, right, centerY);
        graphics.DrawLine(axisPen, right - 8, centerY + 5, right, centerY);

        for (int x = left + 10; x < right; x += 10)
            graphics.DrawLine(tickPen, x, centerY - 3, x, centerY + 3);
        for (int y = centerY - 10; y > top; y -= 10)
            graphics.DrawLine(tickPen, left - 3, y, left + 3, y);
        for (int y = centerY + 10; y < bottom; y += 10)
            graphics.DrawLine(tickPen, left - 3, y, left + 3, y);

        using var font = new Font("Arial", 9);
        graphics.DrawString("0", font, Brushes.Black, left - 15, centerY + 4);
        graphics.DrawString("x", font, Brushes.Black, right - 12, centerY + 7);
        graphics.DrawString("y", font, Brushes.Black, left + 7, top - 2);
        pictureResult.Image = resultBitmap;
    }

    private void DrawFunction()
    {
        if (resultBitmap == null) throw new InvalidOperationException("Сначала создайте новое изображение.");
        using Graphics graphics = Graphics.FromImage(resultBitmap);
        using var curvePen = new Pen(Color.RoyalBlue, 2);
        using var font = new Font("Arial", 10, FontStyle.Bold);
        graphics.DrawString("y = sqrt(x)", font, Brushes.RoyalBlue, resultBitmap.Width / 2, 8);

        int left = 35;
        int centerY = resultBitmap.Height / 2;
        int plotWidth = resultBitmap.Width - left - 20;
        int plotHeight = Math.Max(10, centerY - 20);
        Point? previous = null;

        for (int px = 0; px < plotWidth; px++)
        {
            // x измеряется в условных единицах: 10 пикселей на одну единицу.
            double x = px / 10.0;
            double y = Math.Sqrt(x);
            int screenX = left + px;
            int screenY = centerY - (int)Math.Round(y * 10);
            if (screenY < 10) screenY = 10;
            var current = new Point(screenX, screenY);
            if (previous.HasValue)
                graphics.DrawLine(curvePen, previous.Value, current);
            previous = current;
        }
        pictureResult.Image = resultBitmap;
    }

    private void SaveResult()
    {
        if (resultBitmap == null) throw new InvalidOperationException("Нет изображения для сохранения.");
        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить результат",
            Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp",
            DefaultExt = "png",
            FileName = "Lab2_Result.png"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        string ext = System.IO.Path.GetExtension(dialog.FileName).ToLowerInvariant();
        ImageFormat format = ext switch
        {
            ".jpg" or ".jpeg" => ImageFormat.Jpeg,
            ".bmp" => ImageFormat.Bmp,
            _ => ImageFormat.Png
        };
        resultBitmap.Save(dialog.FileName, format);
    }
}
