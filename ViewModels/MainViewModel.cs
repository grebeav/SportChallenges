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

public class MainViewModel : BaseViewModel
{
    private readonly User _currentUser;

    public ObservableCollection<Challenge> Challenges { get; set; }
        = new();

    public RelayCommand RefreshCommand { get; }
    public RelayCommand JoinChallengeCommand { get; }
    public RelayCommand MyChallengesCommand { get; }
    public RelayCommand StatisticsCommand { get; }

    public event Action<string, string, bool>? NotificationRequested;
    public event Action<User>? MyChallengesRequested;
    public event Action<User>? StatisticsRequested;

    public MainViewModel(User user)
    {
        _currentUser = user;

        RefreshCommand = new RelayCommand(_ => LoadChallenges());

        JoinChallengeCommand = new RelayCommand(
            parameter => JoinChallenge(parameter));

        MyChallengesCommand = new RelayCommand(
            _ => MyChallengesRequested?.Invoke(_currentUser));

        StatisticsCommand = new RelayCommand(
            _ => StatisticsRequested?.Invoke(_currentUser));

        LoadChallenges();
    }

    private void LoadChallenges()
    {
        using var db = new AppDbContext();

        var challenges = db.Challenges
            .Include(c => c.Category)
            .OrderBy(c => c.Title)
            .ToList();

        Challenges.Clear();

        foreach (var challenge in challenges)
        {
            Challenges.Add(challenge);
        }
    }

    private void JoinChallenge(object? parameter)
    {
        if (parameter is not Challenge challenge)
        {
            return;
        }

        using var db = new AppDbContext();

        bool alreadyJoined = db.Participations.Any(p =>
            p.UserId == _currentUser.Id &&
            p.ChallengeId == challenge.Id);

        if (alreadyJoined)
        {
            NotificationRequested?.Invoke(
                "Вы уже участвуете в этом челлендже.",
                "Участие",
                false);

            return;
        }

        var participation = new Participation
        {
            UserId = _currentUser.Id,
            ChallengeId = challenge.Id,
            JoinedAt = DateTime.Now,
            Status = "Активно"
        };

        db.Participations.Add(participation);
        db.SaveChanges();

        NotificationRequested?.Invoke(
            $"Вы успешно присоединились к челленджу «{challenge.Title}»!",
            "Участие оформлено",
            true);
    }
}