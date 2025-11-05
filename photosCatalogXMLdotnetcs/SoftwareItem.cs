using System;
using System.Xml.Linq;

namespace photosCatalogXMLdotnetcs
{
    public class SoftwareItem
    {
        public string Name { get; set; }
        public string Info { get; set; }
        public string Path { get; set; }
        public string SourceType { get; set; }
        public string GitHub { get; set; }
        public string LogoPath { get; set; }
        public string Size { get; set; }
        public DateTime DateCreated { get; set; }
        public string AuthorName { get; set; }
        public string AuthorInfo { get; set; }
        public string Website { get; set; }

        public XElement ToXElement()
        {
            return new XElement("Software",
                new XElement("Name", Name ?? string.Empty),
                new XElement("Info", Info ?? string.Empty),
                new XElement("Path", Path ?? string.Empty),
                new XElement("SourceType", SourceType ?? string.Empty),
                new XElement("GitHub", GitHub ?? string.Empty),
                new XElement("Logo", LogoPath ?? string.Empty),
                new XElement("Size", Size ?? string.Empty),
                new XElement("DateCreated", DateCreated.ToString("o")),
                new XElement("Author",
                    new XElement("Name", AuthorName ?? string.Empty),
                    new XElement("Info", AuthorInfo ?? string.Empty)
                ),
                new XElement("Website", Website ?? string.Empty)
            );
        }

        public static SoftwareItem FromXElement(XElement x)
        {
            if (x == null) return null;
            var item = new SoftwareItem();
            item.Name = (string)x.Element("Name") ?? string.Empty;
            item.Info = (string)x.Element("Info") ?? string.Empty;
            item.Path = (string)x.Element("Path") ?? string.Empty;
            item.SourceType = (string)x.Element("SourceType") ?? string.Empty;
            item.GitHub = (string)x.Element("GitHub") ?? string.Empty;
            item.LogoPath = (string)x.Element("Logo") ?? string.Empty;
            item.Size = (string)x.Element("Size") ?? string.Empty;
            var dateStr = (string)x.Element("DateCreated");
            if (DateTime.TryParse(dateStr, out DateTime dt)) item.DateCreated = dt;
            else item.DateCreated = DateTime.Now;
            var author = x.Element("Author");
            if (author != null)
            {
                item.AuthorName = (string)author.Element("Name") ?? string.Empty;
                item.AuthorInfo = (string)author.Element("Info") ?? string.Empty;
            }
            item.Website = (string)x.Element("Website") ?? string.Empty;
            return item;
        }
    }
}