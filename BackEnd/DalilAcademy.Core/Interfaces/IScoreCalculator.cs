using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Interfaces
{
    public interface IScoreCalculator
    {
        double CalculateTripScore(List<DrivingEvent> events, List<ScoreRule> scoreRules);
        double CalculateDriverScore(List<Trip> trips);
        RiskLevel CalculateRiskLevel(double score);
    }
}
