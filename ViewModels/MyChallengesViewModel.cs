using SportChallenges.Data;
using SportChallenges.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace SportChallenges.ViewModels;

public class MyChallengesViewModel : BaseViewModel
{
    private readonly User _currentUser;

    private bool _isEmpty;

    public ObservableCollection<ParticipationViewModel> Participations { get; }
        = new();

    public bool IsEmpty
    {
        get => _isEmpty;
        set => SetProperty(ref _isEmpty, value);
    }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand AddProgressCommand { get; }

    public event Action<Participation>? AddProgressRequested;

    public MyChallengesViewModel(User user)
    {
        _currentUser = user;

        RefreshCommand = new RelayCommand(_ => LoadParticipations());

        AddProgressCommand = new RelayCommand(
            parameter => AddProgress(parameter));

        LoadParticipations();
    }

    private void LoadParticipations()
    {
        using var db = new AppDbContext();

        var participations = db.Participations
            .Include(p => p.Challenge)
                .ThenInclude(c => c!.Category)
            .Include(p => p.ProgressRecords)
            .Where(p => p.UserId == _currentUser.Id)
            .OrderByDescending(p => p.JoinedAt)
            .ToList();

        Participations.Clear();

        foreach (var participation in participations)
        {
            double currentProgress =
                participation.ProgressRecords.Sum(r => r.Value);

            double percent = participation.Challenge!.GoalValue > 0
                ? Math.Min(
                    currentProgress / participation.Challenge.GoalValue * 100,
                    100)
                : 0;

            Participations.Add(new ParticipationViewModel
            {
                Participation = participation,
                CurrentProgress = currentProgress,
                ProgressPercent = percent
            });
        }

        IsEmpty = Participations.Count == 0;
    }

    private void AddProgress(object? parameter)
    {
        if (parameter is not ParticipationViewModel item)
        {
            return;
        }

        AddProgressRequested?.Invoke(item.Participation);
    }
}