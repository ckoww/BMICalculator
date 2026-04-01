using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMI計算機
{
    public partial class frmBMI : Form
    {
        public frmBMI()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            
            bool isWeightValid = double.TryParse(txtWeight.Text, out double weight);
            bool isHeightValid = double.TryParse(txtHeight.Text, out double height);

            if (!isHeightValid)
            {
                if (height <= 0)
                {
                    MessageBox.Show("身高必須大於0", "身高值錯誤" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    MessageBox.Show("身高輸入無效，請輸入數字", "身高值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!isWeightValid)
            {
                if (weight <= 0)
                {
                    MessageBox.Show("體重必須大於0", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    MessageBox.Show("體重輸入無效，請輸入數字", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            height = height / 100; // 將身高從公分轉換為公尺
            double bmi = weight / (height * height);

            string[] strResultList = { "體重過輕", "健康體位", "體位過重", "輕度肥胖", "中度肥胖", "重度肥胖" };
            Color[] colorList = { Color.LightBlue, Color.LightGreen, Color.Pink, Color.Orange, Color.Red, Color.Purple };


            if (bmi > 0)
            {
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

            }
        }
    }
}
