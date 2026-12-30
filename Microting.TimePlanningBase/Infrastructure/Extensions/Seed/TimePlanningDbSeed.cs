// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.TimePlanningBase.Infrastructure.Extensions.Seed
{
    using CodeFirstLists;
    using Data.Entities;
    using Microsoft.EntityFrameworkCore;

    public static class TimePlanningDbSeed
    {
        public static ModelBuilder SeedLatest(this ModelBuilder modelBuilder)
        {
            var messages = MessagesCodeFirst.GetList();

            modelBuilder.Entity<Message>()
                .Property(m => m.Id)
                .ValueGeneratedOnAdd();
            modelBuilder.Entity<Message>().HasData(messages);

            return modelBuilder;
        }
    }
}