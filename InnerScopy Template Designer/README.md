# Template Designer (PDFsharp)


This is a minimal WPF template-designer and PDF generator using PDFsharp.


Features:
- Create single-page (max 4 images) or double-page (max 6 images) templates.
- Page size: Letter, Legal, A4.
- Add text fields and image placeholders on a visual canvas.
- Save/load templates as XML.
- Generate a PDF using PDFsharp with the template and sample data.


Notes:
- This is a concise example to jump-start; expand for production use (drag/drop, snapping, font pickers, etc.).
- Requires PDFsharp (install via NuGet: PdfSharp or PdfSharp-GDI if using .NET Framework).