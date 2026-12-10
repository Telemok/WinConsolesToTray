using System.ComponentModel;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>A ListView that draws off-screen first, so updating cells twice a second does not flicker.</summary>
    [DesignerCategory("Code")]
    public class DoubleBufferedListView : ListView
    {
        public DoubleBufferedListView()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }
    }
}
