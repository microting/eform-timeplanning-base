// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class Message
{
    public Message()
    {

    }
    public Message(int id, string name, string daName, string enName, string deName)
    {
        Id = id;
        Name = name;
        DaName = daName;
        EnName = enName;
        DeName = deName;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string DaName { get; set; }
    public string DeName { get; set; }
    public string EnName { get; set; }
}