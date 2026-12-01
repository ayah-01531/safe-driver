using FluentValidation;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.Infra.Service
{
    public class CoachingSessionService(
        ICoachingSessionRepository coachingSessionRepository,
        IDriverRepository driverRepository,
        IDrivingEventRepository drivingEventRepository,
        INotificationRepository notificationRepository,
        ICurrentUser currentUser,
        IValidator<ScheduleCoachingSessionRequestDto> validator)
        : ICoachingSessionService
    {
        public async Task<CoachingSessionResponseDto> ScheduleAsync(
            ScheduleCoachingSessionRequestDto request)
        {
            if (currentUser.Id is null ||
                currentUser.Role != "SafetyManager")
            {
                throw new UnauthorizedException(
                    "Only safety managers can schedule coaching sessions.");
            }

            await validator.ValidateAndThrowAsync(request);

            if (!await driverRepository.DriverExistsAsync(
                request.DriverId))
            {
                throw new NotFoundException("The driver was not found.");
            }

            var driverEvents = await drivingEventRepository
                .GetDriverEventsAsync(request.DriverId);

            var events = driverEvents
                .Where(e => request.DrivingEventIds.Contains(e.Id))
                .ToList();

            if (events.Count != request.DrivingEventIds.Count)
            {
                throw new ValidationException(new[]
                {
                    new FluentValidation.Results.ValidationFailure(
                        nameof(request.DrivingEventIds),
                        "All selected events must exist and belong to the selected driver.")
                });
            }

            var session = new CoachingSession
            {
                DriverId = request.DriverId,
                ManagerId = currentUser.Id.Value,
                ScheduledAt = request.ScheduledAt.UtcDateTime,
                Topic = request.Topic.Trim(),
                Status = CoachingSessionStatus.Scheduled,
                DrivingEvents = events
            };

            var notification = new Notification
            {
                UserId = request.DriverId,
                Title = "Coaching session scheduled",
                Message = $"A coaching session has been scheduled for {session.ScheduledAt:yyyy-MM-dd HH:mm} UTC. Topic: {session.Topic}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await notificationRepository.AddAsync(notification);

            var createdSession = await coachingSessionRepository
                .AddAsync(session);

            return CoachingSessionMapping.ToDto(createdSession);
        }

        public async Task<List<CoachingSessionResponseDto>>
            GetMyUpcomingAsync()
        {
            if (currentUser.Id is null ||
                currentUser.Role != "Driver")
            {
                throw new UnauthorizedException(
                    "Only drivers can view their upcoming coaching sessions.");
            }

            var sessions = await coachingSessionRepository
                .GetUpcomingAsync(
                    currentUser.Id.Value,
                    DateTime.UtcNow);

            return sessions
                .Select(CoachingSessionMapping.ToDto)
                .ToList();
        }

        public async Task<List<CoachingEventResponseDto>>
            GetDriverEventsAsync(int driverId)
        {
            if (currentUser.Id is null ||
                currentUser.Role != "SafetyManager")
            {
                throw new UnauthorizedException(
                    "Only safety managers can view driver events for coaching.");
            }

            if (!await driverRepository.DriverExistsAsync(driverId))
            {
                throw new NotFoundException("The driver was not found.");
            }

            var events = await drivingEventRepository
                .GetDriverEventsAsync(driverId);

            return events
                .Select(CoachingSessionMapping.ToEventDto)
                .ToList();
        }
    }
}
