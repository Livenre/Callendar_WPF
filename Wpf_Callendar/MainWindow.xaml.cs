using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf_Callendar
{
    public partial class MainWindow : Window
    {
        private DateTime currentDate = DateTime.Now;

        private CultureInfo ukCulture = new CultureInfo("uk-UA");

        private const int MinYear = 1970;
        private const int MaxYear = 2170;

        private Dictionary<DateTime, string> reminders = new Dictionary<DateTime, string>();

        private DateTime? selectedDate = null;

        public MainWindow()
        {
            InitializeComponent();
            GenerateDaysOfWeek();

            UpdateCalendar();
        }

        private void GenerateDaysOfWeek()
        {
            DaysOfWeekGrid.Children.Clear();
            string[] dayNames = ukCulture.DateTimeFormat.AbbreviatedDayNames;
            int[] ukDayOrder = { 1, 2, 3, 4, 5, 6, 0 };

            foreach (int dayIndex in ukDayOrder)
            {
                TextBlock tb = new TextBlock
                {
                    Text = ukCulture.TextInfo.ToTitleCase(dayNames[dayIndex]),
                    TextAlignment = TextAlignment.Center,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                DaysOfWeekGrid.Children.Add(tb);
            }
        }

        private void UpdateCalendar()
        {
            if (ViewModeComboBox == null || DaysGrid == null) return;

            DaysGrid.Children.Clear();

            if (ViewModeComboBox.SelectedIndex == 0)
            {
                BuildMonthView();
            }
            else
            {
                BuildWeekView();
            }
        }

        private void BuildMonthView()
        {
            string monthName = ukCulture.DateTimeFormat.GetMonthName(currentDate.Month);
            monthName = ukCulture.TextInfo.ToTitleCase(monthName);
            MonthYearText.Text = $"{monthName} {currentDate.Year}";

            int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
            DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            int startDayOfWeek = ((int)firstDayOfMonth.DayOfWeek + 6) % 7;

            for (int i = 0; i < startDayOfWeek; i++)
            {
                DaysGrid.Children.Add(new TextBlock());
            }

            for (int i = 1; i <= daysInMonth; i++)
            {
                DateTime dayDate = new DateTime(currentDate.Year, currentDate.Month, i);
                CreateDayButton(dayDate);
            }
        }

        private void BuildWeekView()
        {
            int dayOfWeek = ((int)currentDate.DayOfWeek + 6) % 7;
            DateTime mondayOfCurrentWeek = currentDate.AddDays(-dayOfWeek);

            DateTime sundayOfCurrentWeek = mondayOfCurrentWeek.AddDays(6);
            string mName = ukCulture.TextInfo.ToTitleCase(ukCulture.DateTimeFormat.GetMonthName(mondayOfCurrentWeek.Month));

            if (mondayOfCurrentWeek.Month == sundayOfCurrentWeek.Month)
            {
                MonthYearText.Text = $"{mName} {mondayOfCurrentWeek.Year}";
            }
            else
            {
                string sName = ukCulture.TextInfo.ToTitleCase(ukCulture.DateTimeFormat.GetMonthName(sundayOfCurrentWeek.Month));
                MonthYearText.Text = $"{mName}/{sName} {sundayOfCurrentWeek.Year}";
            }

            for (int i = 0; i < 7; i++)
            {
                DateTime dayDate = mondayOfCurrentWeek.AddDays(i);
                CreateDayButton(dayDate);
            }
        }

        private void CreateDayButton(DateTime dayDate)
        {
            if (dayDate.Year < MinYear || dayDate.Year > MaxYear)
            {
                DaysGrid.Children.Add(new TextBlock());
                return;
            }

            Button dayButton = new Button
            {
                Content = ViewModeComboBox.SelectedIndex == 0 ? dayDate.Day.ToString() : $"{dayDate.Day}.{dayDate.Month:D2}",
                Margin = new Thickness(2),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.LightGray,
                Tag = dayDate
            };

            dayButton.Click += DayButton_Click;

            bool isToday = dayDate.Date == DateTime.Now.Date;
            bool hasReminder = reminders.ContainsKey(dayDate);

            if (isToday)
            {
                dayButton.FontWeight = FontWeights.Bold;
                if (hasReminder)
                {
                    dayButton.Background = Brushes.Gold;
                    dayButton.ToolTip = reminders[dayDate];
                }
                else
                {
                    dayButton.Background = Brushes.LightBlue;
                }
            }
            else if (hasReminder)
            {
                dayButton.Background = Brushes.LightGreen;
                dayButton.ToolTip = reminders[dayDate];
            }

            if (selectedDate.HasValue && selectedDate.Value.Date == dayDate.Date)
            {
                dayButton.BorderBrush = Brushes.Black;
                dayButton.BorderThickness = new Thickness(2);
            }

            DaysGrid.Children.Add(dayButton);
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModeComboBox.SelectedIndex == 0)
            {
                DateTime prevMonth = currentDate.AddMonths(-1);
                if (prevMonth.Year >= MinYear) currentDate = prevMonth;
            }
            else
            {
                DateTime prevWeek = currentDate.AddDays(-7);
                if (prevWeek.Year >= MinYear) currentDate = prevWeek;
            }
            UpdateCalendar();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModeComboBox.SelectedIndex == 0)
            {
                DateTime nextMonth = currentDate.AddMonths(1);
                if (nextMonth.Year <= MaxYear) currentDate = nextMonth;
            }
            else
            {
                DateTime nextWeek = currentDate.AddDays(7);
                if (nextWeek.Year <= MaxYear) currentDate = nextWeek;
            }
            UpdateCalendar();
        }

        private void ViewMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCalendar();
        }

        private void DayButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is DateTime clickedDate)
            {
                selectedDate = clickedDate;
                SelectedDateText.Text = $"Нагадування на: {selectedDate.Value.ToShortDateString()}";
                ReminderTextBox.IsEnabled = true;
                SaveReminderBtn.IsEnabled = true;

                ReminderTextBox.Text = reminders.ContainsKey(selectedDate.Value) ? reminders[selectedDate.Value] : string.Empty;
                UpdateCalendar();
            }
        }

        private void SaveReminder_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDate.HasValue)
            {
                string text = ReminderTextBox.Text.Trim();
                if (!string.IsNullOrEmpty(text)) reminders[selectedDate.Value] = text;
                else reminders.Remove(selectedDate.Value);
                UpdateCalendar();
            }
        }
    }
}