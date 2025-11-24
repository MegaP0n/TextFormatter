using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TextFormatter
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация после загрузки окна
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            isInitialized = true;

            // Подписываемся на события изменения текста в полях диапазона
            txtStart.TextChanged += RangeTextChanged;
            txtEnd.TextChanged += RangeTextChanged;

            UpdateControlsState();
        }

        // Валидация ввода - только числа
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        // Обновление состояния контролов при изменении диапазона
        private void RangeTextChanged(object sender, TextChangedEventArgs e)
        {
            if (isInitialized)
            {
                UpdateControlsState();
            }
        }

        // Проверка корректности диапазона и обновление состояния контролов
        private void UpdateControlsState()
        {
            // Проверяем, что контролы инициализированы
            if (txtStart == null || txtEnd == null || rtbText == null)
                return;

            if (int.TryParse(txtStart.Text, out int start) &&
                int.TryParse(txtEnd.Text, out int end))
            {
                try
                {
                    string text = new TextRange(rtbText.Document.ContentStart, rtbText.Document.ContentEnd).Text;
                    bool isValidRange = start >= 0 && end >= start && end <= text.Length;

                    SetControlsEnabled(isValidRange);
                }
                catch
                {
                    SetControlsEnabled(false);
                }
            }
            else
            {
                // Деактивируем все, если числа некорректны
                SetControlsEnabled(false);
            }
        }

        private void SetControlsEnabled(bool isEnabled)
        {
            if (btnBold != null) btnBold.IsEnabled = isEnabled;
            if (btnItalic != null) btnItalic.IsEnabled = isEnabled;
            if (btnUnderline != null) btnUnderline.IsEnabled = isEnabled;
            if (btnClear != null) btnClear.IsEnabled = isEnabled;
            if (cmbFontSize != null) cmbFontSize.IsEnabled = isEnabled;
            if (cmbColor != null) cmbColor.IsEnabled = isEnabled;
        }

        // Получение текстового диапазона по индексам
        private TextRange GetTextRange(int start, int end)
        {
            TextPointer startPointer = GetTextPointerAtOffset(rtbText.Document.ContentStart, start);
            TextPointer endPointer = GetTextPointerAtOffset(rtbText.Document.ContentStart, end);

            return new TextRange(startPointer, endPointer);
        }

        // Получение TextPointer по смещению
        private TextPointer GetTextPointerAtOffset(TextPointer start, int offset)
        {
            TextPointer pointer = start;
            int count = 0;

            while (pointer != null)
            {
                if (pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = pointer.GetTextInRun(LogicalDirection.Forward);
                    if (count + textRun.Length >= offset)
                    {
                        return pointer.GetPositionAtOffset(offset - count);
                    }
                    count += textRun.Length;
                }

                pointer = pointer.GetNextContextPosition(LogicalDirection.Forward);
            }

            return rtbText.Document.ContentEnd;
        }

        // Обработчики кнопок
        private void BtnBold_Click(object sender, RoutedEventArgs e)
        {
            ApplyFormatting(range =>
            {
                range.ApplyPropertyValue(TextElement.FontWeightProperty,
                    range.GetPropertyValue(TextElement.FontWeightProperty).Equals(FontWeights.Bold) ?
                    FontWeights.Normal : FontWeights.Bold);
            });
        }

        private void BtnItalic_Click(object sender, RoutedEventArgs e)
        {
            ApplyFormatting(range =>
            {
                range.ApplyPropertyValue(TextElement.FontStyleProperty,
                    range.GetPropertyValue(TextElement.FontStyleProperty).Equals(FontStyles.Italic) ?
                    FontStyles.Normal : FontStyles.Italic);
            });
        }

        private void BtnUnderline_Click(object sender, RoutedEventArgs e)
        {
            ApplyFormatting(range =>
            {
                if (range.GetPropertyValue(Inline.TextDecorationsProperty) is TextDecorationCollection decorations &&
                    decorations.Contains(TextDecorations.Underline[0]))
                {
                    range.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
                }
                else
                {
                    range.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
                }
            });
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ApplyFormatting(range =>
            {
                range.ClearAllProperties();
            });
        }

        private void CmbFontSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isInitialized) return;

            if (cmbFontSize.SelectedItem is ComboBoxItem item && double.TryParse(item.Content.ToString(), out double fontSize))
            {
                ApplyFormatting(range =>
                {
                    range.ApplyPropertyValue(TextElement.FontSizeProperty, fontSize);
                });
            }
        }

        private void CmbColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isInitialized) return;

            if (cmbColor.SelectedItem is ComboBoxItem item)
            {
                Color color = Colors.Black;
                switch (item.Content.ToString())
                {
                    case "Red": color = Colors.Red; break;
                    case "Green": color = Colors.Green; break;
                    case "Blue": color = Colors.Blue; break;
                    case "Purple": color = Colors.Purple; break;
                    case "Orange": color = Colors.Orange; break;
                }

                ApplyFormatting(range =>
                {
                    range.ApplyPropertyValue(TextElement.ForegroundProperty, new SolidColorBrush(color));
                });
            }
        }

        // Общий метод применения форматирования
        private void ApplyFormatting(Action<TextRange> formattingAction)
        {
            if (!isInitialized) return;

            if (int.TryParse(txtStart.Text, out int start) &&
                int.TryParse(txtEnd.Text, out int end))
            {
                try
                {
                    TextRange range = GetTextRange(start, end);
                    formattingAction(range);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при применении форматирования: {ex.Message}");
                }
            }
        }
    }
}
