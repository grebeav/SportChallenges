using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using SportChallenges.Data;
using SportChallenges.Models;

namespace SportChallenges.ViewModels;

public class StatisticsViewModel : BaseViewModel
{
    private string _totalChallenges = "0";
    private string _activeChallenges = "0";
    private string _completedChallenges = "0";
    private string _progressRecords = "0";
    private string _averageProgressText = "0%";
    private double _averageProgress;

    public string TotalChallenges
    {
        get => _totalChallenges;
        set => SetProperty(ref _totalChallenges, value);
    }

    public string ActiveChallenges
    {
        get => _activeChallenges;
        set => SetProperty(ref _activeChallenges, value);
    }

    public string CompletedChallenges
    {
        get => _completedChallenges;
        set => SetProperty(ref _completedChallenges, value);
    }

    public string ProgressRecords
    {
        get => _progressRecords;
        set => SetProperty(ref _progressRecords, value);
    }

    public string AverageProgressText
    {
        get => _averageProgressText;
        set => SetProperty(ref _averageProgressText, value);
    }

    public double AverageProgress
    {
        get => _averageProgress;
        set => SetProperty(ref _averageProgress, value);
    }

    public ObservableCollection<ChallengeStatistics> StatisticsList { get; }
        = new();

    public bool IsEmpty => StatisticsList.Count == 0;

    public StatisticsViewModel(User user)
    {
        LoadStatistics(user);
    }

    private void LoadStatistics(User user)
    {
        using var db = new AppDbContext();

        var participations = db.Participations
            .Include(p => p.Challenge)
            .Include(p => p.ProgressRecords)
            .Where(p => p.UserId == user.Id)
            .ToList();

        int total = participations.Count;

        int active = participations.Count(p =>
            p.Status == "Активно");

        int completed = participations.Count(p =>
            p.Status == "Завершён");

        int records = participations.Sum(p =>
            p.ProgressRecords.Count);

        var statistics = participations.Select(p =>
        {
            double current = p.ProgressRecords.Sum(r => r.Value);
            double goal = p.Challenge?.GoalValue ?? 0;
            string title = p.Challenge?.Title ?? "Неизвестный челлендж";
            string unit = p.Challenge?.Unit ?? "";

            double percent = goal > 0
                ? System.Math.Min(current / goal * 100, 100)
                : 0;

            return new ChallengeStatistics
            {
                Title = title,
                ProgressText = $"Выполнено: {current} / {goal} {unit}",
                Percent = percent,
                PercentText = $"{percent:F1}%"
            };
        }).ToList();

        double average = statistics.Count > 0
            ? statistics.Average(s => s.Percent)
            : 0;

        TotalChallenges = total.ToString();
        ActiveChallenges = active.ToString();
        CompletedChallenges = completed.ToString();
        ProgressRecords = records.ToString();

        AverageProgress = average;
        AverageProgressText = $"{average:F1}%";

        StatisticsList.Clear();

        foreach (var item in statistics)
        {
            StatisticsList.Add(item);
        }

        OnPropertyChanged(nameof(IsEmpty));
    }
}
