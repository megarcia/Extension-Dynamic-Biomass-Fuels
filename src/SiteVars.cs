//  Authors:  Robert Scheller, Brian Miranda, Jimm Domingo

using System;
using System.Collections.Generic;
using Landis.Library.UniversalCohorts;
using Landis.SpatialModeling;

namespace Landis.Extension.DynamicFuels
{

    ///<summary>
    /// Site Variables for a fuels plug-in.
    /// </summary>
    public static class SiteVars
    {
        public static void Initialize()
        {
            Cohorts = PlugIn.ModelCore.GetSiteVar<SiteCohorts>("Succession.UniversalCohorts");
            if (Cohorts == null)
            {
                string mesg = string.Format("Cohorts are empty.  Please double-check that this extension is compatible with your chosen succession extension.");
                throw new ApplicationException(mesg);
            }
            FuelType = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            DecidFuelType = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            PercentConifer = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            PercentHardwood = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            PercentDeadFir = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            TimeOfLastHarvest = PlugIn.ModelCore.GetSiteVar<int>("Harvest.TimeOfLastEvent");
            HarvestPrescriptionName = PlugIn.ModelCore.GetSiteVar<string>("Harvest.PrescriptionName");
            HarvestCohortsKilled = PlugIn.ModelCore.GetSiteVar<int>("Harvest.CohortsDamaged");
            TimeOfLastFire = PlugIn.ModelCore.GetSiteVar<int>("Fire.TimeOfLastEvent");
            FireSeverity = PlugIn.ModelCore.GetSiteVar<byte>("Fire.Severity");
            TimeOfLastWind = PlugIn.ModelCore.GetSiteVar<int>("Wind.TimeOfLastEvent");
            WindSeverity = PlugIn.ModelCore.GetSiteVar<byte>("Wind.Severity");
            NumberDeadFirCohorts = PlugIn.ModelCore.GetSiteVar<Dictionary<int,int>>("BDA.NumCFSConifers");
            
            PlugIn.ModelCore.RegisterSiteVar(FuelType, "Fuels.CFSFuelType");
            PlugIn.ModelCore.RegisterSiteVar(DecidFuelType, "Fuels.DecidFuelType");
            PlugIn.ModelCore.RegisterSiteVar(PercentConifer, "Fuels.PercentConifer");
            PlugIn.ModelCore.RegisterSiteVar(PercentHardwood, "Fuels.PercentHardwood");
            PlugIn.ModelCore.RegisterSiteVar(PercentDeadFir, "Fuels.PercentDeadFir");
        }

        public static ISiteVar<int> FuelType { get; set; }

        public static ISiteVar<int> DecidFuelType { get; set; }

        public static ISiteVar<int> PercentConifer { get; private set; }

        public static ISiteVar<int> PercentHardwood { get; private set; }

        public static ISiteVar<int> PercentDeadFir { get; private set; }

        public static ISiteVar<string> HarvestPrescriptionName { get; private set; }

        public static ISiteVar<int> TimeOfLastHarvest { get; private set; }

        public static ISiteVar<int> HarvestCohortsKilled { get; private set; }

        public static ISiteVar<int> TimeOfLastFire { get; private set; }

        public static ISiteVar<byte> FireSeverity { get; private set; }

        public static ISiteVar<int> TimeOfLastWind { get; private set; }

        public static ISiteVar<byte> WindSeverity { get; private set; }

        public static ISiteVar<Dictionary<int, int>> NumberDeadFirCohorts { get; private set; }

        public static ISiteVar<SiteCohorts> Cohorts { get; private set; }
    }
}
