using System.IO;
namespace FP_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            using (FileStream myfile = new FileStream("startproj.txt", FileMode.OpenOrCreate, FileAccess.Write))

            using (StreamWriter mywriter = new StreamWriter(myfile))
            {
                mywriter.WriteLine("Start planning your project here>>>");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (FileStream file1 = new FileStream("startproj.txt", FileMode.Open, FileAccess.Read))
            using (StreamReader myreader = new StreamReader(file1))
            {
                textBox1.Text = myreader.ReadToEnd();
            }
        }
       
    }
}
