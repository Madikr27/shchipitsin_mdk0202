using System.Windows;

namespace DEMO0202
{
    public partial class RatingChangeWindow : Window
    {
        public double NewRating { get; private set; }
        public string Reason { get; private set; }
        private partners_ partner;

        public RatingChangeWindow(partners_ partner)
        {
            InitializeComponent();
            this.partner = partner;
            RatingSlider.Value = partner.reiting ?? 5;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReasonTextBox.Text))
            {
                MessageBox.Show("Укажите причину изменения рейтинга", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewRating = RatingSlider.Value;
            Reason = ReasonTextBox.Text;
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}