using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// Manages local PNG cover images, icons, and ImageLists for ListView and TreeView controls.
    /// </summary>
    public static class AssetHelper
    {
        private static readonly string AssetsRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

        public static string CoversDirectory => Path.Combine(AssetsRoot, "Covers");
        public static string IconsDirectory => Path.Combine(AssetsRoot, "Icons");

        public static Image LoadBookCover(string? path, string title = "Book", string category = "Library")
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                    return Image.FromStream(fs);
                }
                catch
                {
                    // Fall back to generated cover bitmap if file cannot be decoded.
                }
            }

            return CreateFallbackCoverBitmap(title, category, 180, 240);
        }

        public static Image LoadAppLogo()
        {
            string logoPath = Path.Combine(IconsDirectory, "app_logo.png");
            if (File.Exists(logoPath))
            {
                try
                {
                    using var fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read);
                    return Image.FromStream(fs);
                }
                catch
                {
                }
            }
            return CreateLogoBitmap(64, 64);
        }

        public static ImageList CreateCategoryImageList()
        {
            var list = new ImageList
            {
                ImageSize = new Size(22, 22),
                ColorDepth = ColorDepth.Depth32Bit
            };

            string[] keys = { "library", "tech", "code", "database", "ai", "science", "math", "book", "history", "business", "folder" };
            Color[] colors =
            {
                Color.FromArgb(59, 130, 246),
                Color.FromArgb(6, 182, 212),
                Color.FromArgb(99, 102, 241),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(168, 85, 247),
                Color.FromArgb(20, 184, 166),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(236, 72, 153),
                Color.FromArgb(249, 115, 22),
                Color.FromArgb(34, 197, 94),
                Color.FromArgb(148, 163, 184)
            };

            for (int i = 0; i < keys.Length; i++)
            {
                string filePath = Path.Combine(IconsDirectory, $"cat_{keys[i]}.png");
                if (File.Exists(filePath))
                {
                    using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    list.Images.Add(keys[i], Image.FromStream(fs));
                }
                else
                {
                    list.Images.Add(keys[i], CreateIconBadge(colors[i], keys[i][..1].ToUpperInvariant(), 22));
                }
            }

            return list;
        }

        public static (ImageList Small, ImageList Large) CreateBookImageLists(IEnumerable<Book> books)
        {
            var small = new ImageList
            {
                ImageSize = new Size(20, 20),
                ColorDepth = ColorDepth.Depth32Bit
            };
            var large = new ImageList
            {
                ImageSize = new Size(64, 64),
                ColorDepth = ColorDepth.Depth32Bit
            };

            small.Images.Add("available", CreateStatusDot(Color.FromArgb(16, 185, 129), 20));
            small.Images.Add("limited", CreateStatusDot(Color.FromArgb(245, 158, 11), 20));
            small.Images.Add("out", CreateStatusDot(Color.FromArgb(239, 68, 68), 20));

            foreach (var book in books)
            {
                string key = book.BookId;
                using Image raw = LoadBookCover(book.CoverImagePath, book.Title, book.Category);
                large.Images.Add(key, CreateSquareThumbnail(raw, 64));
            }

            return (small, large);
        }

        public static ImageList CreateReportStatusImageList()
        {
            var small = new ImageList
            {
                ImageSize = new Size(18, 18),
                ColorDepth = ColorDepth.Depth32Bit
            };
            small.Images.Add("ok", CreateStatusDot(Color.FromArgb(16, 185, 129), 18));
            small.Images.Add("warn", CreateStatusDot(Color.FromArgb(245, 158, 11), 18));
            small.Images.Add("danger", CreateStatusDot(Color.FromArgb(239, 68, 68), 18));
            small.Images.Add("info", CreateStatusDot(Color.FromArgb(59, 130, 246), 18));
            return small;
        }

        private static Bitmap CreateSquareThumbnail(Image source, int size)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.FromArgb(30, 41, 59));
            int width = (int)(size * 0.74);
            int x = (size - width) / 2;
            g.DrawImage(source, new Rectangle(x, 2, width, size - 4));
            return bmp;
        }

        private static Bitmap CreateStatusDot(Color color, int size)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            int pad = 4;
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, pad, pad, size - pad * 2, size - pad * 2);
            return bmp;
        }

        private static Bitmap CreateIconBadge(Color color, string letter, int size)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, 2, 2, size - 4, size - 4);
            using var font = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(letter, font, Brushes.White, new RectangleF(0, 0, size, size), sf);
            return bmp;
        }

        public static Bitmap CreateLogoBitmap(int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var bgBrush = new LinearGradientBrush(new Rectangle(0, 0, width, height),
                Color.FromArgb(59, 130, 246), Color.FromArgb(37, 99, 235), 45f);
            g.FillEllipse(bgBrush, 2, 2, width - 4, height - 4);
            using var font = new Font("Segoe UI", width * 0.34f, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("LM", font, Brushes.White, new RectangleF(0, 0, width, height), sf);
            return bmp;
        }

        public static Bitmap CreateFallbackCoverBitmap(string title, string category, int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var bg = new LinearGradientBrush(
                new Rectangle(0, 0, width, height),
                Color.FromArgb(30, 58, 138),
                Color.FromArgb(15, 23, 42),
                125f);
            g.FillRectangle(bg, 0, 0, width, height);

            using var spine = new SolidBrush(Color.FromArgb(59, 130, 246));
            g.FillRectangle(spine, 0, 0, 12, height);

            using var borderPen = new Pen(Color.FromArgb(71, 85, 105), 2);
            g.DrawRectangle(borderPen, 1, 1, width - 3, height - 3);

            using var catFont = new Font("Segoe UI", 8f, FontStyle.Bold);
            using var catBrush = new SolidBrush(Color.FromArgb(147, 197, 253));
            g.DrawString(category.ToUpperInvariant(), catFont, catBrush, new RectangleF(20, 22, width - 30, 32));

            using var titleFont = new Font("Segoe UI", 12f, FontStyle.Bold);
            g.DrawString(title, titleFont, Brushes.White, new RectangleF(20, 62, width - 30, height - 90));
            return bmp;
        }
    }
}
