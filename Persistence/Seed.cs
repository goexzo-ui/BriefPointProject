using Domain;
using Microsoft.AspNetCore.Identity;

namespace Persistence
{
    public class Seed
    {
        public static async Task SeedData(DataContext context,
            UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any() && !context.Activities.Any())
            {
                var users = new List<AppUser>
                {
                    new AppUser
                    {
                        DisplayName = "Иван",
                        UserName = "ivan",
                        Email = "ivan@example.com"
                    },
                    new AppUser
                    {
                        DisplayName = "Мария",
                        UserName = "maria",
                        Email = "maria@example.com"
                    },
                    new AppUser
                    {
                        DisplayName = "Алексей",
                        UserName = "aleksey",
                        Email = "aleksey@example.com"
                    },
                };

                foreach (var user in users)
                {
                    await userManager.CreateAsync(user, "Pa$$w0rd");
                }

                var activities = new List<Activity>
                {
                    new Activity
                    {
                        Title = "Прошедшее мероприятие 1",
                        Date = DateTime.UtcNow.AddMonths(-2),
                        Description = "Мероприятие 2 месяца назад",
                        Category = "meeting",
                        City = "Уфа",
                        Venue = "БГУ, кабинет 101",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[0],
                                IsHost = true
                            }
                        }
                    },
                    new Activity
                    {
                        Title = "Прошедшее мероприятие 2",
                        Date = DateTime.UtcNow.AddMonths(-1),
                        Description = "Мероприятие 1 месяц назад",
                        Category = "event",
                        City = "Стерлитамак",
                        Venue = "СГПУ, актовый зал",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[0],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 1",
                        Date = DateTime.UtcNow.AddMonths(1),
                        Description = "Мероприятие через 1 месяц",
                        Category = "learn",
                        City = "Ишимбай",
                        Venue = "ИГСГТ, столовая",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[2],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 2",
                        Date = DateTime.UtcNow.AddMonths(2),
                        Description = "Мероприятие через 2 месяца",
                        Category = "other",
                        City = "Салават",
                        Venue = "Городской театр, актовый зал",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[0],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[2],
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 3",
                        Date = DateTime.UtcNow.AddMonths(3),
                        Description = "Мероприятие через 3 месяца",
                        Category = "meeting",
                        City = "Уфа",
                        Venue = "УГАТУ, кабинет 202",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[0],
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 4",
                        Date = DateTime.UtcNow.AddMonths(4),
                        Description = "Мероприятие через 4 месяца",
                        Category = "event",
                        City = "Стерлитамак",
                        Venue = "СГПУ, столовая",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = true
                            }
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 5",
                        Date = DateTime.UtcNow.AddMonths(5),
                        Description = "Мероприятие через 5 месяцев",
                        Category = "learn",
                        City = "Ишимбай",
                        Venue = "ИГСГТ, актовый зал",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[0],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Будущее мероприятие 6",
                        Date = DateTime.UtcNow.AddMonths(6),
                        Description = "Мероприятие через 6 месяцев",
                        Category = "other",
                        City = "Салават",
                        Venue = "Городской театр, столовая",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = users[2],
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = users[1],
                                IsHost = false
                            },
                        }
                    }
                };

                await context.Activities.AddRangeAsync(activities);
                await context.SaveChangesAsync();
            }
        }
    }
}
