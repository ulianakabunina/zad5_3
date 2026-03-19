namespace zad5_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            // Инициализаторы объектов
            Car car1 = new Car
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car
            {
                brand = "Lada",
                model = "Vesta"
                // year не указываем → останется 2000
            };

            listBox1.Items.Clear();
            listBox1.Items.Add(car1.GetInfo());
            listBox1.Items.Add(car2.GetInfo());
            listBox1.Items.Add(car3.GetInfo());
        }
    }
}
