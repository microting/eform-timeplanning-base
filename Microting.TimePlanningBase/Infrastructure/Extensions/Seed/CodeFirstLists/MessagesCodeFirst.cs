// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.TimePlanningBase.Infrastructure.Extensions.Seed.CodeFirstLists
{
    using System.Collections.Generic;
    using Data.Entities;

    public class MessagesCodeFirst
    {
        public static readonly Message DayOffMessage = new (1, "Day Off", "Fridag", "Day off", "Freitag");
        public static readonly Message VacationMessage = new(2, "Vacation", "Ferie", "Vacation", "Ferien");
        public static readonly Message SickMessage = new(3, "Sick", "Sygdom", "Sick", "Krank");
        public static readonly Message CourseMessage = new(4, "Course", "Kursus", "Course", "Kurs");
        public static readonly Message LeaveOfAbsenceMessage = new(5, "Leave of absence", "Orlov", "Leave of absence", "Urlaub");
        public static readonly Message CareMessage = new(6, "Care", "", "", "");
        public static readonly Message ChildrenFirstSickMessage = new(7, "Children's 1st sick", "Barns 1. sygedag", "Children's 1st sick", "Kinder 1. Krank");
        public static readonly Message ChildrenSecondSickMessage = new(8, "Children's 2nd sick", "Barns 2. sygedag", "Children's 2nd sick", "Kinder 2. Krank");
        public static readonly Message TimeOffMessage = new(9, "Time off", "Tidsoff", "Time off", "Urlaub");

        public static List<Message> GetList()
        {
            var entryList = new List<Message>()
            {
                DayOffMessage,
                VacationMessage,
                SickMessage,
                CourseMessage,
                LeaveOfAbsenceMessage,
                CareMessage,
                ChildrenFirstSickMessage,
                ChildrenSecondSickMessage,
                TimeOffMessage
            };

            return entryList;
        }
    }
}