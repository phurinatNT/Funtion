namespace Funtion104
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        string firstName;
        string lastName;
        string userName;
        string password;
        string confirmPassword;
        bool isValid;

        // ตรวจสอบชื่อ (ต้องไม่ต่ำกว่า 4 ตัวอักษร)
        private void checkFirstName()
        {
            firstName = textBox1.Text;
            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("กรุณากรอกชื่อ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            if (firstName.Length < 4)
            {
                MessageBox.Show("ชื่อต้องไม่ต่ำกว่า 4 ตัวอักษร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            isValid = true;
        }

        // ตรวจสอบนามสกุล (ต้องไม่ต่ำกว่า 4 ตัวอักษร)
        private void checkLastName()
        {
            lastName = textBox5.Text;
            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("กรุณากรอกนามสกุล", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            if (lastName.Length < 4)
            {
                MessageBox.Show("นามสกุลต้องไม่ต่ำกว่า 4 ตัวอักษร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            isValid = true;
        }

        // ตรวจสอบชื่อบัญชีผู้ใช้ (ต้องไม่เกิน 20 ตัวอักษร)
        private void checkUserName()
        {
            userName = textBox2.Text;
            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("กรุณากรอกชื่อบัญชีผู้ใช้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            if (userName.Length > 20)
            {
                MessageBox.Show("ชื่อบัญชีผู้ใช้ต้องไม่เกิน 20 ตัวอักษร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            isValid = true;
        }

        // ตรวจสอบรหัสผ่าน (ไม่ต่ำกว่า 8 ตัวอักษร)
        private void checkPassword()
        {
            password = textBox3.Text;
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("กรุณากรอกรหัสผ่าน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("รหัสผ่านต้องไม่ต่ำกว่า 8 ตัวอักษร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }

            isValid = true;
        }

        // ตรวจสอบยืนยันรหัสผ่าน (รหัสผ่านต้องตรงกัน)
        private void checkConfirmPassword()
        {
            confirmPassword = textBox4.Text;
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("กรุณายืนยันรหัสผ่าน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return;
            }
            {
                if (password != confirmPassword)
                {
                    MessageBox.Show("รหัสผ่านไม่ตรงกัน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isValid = false;
                    return;
                }
                isValid = true;
            }
        }
        // ปุ่มสมัครสมาชิก
        private void button1_Click(object sender, EventArgs e)
        {
            // ตรวจสอบข้อมูลทั้งหมด
            checkFirstName();
            if (!isValid) return;

            checkLastName();
            if (!isValid) return;

            checkUserName();
            if (!isValid) return;

            checkPassword();
            if (!isValid) return;

            checkConfirmPassword();
            if (!isValid) return;

            // ถ้าผ่านทุกเงื่อนไข
            MessageBox.Show("สมัครสมาชิกสำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
