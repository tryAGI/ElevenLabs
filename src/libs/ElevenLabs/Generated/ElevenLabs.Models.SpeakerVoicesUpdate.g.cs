
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpeakerVoicesUpdate
    {
        /// <summary>
        /// Dub every speaker with a library voice instead of a clone of their own. Turning it on moves every speaker to a library voice; turning it off leaves them there. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_voice_cloning")]
        public bool? DisableVoiceCloning { get; set; }

        /// <summary>
        /// Per-speaker changes, keyed by the source transcript's `speaker_id`. The fields given replace that speaker's; null resets the speaker to the language default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speakers")]
        public object? Speakers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoicesUpdate" /> class.
        /// </summary>
        /// <param name="disableVoiceCloning">
        /// Dub every speaker with a library voice instead of a clone of their own. Turning it on moves every speaker to a library voice; turning it off leaves them there. Omit to leave unchanged.
        /// </param>
        /// <param name="speakers">
        /// Per-speaker changes, keyed by the source transcript's `speaker_id`. The fields given replace that speaker's; null resets the speaker to the language default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeakerVoicesUpdate(
            bool? disableVoiceCloning,
            object? speakers)
        {
            this.DisableVoiceCloning = disableVoiceCloning;
            this.Speakers = speakers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoicesUpdate" /> class.
        /// </summary>
        public SpeakerVoicesUpdate()
        {
        }

    }
}