
using System.Windows;

namespace CsvPlotter
{
    public partial class EventInputWindow : Window
    {
        public string EventDescription { get; private set; }

        public EventInputWindow(string existingDescription)
        {
            InitializeComponent();

            EventTextBox.Text = existingDescription;

            Loaded += (s, e) =>
            {
                EventTextBox.Focus();
                EventTextBox.SelectAll();
            };
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EventTextBox.Text))
            {
                MessageBox.Show("Please enter an event description.");
                return;
            }

            EventDescription = EventTextBox.Text.Trim();
            DialogResult = true;
        }
    }
}
