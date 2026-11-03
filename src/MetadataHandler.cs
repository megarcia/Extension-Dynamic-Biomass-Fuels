using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Landis.Core;
using Landis.Library.Metadata;
using Landis.Utilities;

namespace Landis.Extension.DynamicFuels
{
    public static class MetadataHandler
    {
        public static ExtensionMetadata Extension { get; set; }

        public static void InitializeMetadata(int Timestep, 
                                              string mapNameTemplate, 
                                              string pctConiferMapNameTemplate, 
                                              string pctDeadFirMapNameTemplate)
        {
            ScenarioReplicationMetadata scenRep = new ScenarioReplicationMetadata()
            {
                RasterOutCellArea = PlugIn.ModelCore.CellArea,
                TimeMin = PlugIn.ModelCore.StartTime,
                TimeMax = PlugIn.ModelCore.EndTime,
            };
            Extension = new ExtensionMetadata(PlugIn.ModelCore)
            {
                Name = PlugIn.ExtensionName,
                TimeInterval = Timestep,
                ScenarioReplicationMetadata = scenRep
            };
            //---------------------------------------            
            //          map outputs:         
            //---------------------------------------
            OutputMetadata mapOut_Fuel = new OutputMetadata()
            {
                Type = OutputType.Map,
                Name = "Fuel Map",
                FilePath = MapNames.ReplaceTemplateVars(mapNameTemplate, PlugIn.ModelCore.CurrentTime),
                Map_DataType = MapDataType.Continuous,
                Visualize = true,
            };
            OutputMetadata mapOut_Confir = new OutputMetadata()
            {
                Type = OutputType.Map,
                Name = "Conifer Map",
                FilePath = MapNames.ReplaceTemplateVars(pctConiferMapNameTemplate, PlugIn.ModelCore.CurrentTime),
                Map_DataType = MapDataType.Continuous,
                Visualize = true,
            };
            OutputMetadata mapOut_Dead = new OutputMetadata()
            {
                Type = OutputType.Map,
                Name = "Dead Fir Map",
                FilePath = MapNames.ReplaceTemplateVars(pctDeadFirMapNameTemplate, PlugIn.ModelCore.CurrentTime),
                Map_DataType = MapDataType.Continuous,
                Visualize = true,
            };
            Extension.OutputMetadatas.Add(mapOut_Fuel);
            Extension.OutputMetadatas.Add(mapOut_Confir);
            Extension.OutputMetadatas.Add(mapOut_Dead);
            MetadataProvider mp = new MetadataProvider(Extension);
            mp.WriteMetadataToXMLFile("Metadata", Extension.Name, Extension.Name);
        }

        public static void CreateDirectory(string path)
        {
            path = path.Trim(null);
            if (path.Length == 0)
                throw new ArgumentException("path is empty or just whitespace");
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Landis.Utilities.Directory.EnsureExists(dir);
            return;
        }
    }
}