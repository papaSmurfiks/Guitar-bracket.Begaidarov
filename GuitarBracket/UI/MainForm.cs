using Core;
using GuitarBracket.KompasApi;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace UI
{
    /// <summary>
    /// Главная форма плагина «Кронштейн для гитары».
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Построитель модели кронштейна в КОМПАС-3D.
        /// </summary>
        private readonly GuitarBracketBuilder _builder = new GuitarBracketBuilder();

        /// <summary>
        /// Параметры кронштейна, введённые пользователем.
        /// </summary>
        private readonly BracketParameters _parameters = new BracketParameters();

        /// <summary>
        /// Поля ввода, сгруппированные по типам параметров.
        /// </summary>
        private readonly Dictionary<ParameterType, TextBox> _fields =
            new Dictionary<ParameterType, TextBox>();

        /// <summary>
        /// True, пока поля заполняются начальными значениями (проверка отключена).
        /// </summary>
        private bool _isInitializing;

        /// <summary>
        /// True, если результат последней проверки полей не содержит ошибок.
        /// </summary>
        private bool _isValid;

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
        /// Преобразует текст в число, допуская точку и запятую как разделитель.
        /// </summary>
        /// <param name="text">Введённый текст.</param>
        /// <param name="value">Результат преобразования.</param>
        /// <returns>True, если текст удалось преобразовать в число.</returns>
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

        /// <summary>
        /// Связывает типы параметров с полями ввода и подписывается на изменение текста.
        /// </summary>
        private void InitializeFields()
        {
            _fields[ParameterType.Length] = lengthTextBox;
            _fields[ParameterType.Height] = heightTextBox;
            _fields[ParameterType.Width] = widthTextBox;
            _fields[ParameterType.SlotDepth] = slotDepthTextBox;
            _fields[ParameterType.SlotWidth] = slotWidthTextBox;
            _fields[ParameterType.OuterFilletRadius] = outerFilletTextBox;
            _fields[ParameterType.SlotFilletRadius] = slotFilletTextBox;

            foreach (TextBox box in _fields.Values)
            {
                box.TextChanged += ParameterTextBox_TextChanged;
                errorProvider.SetIconAlignment(box, ErrorIconAlignment.MiddleLeft);
            }
        }

        /// <summary>
        /// Записывает начальные значения параметров в поля ввода
        /// и включает или отключает поля скруглений по флажкам.
        /// </summary>
        private void InitializeTextBoxes()
        {
            _isInitializing = true;
            foreach (KeyValuePair<ParameterType, TextBox> field in _fields)
            {
                double value = _parameters.GetValue(field.Key);
                field.Value.Text = value.ToString(CultureInfo.CurrentCulture);
            }

            outerFilletTextBox.Enabled = outerFilletCheckBox.Checked;
            slotFilletTextBox.Enabled = slotFilletCheckBox.Checked;
            _isInitializing = false;
            ValidateAll();
        }

        /// <summary>
        /// Поле участвует в проверке, если оно не отключено флажком.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <returns>True, если поле нужно проверять.</returns>
        private bool IsFieldActive(ParameterType type)
        {
            switch (type)
            {
                case ParameterType.OuterFilletRadius:
                    return outerFilletCheckBox.Checked;
                case ParameterType.SlotFilletRadius:
                    return slotFilletCheckBox.Checked;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Проверяет все поля и показывает ошибку у каждого неверного поля.
        /// </summary>
        private void ValidateAll()
        {
            if (_isInitializing || _fields.Count == 0)
            {
                return;
            }

            var errors = new Dictionary<ParameterType, string>();

            foreach (ParameterType type in Enum.GetValues(typeof(ParameterType)))
            {
                if (!IsFieldActive(type))
                {
                    continue;
                }

                string error = ValidateField(type, _fields[type].Text);
                if (error != null)
                {
                    errors[type] = error;
                }
            }

            if (!errors.ContainsKey(ParameterType.Length)
                && !errors.ContainsKey(ParameterType.SlotDepth)
                && !_parameters.IsSlotDepthDependencyValid())
            {
                errors[ParameterType.SlotDepth] = BracketParameters.SlotDepthErrorMessage;
            }

            if (!errors.ContainsKey(ParameterType.Width)
                && !errors.ContainsKey(ParameterType.SlotWidth)
                && !_parameters.IsSlotWidthDependencyValid())
            {
                errors[ParameterType.SlotWidth] = BracketParameters.SlotWidthErrorMessage;
            }

            ShowErrors(errors);
            _isValid = errors.Count == 0;
        }

        /// <summary>
        /// Устанавливает для каждого поля свою подсказку об ошибке (или снимает её).
        /// </summary>
        private void ShowErrors(Dictionary<ParameterType, string> errors)
        {
            foreach (KeyValuePair<ParameterType, TextBox> field in _fields)
            {
                string message = string.Empty;
                bool hasError = errors.TryGetValue(field.Key, out message);
                message = hasError ? message : string.Empty;

                errorProvider.SetError(field.Value, message);
                toolTip.SetToolTip(field.Value, message);
                field.Value.BackColor = hasError ? Color.LightCoral : SystemColors.Window;
            }
        }

        /// <summary>
        /// Проверяет одно поле и при успехе сохраняет значение в параметры.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <param name="text">Введённый текст.</param>
        /// <returns>Текст ошибки или null, если значение корректно.</returns>
        private string ValidateField(ParameterType type, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Не введено значение";
            }

            if (!TryParseNumber(text, out double value))
            {
                return "Введено некорректное значение (допустимы только числа)";
            }

            if (!_parameters.ValidationParameter(type, value))
            {
                Parameter parameter = _parameters.GetParameter(type);
                return $"Значение вне границ (от {parameter.MinValue} "
                    + $"до {parameter.MaxValue} мм)";
            }

            _parameters.SetValue(type, value);
            return null;
        }

        /// <summary>
        /// Перепроверяет все поля при изменении текста в любом из них.
        /// </summary>
        /// <param name="sender">Поле ввода, в котором изменился текст.</param>
        /// <param name="e">Данные события.</param>
        private void ParameterTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateAll();
        }

        /// <summary>
        /// Включает или отключает скругление внешних углов и перепроверяет поля.
        /// </summary>
        /// <param name="sender">Флажок скругления внешних углов.</param>
        /// <param name="e">Данные события.</param>
        private void OuterFilletCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            outerFilletTextBox.Enabled = outerFilletCheckBox.Checked;
            _parameters.IsOuterFilletEnabled = outerFilletCheckBox.Checked;
            ValidateAll();
        }

        /// <summary>
        /// Включает или отключает скругление углов паза и перепроверяет поля.
        /// </summary>
        /// <param name="sender">Флажок скругления углов паза.</param>
        /// <param name="e">Данные события.</param>
        private void SlotFilletCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            slotFilletTextBox.Enabled = slotFilletCheckBox.Checked;
            _parameters.IsSlotFilletEnabled = slotFilletCheckBox.Checked;
            ValidateAll();
        }

        /// <summary>
        /// Строит модель, если все введённые значения корректны.
        /// </summary>
        /// <param name="sender">Кнопка «Построить».</param>
        /// <param name="e">Данные события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            ValidateAll();
            if (!_isValid)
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