using InnerScopy_Template_Designer.Models;

using System.IO;
using System.Xml.Serialization;

namespace InnerScopy_Template_Designer.Services;

public static class TemplateSerializer
{
    public static void Save(TemplateModel model, string filePath)
    {
        var xs = new XmlSerializer(typeof(TemplateModel));
        using var stream = File.Create(filePath); xs.Serialize(stream, model);
    }


    public static TemplateModel Load(string filePath)
    {
        var xs = new XmlSerializer(typeof(TemplateModel));
        using var stream = File.OpenRead(filePath); return (TemplateModel)xs.Deserialize(stream)!;
    }
}
