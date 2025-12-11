namespace InnerScopy_Template_Designer.Models;

public class PageFormat
{
    public double Width { get; set; }
    public double Height { get; set; }


    public static PageFormat FromEnum(PageSizeEnum e)
    {
        return e switch
        {
            PageSizeEnum.Letter => new PageFormat { Width = 8.5 * 72, Height = 11 * 72 },
            PageSizeEnum.Legal => new PageFormat { Width = 8.5 * 72, Height = 14 * 72 },
            _ => new PageFormat { Width = 8.27 * 72, Height = 11.69 * 72 },
        };
    }
}
