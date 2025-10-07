using System.IO;
using System.Threading.Tasks;

public class EmailSender
{
    public static async Task<string> GetEmailTemplateAsync(string templatePath, Dictionary<string, string> placeholders)
    {
        var template = await File.ReadAllTextAsync(templatePath);

        foreach (var placeholder in placeholders)
        {
            template = template.Replace(placeholder.Key, placeholder.Value);
        }

        return template;
    }
}