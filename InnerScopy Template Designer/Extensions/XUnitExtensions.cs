using PdfSharp.Drawing;

namespace InnerScopy_Template_Designer.Extensions;

public static class XUnitExtensions
{
    public static XUnitPt ToAddPt(this XUnitPt u, double value)
        => new XUnitPt(u.Point + value);

    public static XUnitPt ToPt(this double value)
        => new XUnitPt(value);
}

