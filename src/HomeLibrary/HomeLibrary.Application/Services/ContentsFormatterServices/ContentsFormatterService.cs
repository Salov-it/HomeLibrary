using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HomeLibrary.Application.Services.ContentsFormatterServices
{
    public sealed class ContentsFormatterService : IContentsFormatterService
    {
        public string NormalizeToContentsXml(string rawHtmlOrText)
        {
            var titles = ExtractLines(rawHtmlOrText);

            var root = new XElement("contents");

            int i = 1;
            foreach (var t in titles)
            {
                root.Add(new XElement("chapter",
                    new XAttribute("number", i++),
                    new XAttribute("title", t)));
            }

            return root.HasElements
                ? root.ToString(SaveOptions.DisableFormatting)
                : "<contents />";
        }

        public string ConvertXmlToEditableHtml(string contentsXml)
        {
            if (string.IsNullOrWhiteSpace(contentsXml))
                return "";

            var doc = XDocument.Parse(contentsXml);
            var sb = new StringBuilder();

            foreach (var ch in doc.Root!.Elements("chapter"))
            {
                var title = WebUtility.HtmlEncode(ch.Attribute("title")?.Value ?? "");
                sb.Append(title);
                sb.Append("<br>");
            }

            return sb.ToString();
        }


        public string MergeWithExisting(string oldXml, string newHtml)
        {
            if (string.IsNullOrWhiteSpace(newHtml))
                return oldXml;

            var newXml = NormalizeToContentsXml(newHtml);
            return string.IsNullOrWhiteSpace(newXml) || newXml == "<contents />"
                ? oldXml
                : newXml;
        }

        private static IEnumerable<string> ExtractLines(string htmlOrText)
        {
            if (string.IsNullOrWhiteSpace(htmlOrText))
                yield break;

            var text = StripHtml(htmlOrText);

            foreach (var line in text.Split('\n'))
            {
                var t = Regex.Replace(line, @"\s+", " ").Trim();
                if (!string.IsNullOrWhiteSpace(t))
                    yield return t.Length > 300 ? t[..300] : t;
            }
        }

        private static string StripHtml(string html)
        {
            html = Regex.Replace(html, "<br\\s*/?>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "</p>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "<.*?>", "");
            return WebUtility.HtmlDecode(html);
        }
    }

}
