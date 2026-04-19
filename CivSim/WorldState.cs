using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;



namespace CivSim
{
    public class WorldState
    {
        public DateTime CurrentDate { get; set; }
        public long Population { get; set; }
        public string PoliticalSystem { get; set; }
        public string PendingIntervention { get; set; } = "";

        // Change this line:
        public ObservableCollection<string> HistoryLog { get; set; } = new ObservableCollection<string>();

        public WorldState(DateTime startDate)
        {
            CurrentDate = startDate;
            Population = 6000000000;
            PoliticalSystem = "Global Democracy";
        }
        public Dictionary<string, bool> RegionStatus { get; set; } = new Dictionary<string, bool>
        {
            { "NorthAmerica", true },
            { "Europe", true },
            { "Asia", true }
        };
    }
}