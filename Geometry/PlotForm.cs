using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ScottPlot;

namespace Geometry
{
    internal sealed class PlotForm : Form
    {
        public PlotForm(string mode, List<List<(double X, double Y)>> rows)
        {
            Text = "Geometry Plot";
            Width = 1000; Height = 900;

            var fp = new ScottPlot.FormsPlot { Dock = DockStyle.Fill };
            Controls.Add(fp);
            var plt = fp.Plot;
            var color = Color.FromArgb(31, 119, 180); // matplotlib C0

            foreach (var r in rows)
            {
                if (mode == "points")
                {
                    plt.AddScatterPoints(
                        r.ConvertAll(p => p.X).ToArray(),
                        r.ConvertAll(p => p.Y).ToArray(),
                        color, markerSize: 4);
                    continue;
                }

                // consecutive pairs: p0-p1, p2-p3, ...
                for (int i = 0; i + 1 < r.Count; i += 2)
                    plt.AddScatter(
                        new[] { r[i].X, r[i + 1].X },
                        new[] { r[i].Y, r[i + 1].Y },
                        color, lineWidth: 1.5f, markerSize: 4);

                if (r.Count % 2 == 1) // stray unpaired point
                    plt.AddScatterPoints(
                        new[] { r[r.Count - 1].X },
                        new[] { r[r.Count - 1].Y },
                        color, markerSize: 4);
            }

            plt.AxisScaleLock(true);   // equal aspect
            plt.Grid(true);
            plt.AxisAuto();
            fp.Refresh();
        }
    }
}