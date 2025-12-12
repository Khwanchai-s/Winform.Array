namespace Winform.Array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;
            int[] numbers = new int[data.Length];
            for (int i = 0; i < data.Length; i++)  // วนลูปแปลงค่าที่รับมาเป็นตัวเลข
            {
                if (int.TryParse(data[i], out int number))
                {
                    numbers[i] = number;
                }
                else
                {
                    numbers[i] = 0; // Default to 0 กรณีแปลงไม่สำเร็จ
                }
            }
            //คำนวณผลรวม ของตัวเลข
            int sum = 0;
            for(int i =0; i < numbers.Length;i++)  //วนรอบตามจำนวนสมาชิกในอาเรย์
            {
                sum += numbers[i];    //รวมค่าเข้าไปในตัวแปร sum
            }
            //คำนวนค่าเฉลี่ย
            //double average = (double)sum / numbers.Length;
            double average = Convert.ToDouble(sum) / numbers.Length;
            //แสดงผลลัพธ์
            lblCount.Text = "จำนวนสมาชิกข้อมูล : " + numbers.Length;
            lblSum.Text = "ผลรวม : " + sum;
            lblAverage.Text = "ค่าเฉลี่ย : " + average;
        }
    }
}
