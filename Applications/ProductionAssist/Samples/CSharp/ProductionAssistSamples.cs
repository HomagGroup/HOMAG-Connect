using HomagConnect.Base.Contracts.Enumerations;
﻿using HomagConnect.Base.Extensions;
using HomagConnect.ProductionAssist.Contracts;
using HomagConnect.ProductionAssist.Contracts.Worklist;

namespace HomagConnect.ProductionAssist.Samples
{
    /// <summary>
    /// ProductionAssist samples.
    /// </summary>
    public static class ProductionAssistSamples
    {
        /// <summary>
        /// Sample showing how to retrieve the list of all workstations.
        /// </summary>
        public static async Task GetWorkstations(IProductionAssistClient client)
        {
            var response = await client.GetWorkstations();

            response.Trace();
        }

        /// <summary>
        /// Sample showing how to retrieve the worklist of a workstation, including the store and remove lists of a sorting workstation.
        /// </summary>
        public static async Task GetWorklist(IProductionAssistClient client)
        {
            var workstations = await client.GetWorkstations() ?? [];

            foreach (var workstation in workstations)
            {
                if (workstation.Type == WorkstationType.Sorting)
                {
                    (await client.GetWorklist(workstation.Id, SortingMode.Store)).Trace($"{workstation.Name} - {SortingMode.Store}");
                    (await client.GetWorklist(workstation.Id, SortingMode.Remove)).Trace($"{workstation.Name} - {SortingMode.Remove}");
                }
                else
                {
                    (await client.GetWorklist(workstation.Id)).Trace(workstation.Name);
                }
            }
        }
    }
}