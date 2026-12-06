using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.Helpers
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Success,
        Danger,
        Warning,
        Sidebar,
        SidebarActive
    }

    /// <summary>
    /// Provides a cohesive Dark Navy + Professional Blue commercial theme across all forms.
    /// Uses only standard System.Drawing and System.Windows.Forms APIs.
    /// </summary>
    public static class ThemeHelper
    {
        // Core Palette
        public static readonly Color NavyBg = Color.FromArgb(15, 23, 42);         // #0F172A
        public static readonly Color SidebarBg = Color.FromArgb(11, 18, 32);      // #0B1220
        public static readonly Color CardBg = Color.FromArgb(30, 41, 59);         // #1E293B
        public static readonly Color ElevatedBg = Color.FromArgb(38, 51, 73);     // #263349
        public static readonly Color InputBg = Color.FromArgb(20, 29, 47);        // #141D2F
        public static readonly Color HeaderBarBg = Color.FromArgb(17, 25, 42);    // #11192A
        public static readonly Color BorderColor = Color.FromArgb(51, 65, 85);    // #334155

        // Accents & Semantics
        public static readonly Color AccentBlue = Color.FromArgb(59, 130, 246);   // #3B82F6
        public static readonly Color AccentHover = Color.FromArgb(37, 99, 235);   // #2563EB
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129); // #10B981
        public static readonly Color WarningAmber = Color.FromArgb(245, 158, 11); // #F59E0B
        public static readonly Color DangerRed = Color.FromArgb(239, 68, 68);     // #EF4444
        public static readonly Color InfoCyan = Color.FromArgb(6, 182, 212);      // #06B6D4

        // Typography Colors
        public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252); // #F8FAFC
        public static readonly Color TextSecondary = Color.FromArgb(203, 213, 225); // #CBD5E1
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);   // #94A3B8

        public static readonly Font PageTitleFont = new Font("Segoe UI", 17f, FontStyle.Bold);
        public static readonly Font SectionTitleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BoldBodyFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);

        public static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (d <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void ApplyRoundedCard(Panel panel, Color? accentStrip = null, int radius = 10)
        {
            panel.BackColor = CardBg;
            panel.ForeColor = TextPrimary;
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = CreateRoundedRect(rect, radius);
                using var fill = new SolidBrush(panel.BackColor);
                using var border = new Pen(BorderColor, 1f);
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);

                if (accentStrip.HasValue)
                {
                    using var stripBrush = new SolidBrush(accentStrip.Value);
                    e.Graphics.FillRectangle(stripBrush, 1, 10, 4, Math.Max(16, panel.Height - 20));
                }
            };
        }

        public static void StyleButton(Button btn, ButtonVariant variant = ButtonVariant.Primary)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseMnemonic = false;
            btn.Cursor = Cursors.Hand;
            btn.Font = variant == ButtonVariant.Sidebar || variant == ButtonVariant.SidebarActive
                ? new Font("Segoe UI", 10f, variant == ButtonVariant.SidebarActive ? FontStyle.Bold : FontStyle.Regular)
                : new Font("Segoe UI", 9.5f, FontStyle.Bold);

            Color normal;
            Color hover;
            Color fore = TextPrimary;
            int borderSize = 0;
            Color borderColor = BorderColor;

            switch (variant)
            {
                case ButtonVariant.Primary:
                    normal = AccentBlue;
                    hover = AccentHover;
                    break;
                case ButtonVariant.Success:
                    normal = Color.FromArgb(5, 150, 105);
                    hover = SuccessGreen;
                    break;
                case ButtonVariant.Danger:
                    normal = Color.FromArgb(185, 28, 28);
                    hover = DangerRed;
                    break;
                case ButtonVariant.Warning:
                    normal = Color.FromArgb(217, 119, 6);
                    hover = WarningAmber;
                    break;
                case ButtonVariant.Sidebar:
                    normal = SidebarBg;
                    hover = Color.FromArgb(30, 41, 59);
                    fore = TextSecondary;
                    break;
                case ButtonVariant.SidebarActive:
                    normal = Color.FromArgb(30, 58, 138);
                    hover = Color.FromArgb(37, 99, 235);
                    fore = TextPrimary;
                    break;
                default:
                    normal = ElevatedBg;
                    hover = Color.FromArgb(51, 65, 85);
                    borderSize = 1;
                    break;
            }

            btn.BackColor = normal;
            btn.ForeColor = fore;
            btn.FlatAppearance.BorderSize = borderSize;
            btn.FlatAppearance.BorderColor = borderColor;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
        }

        public static void StyleTextBox(TextBox txt, bool isReadOnly = false)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = isReadOnly ? Color.FromArgb(24, 34, 52) : InputBg;
            txt.ForeColor = isReadOnly ? TextSecondary : TextPrimary;
            txt.Font = BodyFont;
            txt.ReadOnly = isReadOnly;
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = InputBg;
            cmb.ForeColor = TextPrimary;
            cmb.Font = BodyFont;
        }

        public static void StyleNumericUpDown(NumericUpDown num)
        {
            num.BackColor = InputBg;
            num.ForeColor = TextPrimary;
            num.BorderStyle = BorderStyle.FixedSingle;
            num.Font = BodyFont;
        }

        public static void StyleDomainUpDown(DomainUpDown dud)
        {
            dud.BackColor = InputBg;
            dud.ForeColor = TextPrimary;
            dud.BorderStyle = BorderStyle.FixedSingle;
            dud.Font = BodyFont;
        }

        public static void StyleGroupBox(GroupBox grp)
        {
            // Snapshot child control fonts before changing GroupBox.Font so labels don't inherit 11pt Bold
            foreach (Control child in grp.Controls)
            {
                if (child is Label lbl)
                {
                    lbl.UseMnemonic = false;
                    if (lbl.Font.Size <= 9.6f)
                        lbl.Font = BodyFont;
                }
                else if (child is GroupBox nested)
                {
                    StyleGroupBox(nested);
                }
            }
            grp.BackColor = CardBg;
            grp.ForeColor = Color.FromArgb(147, 197, 253);
            grp.Font = SectionTitleFont;
        }

        public static void StyleCheckBox(CheckBox chk)
        {
            chk.ForeColor = TextPrimary;
            chk.BackColor = Color.Transparent;
            chk.Font = BodyFont;
        }

        public static void StyleRadioButton(RadioButton rb)
        {
            rb.ForeColor = TextPrimary;
            rb.BackColor = Color.Transparent;
            rb.Font = BodyFont;
        }

        public static void StyleTreeView(TreeView tv)
        {
            tv.BackColor = InputBg;
            tv.ForeColor = TextPrimary;
            tv.LineColor = BorderColor;
            tv.BorderStyle = BorderStyle.FixedSingle;
            tv.Font = new Font("Segoe UI", 10f);
            tv.ItemHeight = 28;
            tv.FullRowSelect = true;
            tv.HideSelection = false;
        }

        /// <summary>
        /// Styles a ListView with dark headers, alternating rows, semantic status colors, and LargeIcon fallback.
        /// </summary>
        public static void ApplyDarkListView(ListView lv)
        {
            lv.BackColor = InputBg;
            lv.ForeColor = TextPrimary;
            lv.BorderStyle = BorderStyle.FixedSingle;
            lv.FullRowSelect = true;
            lv.GridLines = false;
            lv.HideSelection = false;
            lv.Font = BodyFont;
            lv.OwnerDraw = true;

            lv.DrawColumnHeader += (s, e) =>
            {
                using var bg = new SolidBrush(Color.FromArgb(24, 34, 54));
                using var borderPen = new Pen(BorderColor);
                e.Graphics.FillRectangle(bg, e.Bounds);
                e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

                var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 12), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.Header?.Text ?? string.Empty,
                    new Font("Segoe UI", 9f, FontStyle.Bold),
                    textRect,
                    Color.FromArgb(147, 197, 253),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };

            lv.DrawItem += (s, e) =>
            {
                if (lv.View == View.Details)
                {
                    // Handled by DrawSubItem for Details view
                    return;
                }

                // Custom LargeIcon / Tile drawing
                bool selected = e.Item.Selected;
                Color tileBg = selected ? Color.FromArgb(30, 64, 175) : CardBg;
                Color tileBorder = selected ? AccentBlue : BorderColor;

                var rect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 4, Math.Max(10, e.Bounds.Width - 8), Math.Max(10, e.Bounds.Height - 8));
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRect(rect, 8);
                using var fill = new SolidBrush(tileBg);
                using var pen = new Pen(tileBorder, selected ? 2f : 1f);
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);

                if (lv.LargeImageList != null && !string.IsNullOrEmpty(e.Item.ImageKey) && lv.LargeImageList.Images.ContainsKey(e.Item.ImageKey))
                {
                    Image? img = lv.LargeImageList.Images[e.Item.ImageKey];
                    if (img != null)
                    {
                        int imgX = rect.X + (rect.Width - img.Width) / 2;
                        int imgY = rect.Y + 8;
                        e.Graphics.DrawImage(img, imgX, imgY, img.Width, img.Height);
                    }
                }

                var labelRect = new Rectangle(rect.X + 6, rect.Bottom - 36, Math.Max(10, rect.Width - 12), 32);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.Item.Text,
                    SmallFont,
                    labelRect,
                    TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };

            lv.DrawSubItem += (s, e) =>
            {
                if (lv.View != View.Details || e.Item == null || e.SubItem == null)
                    return;

                bool selected = e.Item.Selected;
                Color rowBg = selected
                    ? Color.FromArgb(30, 64, 175)
                    : (e.ItemIndex % 2 == 0 ? InputBg : Color.FromArgb(24, 34, 52));

                using var bgBrush = new SolidBrush(rowBg);
                e.Graphics.FillRectangle(bgBrush, e.Bounds);

                using var sepPen = new Pen(Color.FromArgb(36, 48, 68));
                e.Graphics.DrawLine(sepPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

                int leftPadding = 8;
                if (e.ColumnIndex == 0 && lv.SmallImageList != null)
                {
                    Image? icon = null;
                    if (!string.IsNullOrEmpty(e.Item.ImageKey) && lv.SmallImageList.Images.ContainsKey(e.Item.ImageKey))
                        icon = lv.SmallImageList.Images[e.Item.ImageKey];
                    else if (e.Item.ImageIndex >= 0 && e.Item.ImageIndex < lv.SmallImageList.Images.Count)
                        icon = lv.SmallImageList.Images[e.Item.ImageIndex];

                    if (icon != null)
                    {
                        int iy = e.Bounds.Y + (e.Bounds.Height - icon.Height) / 2;
                        e.Graphics.DrawImage(icon, e.Bounds.X + 6, iy, icon.Width, icon.Height);
                        leftPadding = icon.Width + 12;
                    }
                }

                Color textColor = ResolveCellColor(e.SubItem.Text, selected);
                var textRect = new Rectangle(e.Bounds.X + leftPadding, e.Bounds.Y, Math.Max(0, e.Bounds.Width - leftPadding - 6), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.SubItem.Text,
                    BodyFont,
                    textRect,
                    textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };

            lv.HandleCreated += (s, e) => AutoFitListViewColumns(lv);
            lv.SizeChanged += (s, e) => AutoFitListViewColumns(lv);
        }

        public static void DisableAllMnemonics(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is Label lbl) lbl.UseMnemonic = false;
                else if (c is Button btn) btn.UseMnemonic = false;
                else if (c is CheckBox chk) chk.UseMnemonic = false;
                else if (c is RadioButton rb) rb.UseMnemonic = false;

                if (c.HasChildren)
                    DisableAllMnemonics(c);
            }
        }

        /// <summary>
        /// Proportionally scales ListView columns to fill available client width, preventing trailing header gaps.
        /// </summary>
        public static void AutoFitListViewColumns(ListView lv)
        {
            if (lv.View != View.Details || lv.Columns.Count == 0 || lv.ClientSize.Width <= 40)
                return;

            int totalDefined = 0;
            foreach (ColumnHeader col in lv.Columns)
            {
                totalDefined += Math.Max(30, col.Width);
            }

            int targetWidth = Math.Max(100, lv.ClientSize.Width - 20);
            if (totalDefined <= 0 || Math.Abs(targetWidth - totalDefined) <= 4)
                return;

            int used = 0;
            for (int i = 0; i < lv.Columns.Count - 1; i++)
            {
                int scaled = (int)Math.Round(lv.Columns[i].Width * (targetWidth / (double)totalDefined));
                scaled = Math.Max(48, scaled);
                lv.Columns[i].Width = scaled;
                used += scaled;
            }
            lv.Columns[^1].Width = Math.Max(60, targetWidth - used);
        }

        private static Color ResolveCellColor(string text, bool selected)
        {
            if (selected) return TextPrimary;
            string t = text.Trim();
            if (t.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Returned", StringComparison.OrdinalIgnoreCase))
                return SuccessGreen;

            if (t.Equals("Limited", StringComparison.OrdinalIgnoreCase))
                return WarningAmber;

            if (t.Equals("OutOfStock", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Out of Stock", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Suspended", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Overdue", StringComparison.OrdinalIgnoreCase))
                return DangerRed;

            return TextPrimary;
        }
    }
}
