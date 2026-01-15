using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Formatting
{
    public static class ContentsFormatter
    {
      
        public static string ToPlainText(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            html = html.Replace("<br/>", "<br>")
                       .Replace("<br />", "<br>")
                       .Replace("<BR>", "<br>");

            var parts = html.Split(new[] { "<br>" }, StringSplitOptions.RemoveEmptyEntries);

            var lines = parts
                .Select(x => StripTags(x))
                .Select(x => WebUtility.HtmlDecode(x.Trim()))
                .Where(x => x.Length > 0);

            return string.Join(Environment.NewLine, lines);
        }

        public static string ToHtml(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain))
                return string.Empty;

            var lines = plain
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => WebUtility.HtmlEncode(x.Trim()))
                .Where(x => x.Length > 0);

            return string.Join("<br>", lines);
        }

        private static string StripTags(string s)
        {
            return Regex.Replace(s, "<.*?>", string.Empty);
        }
    }
}
