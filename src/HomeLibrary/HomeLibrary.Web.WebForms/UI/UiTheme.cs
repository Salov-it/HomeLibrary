using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.UI
{
    public static class UiTheme
    {
        public static readonly Color Bg = Color.FromArgb(248, 250, 252);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);
        public static readonly Color Text = Color.FromArgb(15, 23, 42);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);

        public static readonly Font H1 = new("Segoe UI", 22, FontStyle.Bold);
        public static readonly Font H2 = new("Segoe UI", 11, FontStyle.Bold);
        public static readonly Font Body = new("Segoe UI", 10);
    }
}
