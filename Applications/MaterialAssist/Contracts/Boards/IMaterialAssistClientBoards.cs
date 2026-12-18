using HomagConnect.Base.Contracts;
using HomagConnect.MaterialAssist.Contracts.Request;
using HomagConnect.MaterialAssist.Contracts.Storage;
using HomagConnect.MaterialAssist.Contracts.Update;
using HomagConnect.MaterialManager.Contracts.Material.Boards;
using HomagConnect.MaterialManager.Contracts.Request;

namespace HomagConnect.MaterialAssist.Contracts.Boards
{
    public interface IMaterialAssistClientBoards
    {
        #region Delete

        /// <summary>
        /// Deletes a board from the inventory by their ids (#).
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task DeleteBoardEntity(string id);

        /// <summary>
        /// Delete a board entities from the inventory by their ids (#).
        /// </summary>
        /// <param name="ids">The ids (#) of the board entities. Empty values and duplicates are ignored.</param>
        /// <returns></returns>
        /// <remarks>Many ids are sent in several requests.</remarks>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="ids" /> is null.</exception>
        Task DeleteBoardEntities(IEnumerable<string> ids);

        #endregion Delete

        #region Read

        /// <summary>
        /// Get all board entities from the inventory.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board entities. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardEntities(int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardEntity>?> GetBoardEntities();

        /// <summary>
        /// Get the board entities from the inventory paginated.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardEntity>?> GetBoardEntities(int take, int skip = 0);

        /// <summary>
        /// Get all board entities from the inventory changed since a specific date.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board entities. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardEntities(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardEntity>?> GetBoardEntities(DateTimeOffset changedSince);

        /// <summary>
        /// Get only the board entities from the inventory changed since a specific date.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardEntity>?> GetBoardEntities(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Get board entity by id (#).
        /// </summary>
        /// <param name="code">The id (#) of the board entity.</param>
        /// <returns></returns>
        Task<BoardEntity?> GetBoardEntityByCode(string code);

        /// <summary>
        /// Get board entities by id´s (#).
        /// </summary>
        /// <param name="codes"></param>
        /// <returns></returns>
        Task<IEnumerable<BoardEntity>> GetBoardEntitiesByCodes(IEnumerable<string> codes);

        /// <summary>
        /// Get board entities by board code.
        /// </summary>
        /// <param name="boardCode"></param>
        /// <returns></returns>
        Task<IEnumerable<BoardEntity>?> GetBoardEntitiesByBoardCode(string boardCode);

        /// <summary>
        /// Get board entities by board codes.
        /// </summary>
        /// <param name="boardCodes"></param>
        /// <returns></returns>
        Task<IEnumerable<BoardEntity>> GetBoardEntitiesByBoardCodes(IEnumerable<string> boardCodes);

        /// <summary>
        /// Get board entities by material code.
        /// </summary>
        /// <param name="materialCode"></param>
        /// <returns></returns>
        Task<IEnumerable<BoardEntity>?> GetBoardEntitiesByMaterialCode(string materialCode);

        /// <summary>
        /// Get board entities by material codes.
        /// </summary>
        /// <param name="materialCodes"></param>
        /// <returns></returns>
        Task<IEnumerable<BoardEntity>> GetBoardEntitiesByMaterialCodes(IEnumerable<string> materialCodes);

        /// <summary>
        /// Get storage locations.
        /// </summary>
        Task<IEnumerable<StorageLocation>> GetStorageLocations();

        /// <summary>
        /// Get storage locations by workstationId.
        /// </summary>
        /// <param name="workstationId"></param>
        Task<IEnumerable<StorageLocation>> GetStorageLocations(string workstationId);

        /// <summary>
        /// Get workstations.
        /// </summary>
        Task<IEnumerable<Workstation>> GetWorkstations();

        #endregion Read

        #region Create

        /// <summary>
        /// Creates the board type in materialManager.
        /// </summary>
        /// <returns>The created board type <see cref="BoardType" />.</returns>
        Task<BoardType> CreateBoardType(MaterialManagerRequestBoardType boardTypeRequest);

        /// <summary>
        /// Create a board entity in materialAssist.
        /// </summary>
        /// <returns>The created board entity <see cref="BoardEntity" />.</returns>
        Task<BoardEntity> CreateBoardEntity(MaterialAssistRequestBoardEntity boardEntityRequest);

        /// <summary>
        /// Create a offcut entity in materialAssist.
        /// </summary>
        /// <param name="offcutEntityRequest"></param>
        /// <returns></returns>
        Task<BoardEntity> CreateOffcutEntity(MaterialAssistRequestOffcutEntity offcutEntityRequest);

        /// <summary>
        /// Create a template entity in materialAssist.
        /// </summary>
        /// <param name="templateEntityRequest"></param>
        /// <returns></returns>
        Task<BoardEntity> CreateTemplateEntity(MaterialAssistRequestTemplateEntity templateEntityRequest);

        #endregion Create

        #region Update

        /// <summary>
        /// Update board entity by its id (#).
        /// </summary>
        Task<BoardEntity> UpdateBoardEntity(string id, MaterialAssistUpdateBoardEntity updateBoardEntity);

        /// <summary>
        /// Store a board entity.
        /// </summary>
        Task StoreBoardEntity(MaterialAssistStoreBoardEntity storeBoardEntity);

        /// <summary>
        /// Store a board by its code (#).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="length"></param>
        /// <param name="width"></param>
        /// <param name="storageLocation"></param>
        /// <returns></returns>
        Task StoreBoardEntity(string id, int length, int width, StorageLocation storageLocation);

        /// <summary>
        /// Remove all board entities by its code (#). This is available for all ManagementTypes.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="deleteBoardFromInventory"></param>
        /// <returns></returns>
        Task RemoveAllBoardEntitiesFromWorkplace(string id, bool deleteBoardFromInventory = false);

        /// <summary>
        /// Remove a single board entity / entities by its code (#). This is available for ManagementTypes GoodsInStock and Stack.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <param name="deleteBoardFromInventory"></param>
        /// <returns></returns>
        Task RemoveSingleBoardEntitiesFromWorkplace(string id, int quantity, bool deleteBoardFromInventory = false);

        /// <summary>
        /// Remove a subset of board entities by its code (#). This is available for ManagementTypes GoodsInStock and Stack.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <param name="deleteBoardFromInventory"></param>
        /// <returns></returns>
        Task RemoveSubsetBoardEntitiesFromWorkplace(string id, int quantity, bool deleteBoardFromInventory = false);

        #endregion Update
    }
}