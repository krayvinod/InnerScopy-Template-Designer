using InnerScopy_Template_Designer.Extensions;
using InnerScopy_Template_Designer.Models;

using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;

using System.IO;

namespace InnerScopy_Template_Designer.Services;

public class PdfGenerator
{
    // create once (reuse)
    static readonly XPen DashedPen = new(XColors.Gray) { DashStyle = XDashStyle.Dash };

    public static void Generate(
    TemplateModel model,
    Dictionary<string, string> data,
    Dictionary<string, string> images,
    string outFile)
    {
        var doc = new PdfDocument();
        int pageCount = model.IsDoublePage ? 2 : 1;

        // Pre-calc page size
        var fmt = PageFormat.FromEnum(model.PageSize);
        var pageWidth = fmt.Width.ToPt();
        var pageHeight = fmt.Height.ToPt();

        for (int p = 0; p < pageCount; p++)
        {
            var page = new PdfPage
            {
                Width = pageWidth,
                Height = pageHeight
            };
            doc.Pages.Add(page);

            using var gfx = XGraphics.FromPdfPage(page);

            // HEADER 
            if (data != null && data.TryGetValue("HospitalName", out var hosp))
            {
                var fontHdr = new XFont("Arial", 14, XFontStyleEx.Bold);
                var tf = new XTextFormatter(gfx);

                var rect = new XRect(
                    40.0.ToPt(),
                    20.0.ToPt(),
                    new XUnitPt(pageWidth.Point - 80),
                    30.0.ToPt());

                tf.DrawString(hosp, fontHdr, XBrushes.Black, rect, XStringFormats.TopLeft);
            }

            // TEXT FIELDS
            foreach (var f in model.Fields)
            {
                var value = data != null && data.TryGetValue(f.Id, out var v) ? v : string.Empty;

                var x = new XUnitPt(f.X);
                var y = new XUnitPt(f.Y);
                var w = new XUnitPt(f.Width);
                var h = new XUnitPt(f.Height);

                var rect = new XRect(x, y, w, h);

                // Draw field background
                gfx.DrawRectangle(XPens.White, rect);

                // Field content
                var font = new XFont("Arial", f.FontSize);
                var tf2 = new XTextFormatter(gfx);
                tf2.DrawString(value, font, XBrushes.Black, rect, XStringFormats.TopLeft);

                // Field label
                gfx.DrawString(
                    $"{f.Label}:",
                    new XFont("Arial", 9, XFontStyleEx.Bold),
                    XBrushes.Black,
                    new XPoint(x, y.ToAddPt(-12))
                );
            }

            // ======================================
            // IMAGE PLACEHOLDERS
            // ======================================
            foreach (var img in model.ImagePlaceholders)
            {
                var x = new XUnitPt(img.X);
                var y = new XUnitPt(img.Y);
                var w = new XUnitPt(img.Width);
                var h = new XUnitPt(img.Height);

                var rect = new XRect(x, y, w, h);

                if (images != null &&
                    images.TryGetValue(img.Id, out var path) &&
                    File.Exists(path))
                {
                    try
                    {
                        using var ximg = XImage.FromFile(path);
                        gfx.DrawImage(ximg, rect);
                        gfx.DrawRectangle(XPens.Black, rect);
                    }
                    catch
                    {
                        gfx.DrawRectangle(XPens.Red, rect);
                        gfx.DrawString("Bad image", new XFont("Arial", 8), XBrushes.Red,
                            new XPoint(x.ToAddPt(4), y.ToAddPt(12)));
                    }
                }
                else
                {
                    gfx.DrawRectangle(DashedPen, rect);
                    gfx.DrawString(
                        "Image: " + img.Id,
                        new XFont("Arial", 8),
                        XBrushes.Gray,
                        new XPoint(x.ToAddPt(4), y.ToAddPt(12))
                    );
                }
            }

            // ======================================
            // DOCTOR SIGNATURE
            // ======================================
            if (images != null &&
                images.TryGetValue("DoctorSignature", out var sigPath) &&
                File.Exists(sigPath))
            {
                try
                {
                    using var sigImg = XImage.FromFile(sigPath);

                    var sx = new XUnitPt(pageWidth.Point - 180);
                    var sy = new XUnitPt(pageHeight.Point - 120);

                    var sigRect = new XRect(
                        sx,
                        sy,
                        140.0.ToPt(),
                        60.0.ToPt());

                    gfx.DrawImage(sigImg, sigRect);

                    gfx.DrawString(
                        "Doctor Signature",
                        new XFont("Arial", 8),
                        XBrushes.Black,
                        new XPoint(sx, sy.ToAddPt(-10))
                    );
                }
                catch
                {
                    // ignored
                }
            }
        }

        doc.Save(outFile);
    }


}
