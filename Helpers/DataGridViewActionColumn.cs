

using System;
using System.Drawing;
using System.Windows.Forms;

/// <summary>
/// DataGridView操作列（编辑+删除按钮在同一列）
/// </summary>
public class DataGridViewActionColumn : DataGridViewColumn
{
    // 自定义事件：操作按钮点击（传递行数据和操作类型）
    public event Action<object, string> ActionButtonClicked;

    public DataGridViewActionColumn() : base(new DataGridViewActionCell())
    {
        HeaderText = "操作"; // 列标题
        Width = 220; // 列宽度，可根据需要调整
    }

    // 重写单元格模板，确保列类型正确
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            if (value != null && !value.GetType().IsAssignableFrom(typeof(DataGridViewActionCell)))
            {
                throw new InvalidCastException("单元格必须是DataGridViewActionCell类型");
            }
            base.CellTemplate = value;
        }
    }

    // 内部单元格类：承载编辑/删除按钮
    private class DataGridViewActionCell : DataGridViewTextBoxCell
    {
        private Panel _panel;
        private Button _btnEdit;
        private Button _btnDelete;

        public DataGridViewActionCell()
        {
            // 初始化面板和按钮
            _panel = new Panel {  };
            _btnEdit = new Button
            {
                Text = "编辑",
                Width = 100,
                Dock = DockStyle.Left,
                //FlatStyle = FlatStyle.Flat,
                BackColor = Color.LightBlue
            };
            _btnDelete = new Button
            {
                Text = "删除",
                Width = 100,
                Dock = DockStyle.Right,
                //FlatStyle = FlatStyle.Flat,
                BackColor = Color.LightCoral
            };

            // 按钮点击事件
            _btnEdit.Click += (s, e) => OnButtonClick("编辑");
            _btnDelete.Click += (s, e) => OnButtonClick("删除");

            // 将按钮添加到面板
            _panel.Controls.Add(_btnEdit);
            _panel.Controls.Add(_btnDelete);
        }

        // 触发操作事件，传递行数据和操作类型
        private void OnButtonClick(string actionType)
        {
            if (DataGridView == null || RowIndex < 0) return;
            var rowData = DataGridView.Rows[RowIndex].DataBoundItem; // 获取绑定的行数据
            ((DataGridViewActionColumn)OwningColumn).ActionButtonClicked?.Invoke(rowData, actionType);
        }

        // 重写单元格绘制，嵌入面板控件
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);

            var f = cellStyle?.Font ?? DataGridView?.DefaultCellStyle?.Font;
            if (f != null)
            {
                _btnEdit.Font = f;
                _btnDelete.Font = f;
            }

            // 调整面板位置和大小，适配单元格
            _panel.Bounds = new Rectangle(cellBounds.X + 5, cellBounds.Y + 2, cellBounds.Width - 10, cellBounds.Height - 4);
            if (!DataGridView.Controls.Contains(_panel))
            {
                DataGridView.Controls.Add(_panel);
                _panel.BringToFront();
            }
        }
    }
}