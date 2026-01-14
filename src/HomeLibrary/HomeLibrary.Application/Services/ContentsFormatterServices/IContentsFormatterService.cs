using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.Services.ContentsFormatterServices
{
    public interface IContentsFormatterService
    {
        string NormalizeToContentsXml(string userHtml);
        string ConvertXmlToEditableHtml(string contentsXml);
    }

}
