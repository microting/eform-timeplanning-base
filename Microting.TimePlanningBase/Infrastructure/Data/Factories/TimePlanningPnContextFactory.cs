// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class TimePlanningPnContextFactory : IDesignTimeDbContextFactory<TimePlanningPnDbContext>
    {
        public TimePlanningPnDbContext CreateDbContext(string[] args)
        {
            const string defaultCs = "Server = localhost; port = 3306; Database = time-planning-pn; user = root; password = secretpassword;Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<TimePlanningPnDbContext>();

            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                new Version(10, 5, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });
            //optionsBuilder.UseLazyLoadingProxies(true);

            return new TimePlanningPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate --project Microting.TimePlanningBase --startup-project DBMigrator
        }
    }
}