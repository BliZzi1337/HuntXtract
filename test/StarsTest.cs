using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Kopfgeld
{
    // Self-check for the star counter: draws rows of lit, half-lit and empty stars on a dark
    // background like Team Details and checks what CountStars reads. Usage: StarsTest.exe
    static class StarsTest
    {
        static int Main()
        {
            int failed = 0;
            double[] ratings = { 0, 0.5, 1, 1.5, 2, 3.5, 4, 4.5, 5, 5.5, 6 };
            foreach (int size in new[] { 12, 18, 28 })
                foreach (double rating in ratings)
                {
                    using (var bmp = Row(rating, size))
                    {
                        var reading = OcrService.CountStars(bmp);
                        double got = Convert.ToDouble(reading.Value);
                        bool ok = got == rating;
                        if (!ok) failed++;
                        Console.WriteLine((ok ? "ok   " : "FAIL ") + "size " + size + ": " + rating + " -> " + got + " (" + reading.Raw + ")");
                    }
                }
            Console.WriteLine(failed == 0 ? "all ok" : failed + " failed");
            return failed;
        }

        // Six stars, the first `rating` of them lit (a half star lit on its left half only).
        static Bitmap Row(double rating, int size)
        {
            int gap = size / 3, pad = size / 2;
            var bmp = new Bitmap(pad * 2 + 6 * size + 5 * gap, size + pad * 2);
            using (var g = Graphics.FromImage(bmp))
            using (var lit = new SolidBrush(Color.FromArgb(235, 230, 215)))
            using (var dim = new SolidBrush(Color.FromArgb(60, 56, 50)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(18, 16, 14));
                for (int i = 0; i < 6; i++)
                {
                    var star = Star(pad + i * (size + gap), pad, size);
                    g.FillPolygon(dim, star);
                    if (i + 1 <= rating) g.FillPolygon(lit, star);
                    else if (i + 0.5 == rating)
                    {
                        g.SetClip(new RectangleF(star[0].X - size / 2f, pad, size / 2f, size));
                        g.FillPolygon(lit, star);
                        g.ResetClip();
                    }
                }
            }
            return bmp;
        }

        static PointF[] Star(float x, float y, int size)
        {
            var points = new PointF[10];
            float cx = x + size / 2f, cy = y + size * 0.53f, outer = size / 2f, inner = outer * 0.42f;
            for (int i = 0; i < 10; i++)
            {
                double angle = -Math.PI / 2 + i * Math.PI / 5;
                float r = i % 2 == 0 ? outer : inner;
                points[i] = new PointF(cx + (float)(Math.Cos(angle) * r), cy + (float)(Math.Sin(angle) * r));
            }
            return points;
        }
    }
}
