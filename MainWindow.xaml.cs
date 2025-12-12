using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace YandexMusic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Dictionary<string, bool> _rotationStates = new()
        {
            { "storage", true },
            { "suply", true },
            { "workers", true },
        };

        private Dictionary<string, RotateTransform> _rotateTransforms = [];
        private Dictionary<string, UIElement> _buttonPanels = [];

        public MainWindow()
        {
            InitializeComponent();

            _rotateTransforms["storage"] = storageRotate;
            _rotateTransforms["suply"] = suplyRotate;
            _rotateTransforms["workers"] = workersRotate;

            _buttonPanels["storage"] = storageButtons;
            _buttonPanels["suply"] = suplyButtons;
            _buttonPanels["workers"] = workersButtons;
        }

        private void AnimateButton(string buttonKey)
        {
            var rotateTransform = _rotateTransforms[buttonKey];
            var buttonsPanel = _buttonPanels[buttonKey];
            var isRotated = _rotationStates[buttonKey];

            DoubleAnimation animation = new()
            {
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseInOut }
            };

            if (isRotated)
            {
                animation.To = -90;
                buttonsPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                animation.To = 0;
                buttonsPanel.Visibility = Visibility.Visible;
            }

            _rotationStates[buttonKey] = !isRotated;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, animation);
        }

        private void StorageMouseDown(object sender, MouseButtonEventArgs e) => AnimateButton("storage");
        private void SuplyMouseDown(object sender, MouseButtonEventArgs e) => AnimateButton("suply");
        private void WorkersMouseDown(object sender, MouseButtonEventArgs e) => AnimateButton("workers");
        

        

    }
}