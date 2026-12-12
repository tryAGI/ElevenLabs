
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerWelcomeCopy
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details_table")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.BookingDetailRow>? DetailsTable { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.SubjectItem>? Subject { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("heading")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.HeadingItem>? Heading { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("greeting")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.GreetingItem>? Greeting { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("intro")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.IntroItem>? Intro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("body")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.BodyItem>? Body { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cta_label")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.CtaLabelItem>? CtaLabel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("closing")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ClosingItem>? Closing { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWelcomeCopy" /> class.
        /// </summary>
        /// <param name="detailsTable"></param>
        /// <param name="subject"></param>
        /// <param name="heading"></param>
        /// <param name="greeting"></param>
        /// <param name="intro"></param>
        /// <param name="body"></param>
        /// <param name="ctaLabel"></param>
        /// <param name="closing"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerWelcomeCopy(
            global::System.Collections.Generic.IList<global::ElevenLabs.BookingDetailRow>? detailsTable,
            global::System.Collections.Generic.IList<global::ElevenLabs.SubjectItem>? subject,
            global::System.Collections.Generic.IList<global::ElevenLabs.HeadingItem>? heading,
            global::System.Collections.Generic.IList<global::ElevenLabs.GreetingItem>? greeting,
            global::System.Collections.Generic.IList<global::ElevenLabs.IntroItem>? intro,
            global::System.Collections.Generic.IList<global::ElevenLabs.BodyItem>? body,
            global::System.Collections.Generic.IList<global::ElevenLabs.CtaLabelItem>? ctaLabel,
            global::System.Collections.Generic.IList<global::ElevenLabs.ClosingItem>? closing)
        {
            this.DetailsTable = detailsTable;
            this.Subject = subject;
            this.Heading = heading;
            this.Greeting = greeting;
            this.Intro = intro;
            this.Body = body;
            this.CtaLabel = ctaLabel;
            this.Closing = closing;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWelcomeCopy" /> class.
        /// </summary>
        public ResellerWelcomeCopy()
        {
        }

    }
}