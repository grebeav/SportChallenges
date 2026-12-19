using SportChallenges.Data;
using SportChallenges.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SportChallenges.Views
{
    public partial class AddProgressWindow : Window
    {
        private readonly Participation _participation;

        public AddProgressWindow(Participation participation)
        {
            InitializeComponent();

            _participation = participation;

            ChallengeTitle.Text =
                participation.Challenge?.Title ?? "Спортивный челлендж";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string input = ValueBox.Text.Trim().Replace(',', '.');

            if (!double.TryParse(
                    input,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double value) ||
                !double.IsFinite(value) ||
                value <= 0)
            {
                MessageBox.Show(
                    "Введите корректное положительное число.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            using var db = new AppDbContext();

            var participation = db.Participations
                .FirstOrDefault(p => p.Id == _participation.Id);

            if (participation == null)
            {
                MessageBox.Show("Участие не найдено.");
                return;
            }

            var progress = new Progress
            {
                ParticipationId = participation.Id,
                Value = value,
                RecordedAt = DateTime.Now,
                Note = NoteBox.Text.Trim()
            };

            db.ProgressRecords.Add(progress);

            // Проверяем, достигнута ли цель.
            var challenge = db.Challenges
                .FirstOrDefault(c => c.Id == participation.ChallengeId);

            if (challenge == null)
            {
                MessageBox.Show("Челлендж не найден.");
                return;
            }

            double totalProgress = db.ProgressRecords
                .Where(p => p.ParticipationId == participation.Id)
                .Sum(p => (double?)p.Value) ?? 0;

            totalProgress += value;

            if (totalProgress >= challenge.GoalValue)
            {
                participation.Status = "Завершён";
            }

            db.SaveChanges();

            MessageBox.Show(
                "Результат успешно сохранён!",
                "Успешно",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            DialogResult = true;
            Close();
        }
    }
}
