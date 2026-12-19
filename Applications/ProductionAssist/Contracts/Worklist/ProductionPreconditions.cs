using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Production steps an item requires and the production state of the item in each step.
    /// </summary>
    /// <example>
    /// { "requiresDividing": true, "requiresEdgebanding": true, "requiresCnc": false, "requiresLaminating": false, "requiresPrefabrication": false,
    /// "statusDividing": "Completed", "statusEdgebanding": "InProduction", "statusCnc": "NotRequired", "statusLaminating": "NotRequired",
    /// "statusPrefabrication": "NotRequired" }
    /// </example>
    public class ProductionPreconditions
    {
        /// <summary>
        /// <c>true</c> if the item has to be divided.
        /// </summary>
        /// <example>true</example>
        [JsonProperty(Order = 1)]
        public bool RequiresDividing { get; set; }

        /// <summary>
        /// <c>true</c> if the item has to be edgebanded.
        /// </summary>
        /// <example>true</example>
        [JsonProperty(Order = 2)]
        public bool RequiresEdgebanding { get; set; }

        /// <summary>
        /// <c>true</c> if the item has to be processed on a CNC machine.
        /// </summary>
        /// <example>false</example>
        [JsonProperty(Order = 3)]
        public bool RequiresCnc { get; set; }

        /// <summary>
        /// <c>true</c> if the item has to be laminated.
        /// </summary>
        /// <example>false</example>
        [JsonProperty(Order = 4)]
        public bool RequiresLaminating { get; set; }

        /// <summary>
        /// <c>true</c> if the item has to be prefabricated.
        /// </summary>
        /// <example>false</example>
        [JsonProperty(Order = 5)]
        public bool RequiresPrefabrication { get; set; }

        /// <summary>
        /// Production state of the item in dividing.
        /// </summary>
        /// <example>Completed</example>
        [JsonProperty(Order = 6)]
        public ProductionStepState StatusDividing { get; set; }

        /// <summary>
        /// Production state of the item in edgebanding.
        /// </summary>
        /// <example>InProduction</example>
        [JsonProperty(Order = 7)]
        public ProductionStepState StatusEdgebanding { get; set; }

        /// <summary>
        /// Production state of the item in CNC processing.
        /// </summary>
        /// <example>NotRequired</example>
        [JsonProperty(Order = 8)]
        public ProductionStepState StatusCnc { get; set; }

        /// <summary>
        /// Production state of the item in laminating.
        /// </summary>
        /// <example>NotRequired</example>
        [JsonProperty(Order = 9)]
        public ProductionStepState StatusLaminating { get; set; }

        /// <summary>
        /// Production state of the item in prefabrication.
        /// </summary>
        /// <example>NotRequired</example>
        [JsonProperty(Order = 10)]
        public ProductionStepState StatusPrefabrication { get; set; }
    }
}
