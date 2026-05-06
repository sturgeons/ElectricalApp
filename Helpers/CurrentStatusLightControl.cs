using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ElectricalApp
{
    /// <summary>
    /// 电流项右侧状态灯：待检测红色，合格绿色，不合格更亮红色（静态，无动画）。
    /// </summary>
    public sealed class CurrentStatusLightControl : Control
    {
        /// <summary>待检测（未出结果 / 复位后）</summary>
        private static readonly Color IdleRed = Color.FromArgb(178, 45, 45);
        private static readonly Color PassGreen = Color.FromArgb(46, 204, 113);
        /// <summary>不合格（已判定超差）</summary>
        private static readonly Color FailRed = Color.FromArgb(231, 76, 60);

        private LightState _state = LightState.Idle;

        public CurrentStatusLightControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            TabStop = false;
            Size = new Size(40, 40);
            MinimumSize = new Size(28, 28);
        }

        public void SetIdle()
        {
            _state = LightState.Idle;
            Invalidate();
        }

        public void SetPass()
        {
            _state = LightState.Pass;
            Invalidate();
        }

        public void SetFail()
        {
            _state = LightState.Fail;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var w = ClientSize.Width;
            var h = ClientSize.Height;
            if (w < 6 || h < 6) return;

            var fill = _state switch
            {
                LightState.Pass => PassGreen,
                LightState.Fail => FailRed,
                _ => IdleRed,
            };

            int pad = 4;
            var rect = new Rectangle(pad, pad, w - pad * 2, h - pad * 2);
            if (rect.Width < 2 || rect.Height < 2) return;

            using var br = new SolidBrush(fill);
            g.FillEllipse(br, rect);
            using var edge = new Pen(Color.FromArgb(90, 60, 60, 60), 1f);
            g.DrawEllipse(edge, rect);
        }

        private enum LightState
        {
            Idle,
            Pass,
            Fail
        }
    }
}
