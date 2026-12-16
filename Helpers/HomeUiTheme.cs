using System.Drawing;
using System.Windows.Forms;

namespace ElectricalApp
{
    /// <summary>
    /// 主页检测结果区视觉样式
    /// </summary>
    internal static class HomeUiTheme
    {
        public static readonly Color AppBg = Color.FromArgb(226, 232, 240);
        public static readonly Color CardBg = Color.FromArgb(248, 250, 252);
        public static readonly Color HeaderBg = Color.FromArgb(12, 74, 90);
        public static readonly Color HeaderText = Color.FromArgb(224, 242, 254);
        public static readonly Color ImageViewportBg = Color.FromArgb(15, 23, 42);
        public static readonly Color SummaryPanelBg = Color.FromArgb(12, 74, 90);
        public static readonly Color BadgeNeutral = Color.FromArgb(100, 116, 139);
        public static readonly Color BadgeOk = Color.FromArgb(22, 163, 74);
        public static readonly Color BadgeNg = Color.FromArgb(220, 38, 38);
        public static readonly Color BadgeWait = Color.FromArgb(59, 130, 246);

        public static readonly Font TitleFont = new("Microsoft YaHei UI", 11F, FontStyle.Bold);
        public static readonly Font BadgeFont = new("Microsoft YaHei UI", 10F, FontStyle.Bold);
        public static readonly Font ResultHeroFont = new("Microsoft YaHei UI", 34F, FontStyle.Bold);
        public static readonly Font StatusBadgeFont = new("Microsoft YaHei UI", 12F, FontStyle.Bold);
        public static readonly Font PrimaryButtonFont = new("Microsoft YaHei UI", 13F, FontStyle.Bold);

        public static Label SetupVisionResultCard(
            Panel card,
            string title,
            Label titleLabel,
            PictureBox picture)
        {
            card.SuspendLayout();
            card.BackColor = CardBg;
            card.Padding = new Padding(8);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = HeaderBg,
                Padding = new Padding(12, 0, 8, 0)
            };

            titleLabel.Text = title;
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.AutoSize = false;
            titleLabel.ForeColor = HeaderText;
            titleLabel.Font = TitleFont;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.BackColor = Color.Transparent;

            var badge = new Label
            {
                Dock = DockStyle.Right,
                Width = 58,
                Height = 28,
                Text = "等待",
                ForeColor = Color.White,
                BackColor = BadgeWait,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = BadgeFont,
                Margin = new Padding(0, 7, 0, 7)
            };

            header.Controls.Add(badge);
            header.Controls.Add(titleLabel);

            var imageHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ImageViewportBg,
                Padding = new Padding(8)
            };

            picture.Dock = DockStyle.Fill;
            picture.BackColor = ImageViewportBg;
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            imageHost.Controls.Add(picture);

            card.Controls.Clear();
            card.Controls.Add(imageHost);
            card.Controls.Add(header);
            card.ResumeLayout(true);

            return badge;
        }

        public static void StyleStatusBadge(RadioButton rb, bool? isSuccess)
        {
            rb.AutoCheck = false;
            rb.UseVisualStyleBackColor = false;
            rb.Size = new Size(88, 38);
            rb.Font = StatusBadgeFont;
            rb.TextAlign = ContentAlignment.MiddleCenter;
            rb.FlatStyle = FlatStyle.Flat;
            rb.FlatAppearance.BorderSize = 0;

            Color bg;
            if (!isSuccess.HasValue)
            {
                rb.Text = "NC";
                bg = BadgeNeutral;
            }
            else if (isSuccess.Value)
            {
                rb.Text = "OK";
                bg = BadgeOk;
            }
            else
            {
                rb.Text = "NG";
                bg = BadgeNg;
            }

            rb.BackColor = bg;
            rb.ForeColor = Color.White;
            rb.FlatAppearance.CheckedBackColor = bg;
            rb.FlatAppearance.MouseOverBackColor = bg;
            rb.FlatAppearance.MouseDownBackColor = bg;
        }

        /// <summary>
        /// 卡片角标：优先使用相机判定 visionOk；未判定时再用图片是否加载。
        /// </summary>
        public static void StyleVisionPathBadge(Label badge, string? plannedPath, bool loaded, bool? visionOk)
        {
            badge.ForeColor = Color.White;
            if (string.IsNullOrWhiteSpace(plannedPath))
            {
                badge.Text = "无路径";
                badge.BackColor = BadgeNeutral;
                return;
            }

            if (visionOk.HasValue)
            {
                if (visionOk.Value)
                {
                    badge.Text = "OK";
                    badge.BackColor = BadgeOk;
                }
                else
                {
                    badge.Text = "NG";
                    badge.BackColor = BadgeNg;
                }
                return;
            }

            if (loaded)
            {
                badge.Text = "OK";
                badge.BackColor = BadgeOk;
            }
            else
            {
                badge.Text = "加载失败";
                badge.BackColor = BadgeNg;
            }
        }

        public static void StyleMainResultLabel(Label lab, string text)
        {
            lab.Text = text;
            lab.TextAlign = ContentAlignment.MiddleCenter;
            lab.Font = ResultHeroFont;
            lab.ForeColor = Color.White;
            lab.BackColor = text switch
            {
                "OK" => BadgeOk,
                "NOK" => BadgeNg,
                _ => BadgeNeutral
            };
        }

        public static void SetupSummaryPanel(
            Panel panel,
            Label labResult,
            Label lblVision1,
            RadioButton radVision1,
            Label lblVision2,
            RadioButton radVision2,
            Label lblCurrent,
            RadioButton radCurrent,
            Button btnCheck)
        {
            panel.BackColor = SummaryPanelBg;
            panel.Padding = new Padding(16, 12, 16, 12);

            var lblSummary = new Label
            {
                Text = "检测汇总",
                AutoSize = true,
                Location = new Point(16, 10),
                ForeColor = HeaderText,
                Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(lblSummary);

            labResult.Location = new Point(16, 40);
            labResult.Size = new Size(412, 86);
            labResult.BorderStyle = BorderStyle.None;
            StyleMainResultLabel(labResult, labResult.Text);

            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.FlatAppearance.BorderSize = 0;
            btnCheck.Location = new Point(16, 136);
            btnCheck.Size = new Size(412, 50);
            btnCheck.Font = PrimaryButtonFont;
            btnCheck.BackColor = Color.White;
            btnCheck.ForeColor = HeaderBg;
            btnCheck.Cursor = Cursors.Hand;

            lblCurrent.Text = "电流检测";
            lblCurrent.ForeColor = HeaderText;
            lblCurrent.Font = TitleFont;
            lblCurrent.Location = new Point(16, 200);
            lblCurrent.AutoSize = true;
            radCurrent.Location = new Point(320, 194);
            StyleStatusBadge(radCurrent, null);

            lblVision1.Text = "视觉 ①";
            lblVision1.ForeColor = HeaderText;
            lblVision1.Font = TitleFont;
            lblVision1.Location = new Point(16, 248);
            lblVision1.AutoSize = true;
            radVision1.Location = new Point(320, 242);

            lblVision2.Text = "视觉 ②";
            lblVision2.ForeColor = HeaderText;
            lblVision2.Font = TitleFont;
            lblVision2.Location = new Point(16, 296);
            lblVision2.AutoSize = true;
            radVision2.Location = new Point(320, 290);
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = CardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.RowTemplate.Height = 40;
            grid.GridColor = Color.FromArgb(203, 213, 225);
        }

        /// <summary>实心主按钮（与首页主操作一致）</summary>
        public static void StylePrimaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = HeaderBg;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 90, 110);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 47, 58);
        }

        /// <summary>
        /// 底栏：左侧翻页与顶栏同色，右侧日志用浅底大字，避免青底上的小字看不清。
        /// </summary>
        public static void StyleFooter(
            Panel footer,
            TableLayoutPanel split,
            Panel pageHost,
            Button prev,
            Label pageInfo,
            Button next,
            TextBox log)
        {
            var rail = Color.FromArgb(0, 139, 139);
            var ink = Color.FromArgb(15, 23, 42);
            var paper = Color.FromArgb(255, 252, 245);

            if (footer.Parent is TableLayoutPanel grid)
            {
                int row = grid.GetRow(footer);
                if (row >= 0 && row < grid.RowStyles.Count)
                    grid.RowStyles[row] = new RowStyle(SizeType.Absolute, 92F);
            }

            footer.BackColor = rail;
            footer.Padding = new Padding(8, 8, 10, 8);
            split.BackColor = rail;
            if (split.ColumnStyles.Count > 0)
                split.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, 760F);

            pageHost.BackColor = rail;

            void pageButton(Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Color.White;
                b.ForeColor = rail;
                b.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
                b.Size = new Size(128, 44);
                b.Cursor = Cursors.Hand;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 242, 254);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(186, 230, 253);
            }

            pageButton(prev);
            pageButton(next);

            pageInfo.ForeColor = Color.White;
            pageInfo.BackColor = rail;
            pageInfo.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
            pageInfo.AutoSize = true;
            pageInfo.MinimumSize = new Size(280, 44);
            pageInfo.TextAlign = ContentAlignment.MiddleLeft;

            log.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular);
            log.BackColor = paper;
            log.ForeColor = ink;
            log.BorderStyle = BorderStyle.None;
            log.Margin = new Padding(12, 4, 4, 4);
            log.WordWrap = true;
        }

        /// <summary>线框次要按钮</summary>
        public static void StyleSecondaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            b.FlatAppearance.BorderSize = 1;
            b.BackColor = CardBg;
            b.ForeColor = Color.FromArgb(51, 65, 85);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        }
    }
}
