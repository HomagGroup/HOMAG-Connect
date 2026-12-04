using HomagConnect.Base.Contracts;
using HomagConnect.Base.Contracts.AdditionalData;
using HomagConnect.Base.Contracts.Enumerations;
using HomagConnect.Base.Extensions;
using HomagConnect.MaterialManager.Contracts.Material.Boards;
using HomagConnect.MaterialManager.Contracts.Material.Boards.Enumerations;
using HomagConnect.MaterialManager.Contracts.Material.Boards.Interfaces;
using HomagConnect.MaterialManager.Contracts.Request;

namespace HomagConnect.MaterialManager.Samples.Create.Boards
{
    /// <summary>
    /// Create boardType samples.
    /// </summary>
    public class CreateBoardTypeSamples
    {
        /// <summary>
        /// The example shows how create a boardType.
        /// </summary>
        public static async Task Boards_CreateBoardType(IMaterialManagerClientMaterialBoards materialManager, string materialCode, string boardCode)
        {
            var boardTypeRequest = new MaterialManagerRequestBoardType
            {
                //The material code is the identifier of the material type
                MaterialCode = materialCode,
                //The board code is the identifier of the board type
                BoardCode = boardCode,
                Length = 2800.0,
                Width = 1310.0,
                Thickness = 11.6,
                Type = BoardTypeType.Board,
                MaterialCategory = BoardMaterialCategory.Undefined,
                CoatingCategory = CoatingCategory.Undefined,
                Grain = Grain.None,
            };

            var result = await materialManager.CreateBoardType(boardTypeRequest);
            result.Trace();
        }

        /// <summary>
        /// The example shows how create a boardType with additional data.
        /// </summary>
        public static async Task Boards_CreateBoardType_AdditionalData(
            IMaterialManagerClientMaterialBoards materialManager,
            string materialCode,
            string boardCode)
        {
            var imageFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Red.png");
            var additionalDataImage = new FileReference("Red.png", imageFilePath);

            var boardTypeRequest = new MaterialManagerRequestBoardType
            {
                MaterialCode = materialCode,
                BoardCode = boardCode,
                Length = 4100.0,
                Width = 650.0,
                Thickness = 12.0,
                Type = BoardTypeType.Board,
                MaterialCategory = BoardMaterialCategory.Undefined,
                CoatingCategory = CoatingCategory.Undefined,
                Grain = Grain.None,
                AdditionalData = new List<AdditionalDataEntity>
                {
                    new AdditionalDataImage
                    {
                        Category = nameof(AdditionalDataCategory.Decor),
                        DownloadFileName = additionalDataImage.Reference,
                        DownloadUri = new Uri(additionalDataImage.Reference, UriKind.Relative)
                    }
                }
            };

            var result = await materialManager.CreateBoardType(boardTypeRequest, [additionalDataImage]);
            result.Trace();
        }

        /// <summary>
        /// The example shows how create a boardType including the texture id.
        /// </summary>
        public static async Task<BoardType> Boards_CreateBoardType_TextureId(
            IMaterialManagerClientMaterialBoards materialManager,
            string materialCode,
            string boardCode,
            string textureId)
        {
            var boardTypeRequest = new MaterialManagerRequestBoardType
            {
                MaterialCode = materialCode,
                BoardCode = boardCode,
                Length = 2800.0,
                Width = 1310.0,
                Thickness = 19.0,
                Type = BoardTypeType.Board,
                MaterialCategory = BoardMaterialCategory.Undefined,
                CoatingCategory = CoatingCategory.Undefined,
                Grain = Grain.None,
                DecorCode = "H3171",
                DecorName = "Oak Natural",

                // The texture id links the board type to the texture of its board material.
                TextureId = textureId
            };

            var result = await materialManager.CreateBoardType(boardTypeRequest);
            result.Trace();

            return result;
        }
    }
}