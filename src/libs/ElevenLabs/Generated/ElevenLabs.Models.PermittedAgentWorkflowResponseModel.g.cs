
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"edges":{"entry_to_tool_a":{"forward_condition":{"condition":"Tool A condition","type":"llm"},"reroutes":[],"source":"entry_node","target":"tool_node_a"},"start_to_entry":{"forward_condition":{"type":"unconditional"},"reroutes":[],"source":"start_node","target":"entry_node"},"tool_a_to_failure":{"forward_condition":{"successful":false,"type":"result"},"reroutes":[],"source":"tool_node_a","target":"failure_node"},"tool_a_to_tool_b":{"forward_condition":{"successful":true,"type":"result"},"reroutes":[],"source":"tool_node_a","target":"tool_node_b"},"tool_b_to_agent_transfer":{"forward_condition":{"type":"unconditional"},"reroutes":[],"source":"tool_node_b","target":"success_transfer"},"tool_b_to_conversation":{"forward_condition":{"condition":"Conversation condition","type":"llm"},"reroutes":[],"source":"tool_node_b","target":"success_conversation"},"tool_b_to_end":{"forward_condition":{"condition":"End condition","type":"llm"},"reroutes":[],"source":"tool_node_b","target":"success_end"},"tool_b_to_phone":{"forward_condition":{"expression":{"children":[{"name":"force_phone_transfer","type":"dynamic_variable"},{"prompt":"Phone condition","type":"llm","value_schema":{"description":"Phone condition","type":"boolean"}},{"left":{"name":"mode","type":"dynamic_variable"},"right":{"type":"string_literal","value":"dev"},"type":"eq_operator"}],"type":"or_operator"},"type":"expression"},"reroutes":[],"source":"tool_node_b","target":"success_phone"}},"nodes":{"entry_node":{"additional_knowledge_base":[],"additional_prompt":"","additional_tool_ids":[],"allow_interruptions_on_entry":false,"conversation_config":{},"edge_order":["entry_to_tool_a"],"entry_behavior":"auto","label":"Entry","position":{"x":0.0,"y":0.0},"type":"override_agent"},"failure_node":{"additional_knowledge_base":[],"additional_prompt":"","additional_tool_ids":[],"allow_interruptions_on_entry":false,"conversation_config":{},"edge_order":[],"entry_behavior":"auto","label":"Failure","position":{"x":0.0,"y":0.0},"type":"override_agent"},"start_node":{"edge_order":["start_to_entry"],"position":{"x":0.0,"y":0.0},"type":"start"},"success_conversation":{"additional_knowledge_base":[],"additional_prompt":"","additional_tool_ids":[],"allow_interruptions_on_entry":false,"conversation_config":{},"edge_order":[],"entry_behavior":"auto","label":"Success A","position":{"x":0.0,"y":0.0},"type":"override_agent"},"success_end":{"edge_order":[],"outcome":"success","position":{"x":0.0,"y":0.0},"type":"end"},"success_phone":{"custom_sip_headers":[],"edge_order":[],"position":{"x":0.0,"y":0.0},"require_acceptance":false,"sip_refer_play_dialtone":true,"transfer_destination":{"phone_number":"\u002B1234567890","type":"phone"},"transfer_type":"conference","type":"phone_number"},"success_transfer":{"agent_id":"success_transfer_agent","delay_ms":0,"drop_history":false,"edge_order":[],"enable_transferred_agent_first_message":false,"isolate_history":false,"position":{"x":0.0,"y":0.0},"preserve_client_tts_overrides":false,"preserve_voice_settings":false,"type":"standalone_agent"},"tool_node_a":{"edge_order":["tool_a_to_failure","tool_a_to_tool_b"],"position":{"x":0.0,"y":0.0},"tools":[{"tool_id":"tool_a"},{"tool_id":"tool_b"}],"type":"tool"},"tool_node_b":{"edge_order":["tool_b_to_conversation","tool_b_to_end","tool_b_to_phone","tool_b_to_agent_transfer"],"position":{"x":0.0,"y":0.0},"tools":[{"tool_id":"tool_a"}],"type":"tool"}},"prevent_subagent_loops":false,"subgraphs":{},"version":1}
    /// </summary>
    public sealed partial class PermittedAgentWorkflowResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edges")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld> Edges { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nodes")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<object, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<object, global::ElevenLabs.Withheld> Nodes { get; set; }

        /// <summary>
        /// Whether to prevent loops in the workflow execution.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prevent_subagent_loops")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> PreventSubagentLoops { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentWorkflowResponseModel" /> class.
        /// </summary>
        /// <param name="edges"></param>
        /// <param name="nodes"></param>
        /// <param name="preventSubagentLoops">
        /// Whether to prevent loops in the workflow execution.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedAgentWorkflowResponseModel(
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld> edges,
            global::ElevenLabs.AnyOf<object, global::ElevenLabs.Withheld> nodes,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> preventSubagentLoops)
        {
            this.Edges = edges;
            this.Nodes = nodes;
            this.PreventSubagentLoops = preventSubagentLoops;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentWorkflowResponseModel" /> class.
        /// </summary>
        public PermittedAgentWorkflowResponseModel()
        {
        }

    }
}