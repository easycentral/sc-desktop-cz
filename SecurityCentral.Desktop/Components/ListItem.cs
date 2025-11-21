using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ListItem
    {
        public int Value { get; set; }
        public string Text { get; set; } = "";

        public ListItem() { }

        public ListItem(int value, string text)
        {
            Value = value; Text = text;
        }
    }
}
