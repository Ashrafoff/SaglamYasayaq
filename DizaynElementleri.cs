using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    public static class Tema
    {
        public static readonly Color ArxaFon = Color.FromArgb(10, 18, 42);
        public static readonly Color YanPanel = Color.FromArgb(12, 26, 58);
        public static readonly Color KartFon = Color.FromArgb(18, 34, 68);
        public static readonly Color AktivButton = Color.FromArgb(37, 99, 235);
        public static readonly Color YaziAg = Color.FromArgb(241, 245, 249);
        public static readonly Color YaziSolgun = Color.FromArgb(148, 163, 184);
        public static readonly Color Mavi = Color.FromArgb(56, 189, 248);
        public static readonly Color Yasil = Color.FromArgb(52, 211, 153);
        public static readonly Color Sari = Color.FromArgb(251, 191, 36);
        public static readonly Color Benovseyi = Color.FromArgb(167, 139, 250);
    }

    public class YuvarlaqPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int KuncRadiusu { get; set; } = 16;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BaslangicReng { get; set; } = Tema.KartFon;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SonReng { get; set; } = Tema.KartFon;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CerceveReng { get; set; } = Color.FromArgb(35, 55, 100);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CerceveQalinligi { get; set; } = 1;

        public YuvarlaqPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = Tema.KartFon;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color anaReng = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : Tema.ArxaFon;
            e.Graphics.Clear(anaReng);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (GraphicsPath path = Qabig(rect, KuncRadiusu))
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, BaslangicReng, SonReng, 45f))
            {
                e.Graphics.FillPath(brush, path);
                if (CerceveQalinligi > 0)
                {
                    using (Pen pen = new Pen(CerceveReng, CerceveQalinligi))
                        e.Graphics.DrawPath(pen, path);
                }
            }
        }

        public static GraphicsPath Qabig(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0) { path.AddRectangle(rect); return path; }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class YuvarlaqButton : Button
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int KuncRadiusu { get; set; } = 12;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color NormalReng { get; set; } = Color.Transparent;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HoverReng { get; set; } = Color.FromArgb(25, 45, 90);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color AktivReng { get; set; } = Tema.AktivButton;

        private bool _aktiv;
        private bool _uzerindedir;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Aktiv
        {
            get => _aktiv;
            set { _aktiv = value; Invalidate(); }
        }

        public YuvarlaqButton()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Tema.YanPanel;
            ForeColor = Tema.YaziAg;
            Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(15, 0, 0, 0);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _uzerindedir = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _uzerindedir = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color anaReng = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : Tema.YanPanel;
            e.Graphics.Clear(anaReng);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Color fon = _aktiv ? AktivReng : (_uzerindedir ? HoverReng : NormalReng);
            if (fon != Color.Transparent)
            {
                using (GraphicsPath path = YuvarlaqPanel.Qabig(rect, KuncRadiusu))
                using (SolidBrush brush = new SolidBrush(fon))
                    e.Graphics.FillPath(brush, path);
            }

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            if (TextAlign == ContentAlignment.MiddleCenter)
                flags |= TextFormatFlags.HorizontalCenter;
            else
                flags |= TextFormatFlags.Left;

            Rectangle textRect = new Rectangle(Padding.Left, 0, Math.Max(0, Width - Padding.Left - 8), Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, ForeColor, flags);
        }
    }

    public class YuvarlaqProgressBar : Control
    {
        private int _deyer = 50;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Deyer
        {
            get => _deyer;
            set { _deyer = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Maksimum { get; set; } = 100;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color DoluReng { get; set; } = Tema.Mavi;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BosReng { get; set; } = Color.FromArgb(30, 48, 88);

        public YuvarlaqProgressBar()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 10;
            DoubleBuffered = true;
            BackColor = Tema.KartFon;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color anaReng = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : Tema.KartFon;
            e.Graphics.Clear(anaReng);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (Width <= 2 || Height <= 2) return;
            int r = Height / 2;
            Rectangle arxa = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = YuvarlaqPanel.Qabig(arxa, r))
            using (SolidBrush brush = new SolidBrush(BosReng))
                e.Graphics.FillPath(brush, path);

            float faiz = Maksimum > 0 ? Math.Min(1f, Math.Max(0f, (float)_deyer / Maksimum)) : 0;
            if (faiz > 0)
            {
                int doluEn = Math.Max(Height, (int)((Width - 1) * faiz));
                Rectangle dolu = new Rectangle(0, 0, Math.Min(doluEn, Width - 1), Height - 1);
                using (GraphicsPath path = YuvarlaqPanel.Qabig(dolu, r))
                using (SolidBrush brush = new SolidBrush(DoluReng))
                    e.Graphics.FillPath(brush, path);
            }
        }
    }

    public class DaireviProgress : Control
    {
        private int _faiz = 52;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Faiz
        {
            get => _faiz;
            set { _faiz = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color QovsReng { get; set; } = Tema.Yasil;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ArxaQovsReng { get; set; } = Color.FromArgb(35, 55, 100);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AltYazi { get; set; } = "Tamamlanma";

        public DaireviProgress()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Size = new Size(160, 160);
            DoubleBuffered = true;
            BackColor = Tema.KartFon;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color anaReng = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : Tema.KartFon;
            e.Graphics.Clear(anaReng);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int qalinliq = 14;
            Rectangle rect = new Rectangle(qalinliq, qalinliq, Width - qalinliq * 2, Height - qalinliq * 2);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (Pen arxaPen = new Pen(ArxaQovsReng, qalinliq))
                e.Graphics.DrawEllipse(arxaPen, rect);

            using (Pen onuPen = new Pen(QovsReng, qalinliq) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                float bucaq = 360f * _faiz / 100f;
                if (bucaq > 0) e.Graphics.DrawArc(onuPen, rect, -90, bucaq);
            }

            using (Font bigFont = new Font("Segoe UI", 22f, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            {
                TextRenderer.DrawText(e.Graphics, $"{_faiz}%", bigFont,
                    new Rectangle(0, Height / 2 - 26, Width, 38),
                    Tema.YaziAg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(e.Graphics, AltYazi, smallFont,
                    new Rectangle(0, Height / 2 + 12, Width, 22),
                    Tema.YaziSolgun, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public class XettQrafik : Control
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float[] Deyerler { get; set; } = { 30, 58, 45, 78, 72 };

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] Etiketler { get; set; } = { "B.e.", "Ç.a.", "Ç.", "C.a.", "C." };

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color XettReng { get; set; } = Tema.Mavi;

        public XettQrafik()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = Tema.KartFon;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color anaReng = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : Tema.KartFon;
            e.Graphics.Clear(anaReng);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (Deyerler == null || Deyerler.Length < 2) return;

            int sol = 20, sag = 20, ust = 16, alt = 28;
            int w = Width - sol - sag;
            int h = Height - ust - alt;
            if (w <= 0 || h <= 0) return;

            float max = Math.Max(1f, Deyerler.Max());
            PointF[] noqteler = new PointF[Deyerler.Length];
            for (int i = 0; i < Deyerler.Length; i++)
            {
                float x = sol + (w * i / (float)(Deyerler.Length - 1));
                float y = ust + h - (h * (Deyerler[i] / max) * 0.85f);
                noqteler[i] = new PointF(x, y);
            }

            using (Pen oxPen = new Pen(Color.FromArgb(45, 65, 110), 1))
                e.Graphics.DrawLine(oxPen, sol, ust + h, Width - sag, ust + h);

            using (GraphicsPath fillPath = new GraphicsPath())
            {
                fillPath.AddLines(noqteler);
                fillPath.AddLine(noqteler.Last().X, ust + h, noqteler.First().X, ust + h);
                fillPath.CloseFigure();
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(
                    new Rectangle(sol, ust, w, h),
                    Color.FromArgb(90, XettReng), Color.FromArgb(5, XettReng), LinearGradientMode.Vertical))
                {
                    e.Graphics.FillPath(fillBrush, fillPath);
                }
            }

            using (Pen xettPen = new Pen(XettReng, 2.5f))
                e.Graphics.DrawLines(xettPen, noqteler);

            using (Font f = new Font("Segoe UI", 8.5f))
            using (Pen pointPen = new Pen(XettReng, 1.5f))
            {
                for (int i = 0; i < noqteler.Length; i++)
                {
                    e.Graphics.FillEllipse(Brushes.White, noqteler[i].X - 3.5f, noqteler[i].Y - 3.5f, 7, 7);
                    e.Graphics.DrawEllipse(pointPen, noqteler[i].X - 4, noqteler[i].Y - 4, 8, 8);
                    if (Etiketler != null && i < Etiketler.Length)
                    {
                        TextRenderer.DrawText(e.Graphics, Etiketler[i], f,
                            new Rectangle((int)noqteler[i].X - 20, ust + h + 6, 40, 20),
                            Tema.YaziSolgun, TextFormatFlags.HorizontalCenter);
                    }
                }
            }
        }
    }
    public static class Hedefler
    {
        public static double AddimDeyer { get; set; } = 4120;
        public static double AddimHedef { get; set; } = 8000;

        public static double SuDeyer { get; set; } = 1;
        public static double SuHedef { get; set; } = 8;

        public static double QidaDeyer { get; set; } = 1;
        public static double QidaHedef { get; set; } = 3;

        public static double YuxuDeyer { get; set; } = 6.5;
        public static double YuxuHedef { get; set; } = 8;

      
        public static float[] HeftelikAktivlik { get; set; } = { 40, 65, 55, 82, 70, 90, 76 };
        public static string[] HefteGunleri { get; set; } = { "B.e.", "Ç.a.", "Ç.", "C.a.", "C.", "Ş.", "B." };
    }
}