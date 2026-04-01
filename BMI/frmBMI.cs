using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMI
{
    public partial class frmBMI : Form
    {
        // Controls are declared in the Designer partial class

        public frmBMI()
        {
            InitializeComponent();
            this.Resize += frmBMI_Resize;
        }

        private bool _isDark = false;

        private void btnToggleDark_Click(object sender, EventArgs e)
        {
            _isDark = !_isDark;
            ApplyDarkMode(_isDark);
            // toggle text
            btnToggleDark.Text = _isDark ? "日間模式" : "夜間模式";
        }

        private void ApplyDarkMode(bool dark)
        {
            Color back = dark ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color fore = dark ? Color.FromArgb(230, 230, 230) : SystemColors.ControlText;

            this.BackColor = back;
            foreach (Control c in this.Controls)
            {
                UpdateControlColors(c, back, fore, dark);
            }
        }

        private void UpdateControlColors(Control c, Color back, Color fore, bool dark)
        {
            // Skip some controls to preserve appearance
            if (c is Button)
            {
                // Keep toggle button distinct
                if (c == btnToggleDark)
                {
                    c.BackColor = dark ? Color.FromArgb(50, 50, 50) : SystemColors.ControlLight;
                    c.ForeColor = fore;
                }
                else
                {
                    c.BackColor = dark ? Color.FromArgb(63, 63, 70) : SystemColors.ControlLight;
                    c.ForeColor = fore;
                }
            }
            else if (c is GroupBox)
            {
                c.BackColor = back;
                c.ForeColor = fore;
                foreach (Control child in c.Controls)
                    UpdateControlColors(child, back, fore, dark);
            }
            else if (c is Label || c is TextBox || c is CheckBox)
            {
                c.BackColor = dark ? Color.FromArgb(37, 37, 38) : SystemColors.Window;
                c.ForeColor = fore;
            }
            else
            {
                c.BackColor = back;
                c.ForeColor = fore;
            }
        }

        private void frmBMI_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Call the click handler directly to avoid referencing designer field
                btnCalculate_Click(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private void frmBMI_Resize(object sender, EventArgs e)
        {
            // keep toggle button pinned to top-right (10px margin)
            if (btnToggleDark != null)
            {
                int marginRight = 10;
                int marginBottom = 10;
                btnToggleDark.Location = new Point(this.ClientSize.Width - btnToggleDark.Width - marginRight, this.ClientSize.Height - btnToggleDark.Height - marginBottom);
                btnToggleDark.BringToFront();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Parse inputs
            double height, weight;
            bool isHeightValid = double.TryParse(txtHeight.Text, out height);
            bool isWeightValid = double.TryParse(txtWeight.Text, out weight);

            // Validate height
            if (isHeightValid)
            {
                if (height <= 0)
                {
                    MessageBox.Show("身高必須大於零。", "身高值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("請輸入有效的身高數值。", "身高值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate weight
            if (isWeightValid)
            {
                if (weight <= 0)
                {
                    MessageBox.Show("體重必須大於零。", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("請輸入有效的體重數值。", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Calculate BMI (height in cm to meters)
            double heightMeters = height / 100.0;
            double bmi = weight / (heightMeters * heightMeters);

            // Arrays for results and colors
            string[] strResultList = { "體重過輕", "健康體位", "體位過重", "輕度肥胖", "中度肥胖", "重度肥胖" };
            Color[] colorList = { Color.Blue, Color.Green, Color.Orange, Color.DarkOrange, Color.Red, Color.Purple };

            // Determine result index
            string strResult = "";
            Color colorResult = Color.Black;
            int resultIndex = 0;

            if (bmi < 18.5)
            {
                resultIndex = 0;
            }
            else if (bmi < 24)
            {
                resultIndex = 1;
            }
            else if (bmi < 27)
            {
                resultIndex = 2;
            }
            else if (bmi < 30)
            {
                resultIndex = 3;
            }
            else if (bmi < 35)
            {
                resultIndex = 4;
            }
            else
            {
                resultIndex = 5;
            }

            strResult = strResultList[resultIndex];
            colorResult = colorList[resultIndex];

            lblResult.Text = $"{bmi:F2} ({strResult})";
            lblResult.BackColor = colorResult;

            // Choose an appropriate MessageBoxIcon based on BMI category
            MessageBoxIcon icon;
            if (bmi < 18.5)
            {
                icon = MessageBoxIcon.Information;
            }
            else if (bmi < 24)
            {
                icon = MessageBoxIcon.Information;
            }
            else if (bmi < 27)
            {
                icon = MessageBoxIcon.Question; // mild overweight — prompt/inform
            }
            else if (bmi < 30)
            {
                icon = MessageBoxIcon.Warning;
            }
            else if (bmi < 35)
            {
                icon = MessageBoxIcon.Warning;
            }
            else
            {
                icon = MessageBoxIcon.Error; // severe obesity
            }

            // Show calculation result with icon
            MessageBox.Show($"BMI = {bmi:F2} ({strResult})", "計算結果", MessageBoxButtons.OK, icon);
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {

        }

        private void BMI_Load(object sender, EventArgs e)
        {
            // Initialization code can be added here if needed
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
