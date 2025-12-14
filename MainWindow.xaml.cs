using MySql.Data.MySqlClient;
using System.Data;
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
        string PageName;
        string Tag;
        string Uid;
        string Command;
        MySqlConnection conn;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        readonly string connStr = "Server = 95.183.12.18; Port = 3306; Database = storage; user = admin; password = sexbomba";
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
        private void StorageMouseDown(object sender, MouseButtonEventArgs e) => AnimateButton(((Border)sender).Name);

        private void RadioButton_Click(object sender, RoutedEventArgs e) => dataGrid.ItemsSource = LoadData($"Select * From {((RadioButton)sender).Tag}", ((RadioButton)sender).Tag.ToString()).DefaultView;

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

        public DataTable LoadData(string command, string Name)
        {
            PageName = Name;
            Command = command;
            DataTable DataTable = new DataTable();
            using (conn = new MySqlConnection($"{connStr}"))
            {
                try
                {
                    conn.Open();
                    using (cmd = new MySqlCommand($"{Command}", conn))
                    {
                        adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(DataTable);
                    }
                    conn.Close();
                    return DataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.HResult.ToString());
                    return DataTable;
                }
            }
        }

        private void DltBtn_Click(object sender, RoutedEventArgs e)
        {
            int ID = 0;
            try
            {
                using (conn = new MySqlConnection(connStr))
                {
                    var cellContent = dataGrid.Columns[0].GetCellContent(dataGrid.SelectedItem);
                    if (cellContent is TextBlock textBlock)
                    {
                        ID = int.Parse(textBlock.Text);
                    }
                    string quer = $"DELETE FROM {PageName} WHERE Номер = '{ID}'";
                    cmd = new MySqlCommand(quer, conn);
                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            dataGrid.ItemsSource = LoadData(Command, PageName).DefaultView;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            DataSet dataSet = new DataSet();
            DataTable dataTable = ((DataView)dataGrid.ItemsSource).Table;
            dataTable.TableName = PageName;
            dataSet.Tables.Add(dataTable);
            try
            {
                using (conn = new MySqlConnection(connStr))
                {
                    adapter = new MySqlDataAdapter();
                    adapter.SelectCommand = new MySqlCommand(Command, conn);
                    var builder = new MySqlCommandBuilder(adapter);

                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.Update(dataSet, PageName);
                }
                dataSet.Reset();
                dataGrid.ItemsSource = LoadData(Command, PageName).DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}