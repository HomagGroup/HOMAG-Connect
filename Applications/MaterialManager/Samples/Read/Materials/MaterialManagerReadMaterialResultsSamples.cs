using HomagConnect.MaterialManager.Contracts.Material.Boards;
using HomagConnect.MaterialManager.Contracts.Material.Boards.Interfaces;

namespace HomagConnect.MaterialManager.Samples.Read.Materials
{
    /// <summary>
    /// Samples for reading board materials.
    /// </summary>
    public class MaterialManagerReadMaterialResultsSamples
    {
        /// <summary>
        /// Get materials using paging.
        /// </summary>
        public static async Task<IEnumerable<Material>?> Materials_GetMaterials(IMaterialManagerClientMaterialBoards materialManager)
        {
            // parameter int take, optional int skip
            var materials = await materialManager.GetMaterials(10);
            return materials;
        }

        /// <summary>
        /// Get materials using paging with skip.
        /// </summary>
        public static async Task<IEnumerable<Material>?> Materials_GetMaterialsWithSkip(IMaterialManagerClientMaterialBoards materialManager)
        {
            // Retrieve the second page of 10 materials:
            var materials = await materialManager.GetMaterials(10, 10);
            return materials;
        }

        /// <summary>
        /// Get materials changed since a specific point in time.
        /// </summary>
        public static async Task<IEnumerable<Material>?> Materials_GetMaterialsChangedSince(IMaterialManagerClientMaterialBoards materialManager)
        {
            var materials = await materialManager.GetMaterials(DateTimeOffset.UtcNow.AddDays(-7), 10);
            return materials;
        }

        /// <summary>
        /// Get materials by material codes in a list.
        /// </summary>
        public static async Task<IEnumerable<Material>?> Materials_GetMaterialsByMaterialCodes(IMaterialManagerClientMaterialBoards materialManager, List<string> materialCodes)
        {
            // Define the materialCodes you want to retrieve data for in a list
            var materials = await materialManager.GetMaterialsByMaterialCodes(materialCodes);
            return materials;
        }

        /// <summary>
        /// Get board materials using paging.
        /// </summary>
        public static async Task<IEnumerable<BoardMaterial>?> Materials_GetBoardMaterials(IMaterialManagerClientMaterialBoards materialManager)
        {
            // parameter int take, optional int skip
            var boardMaterials = await materialManager.GetBoardMaterials(10);
            return boardMaterials;
        }

        /// <summary>
        /// Get board materials including details using paging.
        /// </summary>
        public static async Task<IEnumerable<BoardMaterialDetails>?> Materials_GetBoardMaterialsIncludingDetails(IMaterialManagerClientMaterialBoards materialManager)
        {
            // parameter int take, optional int skip
            var boardMaterialsDetails = await materialManager.GetBoardMaterialsIncludingDetails(10);
            return boardMaterialsDetails;
        }

        /// <summary>
        /// Get board materials by material codes in a list.
        /// </summary>
        public static async Task<IEnumerable<BoardMaterial>?> Materials_GetBoardMaterialsByMaterialCodes(IMaterialManagerClientMaterialBoards materialManager, List<string> materialCodes)
        {
            // Define the materialCodes you want to retrieve data for in a list
            var boardMaterials = await materialManager.GetBoardMaterialsByMaterialCodes(materialCodes);
            return boardMaterials;
        }

        /// <summary>
        /// Get board materials including details by material codes in a list.
        /// </summary>
        public static async Task<IEnumerable<BoardMaterialDetails>?> Materials_GetBoardMaterialsByMaterialCodesIncludingDetails(IMaterialManagerClientMaterialBoards materialManager, List<string> materialCodes)
        {
            // Define the materialCodes you want to retrieve data for in a list
            var boardMaterialsDetails = await materialManager.GetBoardMaterialsByMaterialCodesIncludingDetails(materialCodes);
            return boardMaterialsDetails;
        }
    }
}
