using InnerScopy_Template_Designer.Models;
using InnerScopy_Template_Designer.Services;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;
using System.Windows.Controls;

namespace InnerScopy_Template_Designer;

public partial class MainWindow : Window
{
    private TemplateModel _model = new();
    private int _counter = 1;

    public MainWindow()
    {
        InitializeComponent();

        CmbPageSize.SelectedIndex = 0;
        RedrawCanvas();
    }

    private void BtnAddField_Click(object sender, RoutedEventArgs e)
    {
        var fld = new TextField { Id = "T" + _counter++, Label = "Field" + _counter, X = 40, Y = 80 + _model.Fields.Count * 40, Width = 400, Height = 24 };
        _model.Fields.Add(fld);
        LstItems.Items.Add($"Field: {fld.Id} - {fld.Label}");
        RedrawCanvas();
    }


    private void BtnAddImage_Click(object sender, RoutedEventArgs e)
    {
        int limit = ChkDouble.IsChecked == true ? 6 : 4;
        if (_model.ImagePlaceholders.Count >= limit) { MessageBox.Show($"Max images for this page type is {limit}"); return; }
        var img = new ImagePlaceholder { Id = "I" + _counter++, X = 40 + (_model.ImagePlaceholders.Count % 2) * 220, Y = 240 + (_model.ImagePlaceholders.Count / 2) * 140, Width = 200, Height = 120 };
        _model.ImagePlaceholders.Add(img);
        LstItems.Items.Add($"Image: {img.Id}");
        RedrawCanvas();
    }

    private void RedrawCanvas()
    {
        DesignCanvas.Children.Clear();
        // set canvas size based on page size selection
        var pageSize = (CmbPageSize.SelectedIndex == 1) ? PageSizeEnum.Letter : (CmbPageSize.SelectedIndex == 2 ? PageSizeEnum.Legal : PageSizeEnum.A4);
        _model.PageSize = pageSize;
        _model.IsDoublePage = ChkDouble.IsChecked == true;


        var fmt = PageFormat.FromEnum(_model.PageSize);
        // convert points to pixels approx: 96 DPI vs 72 points => scale = 96/72 = 1.333
        double scale = 96.0 / 72.0;
        DesignCanvas.Width = fmt.Width * scale;
        DesignCanvas.Height = fmt.Height * scale * (_model.IsDoublePage ? 2 : 1);

        // draw border
        var border = new Rectangle { Stroke = Brushes.Black, StrokeThickness = 1, Width = DesignCanvas.Width, Height = DesignCanvas.Height };
        Canvas.SetLeft(border, 0); Canvas.SetTop(border, 0);
        DesignCanvas.Children.Add(border);


        // draw fields
        foreach (var f in _model.Fields)
        {
            var rect = new Rectangle { Stroke = Brushes.DarkBlue, StrokeThickness = 1, Width = f.Width * scale, Height = f.Height * scale, Fill = Brushes.Transparent };
            Canvas.SetLeft(rect, f.X * scale); Canvas.SetTop(rect, f.Y * scale);
            DesignCanvas.Children.Add(rect);
            var tb = new TextBlock { Text = f.Label + " (" + f.Id + ")", FontWeight = FontWeights.Bold };
            Canvas.SetLeft(tb, f.X * scale); Canvas.SetTop(tb, (f.Y - 14) * scale);
            DesignCanvas.Children.Add(tb);
        }


        // draw images
        foreach (var im in _model.ImagePlaceholders)
        {
            var rect = new Rectangle { Stroke = Brushes.DarkGreen, StrokeThickness = 1, Width = im.Width * scale, Height = im.Height * scale, Fill = Brushes.LightGray };
            Canvas.SetLeft(rect, im.X * scale); Canvas.SetTop(rect, im.Y * scale);
            DesignCanvas.Children.Add(rect);
            var tb = new TextBlock { Text = im.Id }; Canvas.SetLeft(tb, im.X * scale + 4); Canvas.SetTop(tb, im.Y * scale + 4);
            DesignCanvas.Children.Add(tb);
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        _model.Name = TxtName.Text ?? "Template1";
        var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "Template XML|*.xml", FileName = _model.Name + ".xml" };
        if (dlg.ShowDialog() == true)
        {
            TemplateSerializer.Save(_model, dlg.FileName);
            MessageBox.Show("Saved");
        }
    }


    private void BtnLoad_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Template XML|*.xml" };
        if (dlg.ShowDialog() == true)
        {
            _model = TemplateSerializer.Load(dlg.FileName);
            TxtName.Text = _model.Name;
            ChkDouble.IsChecked = _model.IsDoublePage;
            CmbPageSize.SelectedIndex = _model.PageSize == PageSizeEnum.A4 ? 0 : (_model.PageSize == PageSizeEnum.Letter ? 1 : 2);
            LstItems.Items.Clear();
            foreach (var f in _model.Fields) LstItems.Items.Add($"Field: {f.Id} - {f.Label}");
            foreach (var i in _model.ImagePlaceholders) LstItems.Items.Add($"Image: {i.Id}");
            RedrawCanvas();
        }
    }

    private void BtnGen_Click(object sender, RoutedEventArgs e)
    {
        // sample data and images - in real app, request user to map images
        var data = new Dictionary<string, string> {
{ "HospitalName", "Sample Hospital" },
{ _model.Fields.Count>0 ? _model.Fields[0].Id : "", "John Doe" }
};
        var images = new Dictionary<string, string>();
        // ask user for images (optional)
        var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg", Multiselect = false };
        if (dlg.ShowDialog() == true)
        {
            if (_model.ImagePlaceholders.Count > 0) images[_model.ImagePlaceholders[0].Id] = dlg.FileName;
        }


        var save = new Microsoft.Win32.SaveFileDialog { Filter = "PDF file|*.pdf", FileName = _model.Name + ".pdf" };
        if (save.ShowDialog() == true)
        {
            PdfGenerator.Generate(_model, data, images, save.FileName);
            MessageBox.Show("PDF generated: " + save.FileName);
        }
    }


    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        _model = new TemplateModel(); _counter = 1; LstItems.Items.Clear(); TxtName.Text = string.Empty; RedrawCanvas();
    }

}