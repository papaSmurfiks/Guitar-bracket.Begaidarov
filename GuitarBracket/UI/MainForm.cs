using Core;
using GuitarBracket.KompasApi;
using KompasApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
<<<<<<< HEAD
    /// <summary>
    /// Главная форма плагина «Кронштейн для гитары».
    /// </summary>
=======
    //TODO: XML-comments
>>>>>>> c188bacf61d949d60241eb3018d81e3b7ff1daa9
    public partial class MainForm : Form
    {
        private readonly GuitarBracketBuilder _builder = new GuitarBracketBuilder();

        private readonly BracketParameters _parameters = new BracketParameters();

        private readonly Dictionary<ParameterType, (TextBox Box, string Title)> _fields =
            new Dictionary<ParameterType, (TextBox Box, string Title)>();

        private bool _isInitializing;

        /// <summary>
        /// Создаёт форму.
        /// </summary>

        public MainForm()
        {

            InitializeComponent();
            InitializeFields();
            InitializeTextBoxes();
        }

        /// <summary>
        /// Записывает начальные значения параметров в поля ввода.
        /// </summary>
        public void InitializeTextBoxes()
        {
            _isInitializing = true;
            foreach (KeyValuePair<ParameterType, (TextBox Box, string Title)> field in _fields)
            {
                double value = _parameters.GetValue(field.Key);
                field.Value.Box.Text = value.ToString(CultureInfo.CurrentCulture);
            }

            _isInitializing = false;
            ValidateAll();
        }

        /// <summary>
        /// Проверяет все поля: пустоту, формат, диапазон и зависимости.
        /// </summary>
        public void ValidateAll()
        {
            if (_isInitializing || _fields.Count == 0)
            {
                return;
            }

            var errors = new List<string>();
            var validFields = new HashSet<ParameterType>();
            var invalidFields = new HashSet<ParameterType>();

            foreach (ParameterType type in Enum.GetValues(typeof(ParameterType)))
            {
                (TextBox box, string title) = _fields[type];
                string error = ValidateField(type, title, box.Text);
                if (error == null)
                {
                    validFields.Add(type);
                }
                else
                {
                    errors.Add(error);
                    invalidFields.Add(type);
                }
            }

            if (validFields.Contains(ParameterType.Length)
                && validFields.Contains(ParameterType.SlotDepth)
                && !_parameters.IsSlotDepthDependencyValid())
            {
                errors.Add(
                    "Глубина паза (l1): Глубина паза слишком велика для заданной длины "
                    + "кронштейна (минимальная толщина стенки — 20 мм)");
                invalidFields.Add(ParameterType.SlotDepth);
            }

            if (validFields.Contains(ParameterType.Width)
                && validFields.Contains(ParameterType.SlotWidth)
                && !_parameters.IsSlotWidthDependencyValid())
            {
                errors.Add(
                    "Ширина паза (b1): Ширина паза слишком велика для заданной ширины "
                    + "кронштейна (минимальная толщина каждой боковой стенки — 20 мм)");
                invalidFields.Add(ParameterType.SlotWidth);
            }

            foreach (KeyValuePair<ParameterType, (TextBox Box, string Title)> field in _fields)
            {
                field.Value.Box.BackColor = invalidFields.Contains(field.Key)
                    ? Color.LightCoral
                    : SystemColors.Window;
            }

            warningsLabel.Text = string.Join(Environment.NewLine, errors);
        }

        private static bool TryParseNumber(string text, out double value)
        {
            const NumberStyles styles = NumberStyles.AllowLeadingWhite
                | NumberStyles.AllowTrailingWhite
                | NumberStyles.AllowLeadingSign
                | NumberStyles.AllowDecimalPoint;

            return double.TryParse(
                text.Replace(',', '.'),
                styles,
                CultureInfo.InvariantCulture,
                out value);
        }

<<<<<<< HEAD
        private void ParameterTextBox_TextChanged(object sender, EventArgs e)
=======
        //TODO: RSDN
        //TODO: duplication
        private void lengthTextBox_TextChanged(object sender, EventArgs e)
>>>>>>> c188bacf61d949d60241eb3018d81e3b7ff1daa9
        {
            ValidateAll();
        }

<<<<<<< HEAD
=======
        //TODO: RSDN
        //TODO: duplication
        private void heightTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateAll();
        }

        //TODO: RSDN
        //TODO: duplication
        private void widthTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateAll();
        }

        //TODO: RSDN
        //TODO: duplication
        private void slotDepthTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateAll();
        }

        //TODO: RSDN
        //TODO: duplication
        private void slotWidthTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateAll();
        }

        //TODO: RSDN
        private void buildButton_Click(object sender, EventArgs e)
        {
            ValidateAll();
            if (!string.IsNullOrEmpty(warningsLabel.Text))
            {
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                _builder.Build(_parameters);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось построить модель:" + Environment.NewLine + exception.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

>>>>>>> c188bacf61d949d60241eb3018d81e3b7ff1daa9
        private void InitializeFields()
        {
            _fields[ParameterType.Length] = (lengthTextBox, "Длина кронштейна (L)");
            _fields[ParameterType.Height] = (heightTextBox, "Высота кронштейна (H)");
            _fields[ParameterType.Width] = (widthTextBox, "Ширина кронштейна (B)");
            _fields[ParameterType.SlotDepth] = (slotDepthTextBox, "Глубина паза (l1)");
            _fields[ParameterType.SlotWidth] = (slotWidthTextBox, "Ширина паза (b1)");

            foreach (KeyValuePair<ParameterType, (TextBox Box, string Title)> field in _fields)
            {
                field.Value.Box.TextChanged += ParameterTextBox_TextChanged;
            }
        }

        

        private string ValidateField(ParameterType type, string title, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return title + ": не введено значение";
            }

            if (!TryParseNumber(text, out double value))
            {
                return title + ": введено некорректное значение";
            }

            if (!_parameters.ValidationParameter(type, value))
            {
                Parameter parameter = _parameters.GetParameter(type);
                return $"{title}: введено значение, не входящее в границы "
                    + $"(от {parameter.MinValue} до {parameter.MaxValue} мм)";
            }

            _parameters.SetValue(type, value);
            return null;
        }

        private void BuildButton_Click(object sender, EventArgs e)
        {
            ValidateAll();
            if (!string.IsNullOrEmpty(warningsLabel.Text))
            {
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                _builder.Build(_parameters);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось построить модель:" + Environment.NewLine + exception.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
