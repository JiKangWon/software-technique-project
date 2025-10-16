using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_store.Style
{
    public class Style
    {
        public static void LocationCenter(Control parent, Control child)
        {
            LocationCenterWidth(parent, child);
            LocationCenterHeight(parent, child);
        }
        public static void LocationCenter(Control child)
        {
            if (child == null) return;
            Control parent = child.Parent;
            if (parent == null) return;
            LocationCenter(parent, child);
        }
        public static void LocationCenterWidth(Control parent, Control child)
        {
            if (parent == null || child == null)
            {
                MessageBox.Show("Fail");
                return;
            }

            int x = (parent.ClientSize.Width - child.Width) / 2;
            int y = child.Location.Y;

            child.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }
        public static void LocationCenterWidth(Control child)
        {
            if (child == null) return;
            Control parent = child.Parent;
            if (parent == null) return;
            LocationCenterWidth(parent, child);
        }
        public static void LocationCenterHeight(Control parent, Control child)
        {
            if (parent == null || child == null) return;

            int x = child.Location.X;
            int y = (parent.ClientSize.Height - child.Height) / 2;

            child.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }
        public static void LocationCenterHeight(Control child)
        {
            if (child == null) return;
            Control parent = child.Parent;
            if (parent == null) return;
            LocationCenterHeight(parent, child);
        }
    }
}
