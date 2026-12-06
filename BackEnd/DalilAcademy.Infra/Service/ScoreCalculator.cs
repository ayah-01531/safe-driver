using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class ScoreCalculator : IScoreCalculator
    {
        public double CalculateTripScore(List<DrivingEvent> events, List<ScoreRule> scoreRules)
        {
            const double maxScore = 100.0;

            double totalPenalty = events.Aggregate(0.0, (sum, e) =>
            {
                if (e.ReviewStatus == ReviewStatus.Dismissed)
                {
                    return sum;
                }

                var scoreRule = scoreRules.FirstOrDefault(sc => sc.EventType == e.Type);
                if (scoreRule is null)
                {
                    return sum;
                }

                return sum + (scoreRule.PenaltyPoints * (int)e.Severity);
            });

            return Math.Max(0.0, maxScore - totalPenalty);
        }

        public double CalculateDriverScore(List<Trip> trips) {
            var validTrips = trips
                .Where(t => t.DistanceKm > 0)
                .ToList();

            double totalDistance = validTrips.Sum(t => t.DistanceKm);

            if (totalDistance == 0)
                return -1;

            double weightedScore = validTrips.Sum(
                t => t.Score * t.DistanceKm);

            return weightedScore / totalDistance;
        }
        public RiskLevel CalculateRiskLevel(double score)
        {
            if (score < 0)
                return RiskLevel.Nodata;

            if (score >= 80)
                return RiskLevel.Low;

            if (score >= 60)
                return RiskLevel.Medium;

            return RiskLevel.High;
        }
    }
}
