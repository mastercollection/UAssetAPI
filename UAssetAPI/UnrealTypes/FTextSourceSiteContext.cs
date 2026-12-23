using Newtonsoft.Json;

namespace UAssetAPI.UnrealTypes
{
    public struct FTextSourceSiteContext
    {
        [JsonProperty] public FString KeyName { get; set; }
        [JsonProperty] public FString SiteDescription { get; set; }
        [JsonProperty] public bool IsEditorOnly { get; set; }
        [JsonProperty] public bool IsOptional { get; set; }
        /// <summary>Developer notes for translators. Editor-only, added in UE 5.8.</summary>
        [JsonProperty] public FString DevNotes { get; set; }
        [JsonProperty] public FLocMetadataObject InfoMetaData { get; set; }
        [JsonProperty] public FLocMetadataObject KeyMetaData { get; set; }
    }
}
