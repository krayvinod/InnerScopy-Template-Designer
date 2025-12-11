namespace InnerScopy_Template_Designer.Models;

[Serializable]
public class TemplateModel
{
    public TemplateModel()
    {
        Fields = [];
        ImagePlaceholders = [];
    }

    public string Name { get; set; } = string.Empty;
    public PageFormat PageFormat { get; set; } = new PageFormat();
    public PageSizeEnum PageSize { get; set; } = PageSizeEnum.A4;
    public bool IsDoublePage { get; set; } = true;

    public List<TextField> Fields { get; set; }
    public List<ImagePlaceholder> ImagePlaceholders { get; set; }
}
