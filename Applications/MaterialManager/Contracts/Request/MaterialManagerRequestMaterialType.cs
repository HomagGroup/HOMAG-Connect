using System.ComponentModel.DataAnnotations;

using HomagConnect.Base.Contracts.AdditionalData;

namespace HomagConnect.MaterialManager.Contracts.Request;

/// <summary>
/// Shared properties for board and edgeband type creation requests.
/// </summary>
/// <example>
/// { "articleNumber": "ART-001", "comments": "Example material", "manufacturerName": "Example Supplier" }
/// </example>
public abstract class MaterialManagerRequestMaterialType
{
    /// <summary>
    /// Supplementary name-and-value data associated with the material.
    /// </summary>
    public ICollection<AdditionalDataEntity>? AdditionalData { get; set; }

    /// <summary>
    /// Manufacturer's article number for identifying or ordering the material.
    /// </summary>
    [StringLength(50)]
    public string? ArticleNumber { get; set; }

    /// <summary>
    /// Notes about the material.
    /// </summary>
    [StringLength(300)]
    public string Comments { get; set; } = string.Empty;

    /// <summary>
    /// Cost associated with the material.
    /// </summary>
    [Range(0, double.PositiveInfinity)]
    public double? Costs { get; set; }

    /// <summary>
    /// Code identifying the material's decorative design.
    /// </summary>
    [StringLength(50)]
    public string? DecorCode { get; set; }

    private string? _textureId;

    /// <summary>
    /// Identifier of the texture of the material.
    /// </summary>
    [StringLength(50)]
    public string? TextureId
    {
        get => _textureId;
        set => _textureId = value;
    }

    /// <summary>
    /// Deprecated alias of <see cref="TextureId" />; both properties hold the same value.
    /// </summary>
    [StringLength(50)]
    [Obsolete("use TextureId instead", false)]
    public string? DecorId
    {
        get => _textureId;
        set => _textureId = value;
    }

    /// <summary>
    /// Prevents the deprecated <see cref="DecorId" /> from being serialized.
    /// </summary>
    /// <returns>Always <c>false</c>.</returns>
    public bool ShouldSerializeDecorId() => false;

    /// <summary>
    /// Name of the material's decorative design.
    /// </summary>
    [StringLength(50)]
    public string? DecorName { get; set; }

    /// <summary>
    /// Global Trade Item Number used to identify the material in the supply chain.
    /// </summary>
    [StringLength(50)]
    public string? Gtin { get; set; }

    /// <summary>
    /// Name of the company that manufactures the material.
    /// </summary>
    [StringLength(50)]
    public string? ManufacturerName { get; set; }

    /// <summary>
    /// Product name used by the manufacturer or supplier.
    /// </summary>
    [StringLength(200)]
    public string? ProductName { get; set; }

    /// <summary>
    /// URI of an image that helps identify the material. This property is obsolete; use <see cref="AdditionalData" /> instead.
    /// </summary>
    [Obsolete("This parameter is obsolete. Use AdditionalData instead.")]
    public Uri? Thumbnail { get; set; }
}