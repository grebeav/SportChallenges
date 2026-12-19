using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using SportChallenges.Data;
using SportChallenges.Models;

namespace SportChallenges.ViewModels;

public class AddProgressViewModel : BaseViewModel
{
    private readonly Participation _participation;

    private string _value = "";
    private string _note = "";

    public string ChallengeTitle { get; }

    public string Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public RelayCommand SaveCommand { get; }

    public event Action<string, string, bool>? NotificationRequested;
    public event Action? SaveSucceeded;

    public AddProgressViewModel(Participation participation)
    {
        _participation = participation;

        ChallengeTitle =
            participation.Challenge?.Title ?? "Спортивный челлендж";

        SaveCommand = new RelayCommand(_ => Save());
    }

    private void Save()
    {
        string input = Value.Trim().Replace(',', '.');

        if (!double.TryParse(
                input,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double value) ||
            !double.IsFinite(value) ||
            value <= 0)
        {
            NotificationRequested?.Invoke(
                "Введите корректное положительное число.",
                "Ошибка",
                false);

            return;
        }

        using var db = new AppDbContext();

        var participation = db.Participations
            .FirstOrDefault(p => p.Id == _participation.Id);

        if (participation == null)
        {
            NotificationRequested?.Invoke(
                "Участие не найдено.",
                "Ошибка",
                false);

            return;
        }

        var challenge = db.Challenges
            .FirstOrDefault(c => c.Id == participation.ChallengeId);

        if (challenge == null)
        {
            NotificationRequested?.Invoke(
                "Челлендж не найден.",
                "Ошибка",
                false);

            return;
        }

        double totalProgress = db.ProgressRecords
            .Where(p => p.ParticipationId == participation.Id)
            .Sum(p => (double?)p.Value) ?? 0;

        totalProgress += value;

        var progress = new Progress
        {
            ParticipationId = participation.Id,
            Value = value,
            RecordedAt = DateTime.Now,
            Note = Note.Trim()
        };

        db.ProgressRecords.Add(progress);

        if (totalProgress >= challenge.GoalValue)
        {
            participation.Status = "Завершён";
        }

        db.SaveChanges();

        NotificationRequested?.Invoke(
            "Результат успешно сохранён!",
            "Успешно",
            true);

        SaveSucceeded?.Invoke();
    }
}