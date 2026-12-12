
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// A partner's welcome copy; subject, heading and button label cannot be blank.
    /// </summary>
    public sealed partial class ResellerWelcomeCopyRequest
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
        public global::System.Collections.Generic.IList<global::ElevenLabs.SubjectItem2>? Subject { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("heading")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.HeadingItem2>? Heading { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("greeting")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.GreetingItem2>? Greeting { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("intro")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.IntroItem2>? Intro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("body")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.BodyItem2>? Body { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cta_label")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.CtaLabelItem2>? CtaLabel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("closing")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ClosingItem2>? Closing { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWelcomeCopyRequest" /> class.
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
        public ResellerWelcomeCopyRequest(
            global::System.Collections.Generic.IList<global::ElevenLabs.BookingDetailRow>? detailsTable,
            global::System.Collections.Generic.IList<global::ElevenLabs.SubjectItem2>? subject,
            global::System.Collections.Generic.IList<global::ElevenLabs.HeadingItem2>? heading,
            global::System.Collections.Generic.IList<global::ElevenLabs.GreetingItem2>? greeting,
            global::System.Collections.Generic.IList<global::ElevenLabs.IntroItem2>? intro,
            global::System.Collections.Generic.IList<global::ElevenLabs.BodyItem2>? body,
            global::System.Collections.Generic.IList<global::ElevenLabs.CtaLabelItem2>? ctaLabel,
            global::System.Collections.Generic.IList<global::ElevenLabs.ClosingItem2>? closing)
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
        /// Initializes a new instance of the <see cref="ResellerWelcomeCopyRequest" /> class.
        /// </summary>
        public ResellerWelcomeCopyRequest()
        {
        }

    }
}