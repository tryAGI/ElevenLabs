
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SMBToolConfigParamsDiscriminatorSmbToolType
    {
        /// <summary>
        ///
        /// </summary>
        AnswerKnowledgeGap,
        /// <summary>
        ///
        /// </summary>
        CancelCalendarEvent,
        /// <summary>
        ///
        /// </summary>
        CancelGroupSessionForAll,
        /// <summary>
        ///
        /// </summary>
        CancelGroupSessionRegistration,
        /// <summary>
        ///
        /// </summary>
        CancelOrder,
        /// <summary>
        ///
        /// </summary>
        CheckServiceAvailability,
        /// <summary>
        ///
        /// </summary>
        CreateAgentProcedure,
        /// <summary>
        ///
        /// </summary>
        CreateAgentRule,
        /// <summary>
        ///
        /// </summary>
        CreateAsset,
        /// <summary>
        ///
        /// </summary>
        CreateClient,
        /// <summary>
        ///
        /// </summary>
        CreateClientAppointment,
        /// <summary>
        ///
        /// </summary>
        CreateClientInteraction,
        /// <summary>
        ///
        /// </summary>
        CreateHoliday,
        /// <summary>
        ///
        /// </summary>
        CreateLocation,
        /// <summary>
        ///
        /// </summary>
        CreateOrder,
        /// <summary>
        ///
        /// </summary>
        CreateProduct,
        /// <summary>
        ///
        /// </summary>
        CreateProductQuoteRequest,
        /// <summary>
        ///
        /// </summary>
        CreateService,
        /// <summary>
        ///
        /// </summary>
        CreateServiceQuoteRequest,
        /// <summary>
        ///
        /// </summary>
        CreateStaff,
        /// <summary>
        ///
        /// </summary>
        CreateTransferRule,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentProcedure,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentRule,
        /// <summary>
        ///
        /// </summary>
        DeleteAsset,
        /// <summary>
        ///
        /// </summary>
        DeleteCalendarEvent,
        /// <summary>
        ///
        /// </summary>
        DeleteClient,
        /// <summary>
        ///
        /// </summary>
        DeleteClientInteraction,
        /// <summary>
        ///
        /// </summary>
        DeleteGroupSession,
        /// <summary>
        ///
        /// </summary>
        DeleteHoliday,
        /// <summary>
        ///
        /// </summary>
        DeleteLocation,
        /// <summary>
        ///
        /// </summary>
        DeleteProduct,
        /// <summary>
        ///
        /// </summary>
        DeleteService,
        /// <summary>
        ///
        /// </summary>
        DeleteStaff,
        /// <summary>
        ///
        /// </summary>
        DeleteTransferRule,
        /// <summary>
        ///
        /// </summary>
        GetAgentConfig,
        /// <summary>
        ///
        /// </summary>
        GetAnalyticsSummary,
        /// <summary>
        ///
        /// </summary>
        GetAppointmentByConfirmationNumber,
        /// <summary>
        ///
        /// </summary>
        GetBookingPageSettings,
        /// <summary>
        ///
        /// </summary>
        GetBookingSlugStatus,
        /// <summary>
        ///
        /// </summary>
        GetClientAppointments,
        /// <summary>
        ///
        /// </summary>
        GetClientByPhone,
        /// <summary>
        ///
        /// </summary>
        GetClientOrders,
        /// <summary>
        ///
        /// </summary>
        GetConversationDetails,
        /// <summary>
        ///
        /// </summary>
        GetOrderByConfirmationNumber,
        /// <summary>
        ///
        /// </summary>
        GetSchedule,
        /// <summary>
        ///
        /// </summary>
        GetWorkspacePlan,
        /// <summary>
        ///
        /// </summary>
        LeaveMessage,
        /// <summary>
        ///
        /// </summary>
        ListAgentProcedures,
        /// <summary>
        ///
        /// </summary>
        ListAgentReferences,
        /// <summary>
        ///
        /// </summary>
        ListAgentRules,
        /// <summary>
        ///
        /// </summary>
        ListAssets,
        /// <summary>
        ///
        /// </summary>
        ListCalendarEvents,
        /// <summary>
        ///
        /// </summary>
        ListClientInteractions,
        /// <summary>
        ///
        /// </summary>
        ListClients,
        /// <summary>
        ///
        /// </summary>
        ListCustomerFacingAgents,
        /// <summary>
        ///
        /// </summary>
        ListGroupSessions,
        /// <summary>
        ///
        /// </summary>
        ListHolidays,
        /// <summary>
        ///
        /// </summary>
        ListKnowledgeGaps,
        /// <summary>
        ///
        /// </summary>
        ListLocations,
        /// <summary>
        ///
        /// </summary>
        ListNewActivity,
        /// <summary>
        ///
        /// </summary>
        ListProducts,
        /// <summary>
        ///
        /// </summary>
        ListServices,
        /// <summary>
        ///
        /// </summary>
        ListStaff,
        /// <summary>
        ///
        /// </summary>
        ListTransferRules,
        /// <summary>
        ///
        /// </summary>
        MarkActivityRead,
        /// <summary>
        ///
        /// </summary>
        OptInSmsReminder,
        /// <summary>
        ///
        /// </summary>
        OptOutSmsReminder,
        /// <summary>
        ///
        /// </summary>
        OwnerGetClientAppointments,
        /// <summary>
        ///
        /// </summary>
        OwnerListAssets,
        /// <summary>
        ///
        /// </summary>
        OwnerListLocations,
        /// <summary>
        ///
        /// </summary>
        OwnerListProducts,
        /// <summary>
        ///
        /// </summary>
        OwnerListServices,
        /// <summary>
        ///
        /// </summary>
        OwnerListStaff,
        /// <summary>
        ///
        /// </summary>
        RegisterForGroupSession,
        /// <summary>
        ///
        /// </summary>
        ReportKnowledgeGap,
        /// <summary>
        ///
        /// </summary>
        RestoreCalendarEvent,
        /// <summary>
        ///
        /// </summary>
        ScheduleGroupSession,
        /// <summary>
        ///
        /// </summary>
        SearchClients,
        /// <summary>
        ///
        /// </summary>
        SendCustomEmail,
        /// <summary>
        ///
        /// </summary>
        SetBookingSlug,
        /// <summary>
        ///
        /// </summary>
        SmbConfirmChange,
        /// <summary>
        ///
        /// </summary>
        SubmitBusinessInfo,
        /// <summary>
        ///
        /// </summary>
        TriggerUserVerification,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentConfig,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentProcedure,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentRule,
        /// <summary>
        ///
        /// </summary>
        UpdateAsset,
        /// <summary>
        ///
        /// </summary>
        UpdateBookingPageAppearance,
        /// <summary>
        ///
        /// </summary>
        UpdateBookingPageSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateBusinessInfo,
        /// <summary>
        ///
        /// </summary>
        UpdateCalendarEvent,
        /// <summary>
        ///
        /// </summary>
        UpdateClient,
        /// <summary>
        ///
        /// </summary>
        UpdateGroupSessionSeats,
        /// <summary>
        ///
        /// </summary>
        UpdateHoliday,
        /// <summary>
        ///
        /// </summary>
        UpdateLocation,
        /// <summary>
        ///
        /// </summary>
        UpdateOrder,
        /// <summary>
        ///
        /// </summary>
        UpdateProduct,
        /// <summary>
        ///
        /// </summary>
        UpdateService,
        /// <summary>
        ///
        /// </summary>
        UpdateStaff,
        /// <summary>
        ///
        /// </summary>
        UpdateTransferRule,
        /// <summary>
        ///
        /// </summary>
        ValidateUserVerificationCode,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SMBToolConfigParamsDiscriminatorSmbToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SMBToolConfigParamsDiscriminatorSmbToolType value)
        {
            return value switch
            {
                SMBToolConfigParamsDiscriminatorSmbToolType.AnswerKnowledgeGap => "answer_knowledge_gap",
                SMBToolConfigParamsDiscriminatorSmbToolType.CancelCalendarEvent => "cancel_calendar_event",
                SMBToolConfigParamsDiscriminatorSmbToolType.CancelGroupSessionForAll => "cancel_group_session_for_all",
                SMBToolConfigParamsDiscriminatorSmbToolType.CancelGroupSessionRegistration => "cancel_group_session_registration",
                SMBToolConfigParamsDiscriminatorSmbToolType.CancelOrder => "cancel_order",
                SMBToolConfigParamsDiscriminatorSmbToolType.CheckServiceAvailability => "check_service_availability",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateAgentProcedure => "create_agent_procedure",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateAgentRule => "create_agent_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateAsset => "create_asset",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateClient => "create_client",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateClientAppointment => "create_client_appointment",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateClientInteraction => "create_client_interaction",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateHoliday => "create_holiday",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateLocation => "create_location",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateOrder => "create_order",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateProduct => "create_product",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateProductQuoteRequest => "create_product_quote_request",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateService => "create_service",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateServiceQuoteRequest => "create_service_quote_request",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateStaff => "create_staff",
                SMBToolConfigParamsDiscriminatorSmbToolType.CreateTransferRule => "create_transfer_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAgentProcedure => "delete_agent_procedure",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAgentRule => "delete_agent_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAsset => "delete_asset",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteCalendarEvent => "delete_calendar_event",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteClient => "delete_client",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteClientInteraction => "delete_client_interaction",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteGroupSession => "delete_group_session",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteHoliday => "delete_holiday",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteLocation => "delete_location",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteProduct => "delete_product",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteService => "delete_service",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteStaff => "delete_staff",
                SMBToolConfigParamsDiscriminatorSmbToolType.DeleteTransferRule => "delete_transfer_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetAgentConfig => "get_agent_config",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetAnalyticsSummary => "get_analytics_summary",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetAppointmentByConfirmationNumber => "get_appointment_by_confirmation_number",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetBookingPageSettings => "get_booking_page_settings",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetBookingSlugStatus => "get_booking_slug_status",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetClientAppointments => "get_client_appointments",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetClientByPhone => "get_client_by_phone",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetClientOrders => "get_client_orders",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetConversationDetails => "get_conversation_details",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetOrderByConfirmationNumber => "get_order_by_confirmation_number",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetSchedule => "get_schedule",
                SMBToolConfigParamsDiscriminatorSmbToolType.GetWorkspacePlan => "get_workspace_plan",
                SMBToolConfigParamsDiscriminatorSmbToolType.LeaveMessage => "leave_message",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentProcedures => "list_agent_procedures",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentReferences => "list_agent_references",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentRules => "list_agent_rules",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListAssets => "list_assets",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListCalendarEvents => "list_calendar_events",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListClientInteractions => "list_client_interactions",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListClients => "list_clients",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListCustomerFacingAgents => "list_customer_facing_agents",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListGroupSessions => "list_group_sessions",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListHolidays => "list_holidays",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListKnowledgeGaps => "list_knowledge_gaps",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListLocations => "list_locations",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListNewActivity => "list_new_activity",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListProducts => "list_products",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListServices => "list_services",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListStaff => "list_staff",
                SMBToolConfigParamsDiscriminatorSmbToolType.ListTransferRules => "list_transfer_rules",
                SMBToolConfigParamsDiscriminatorSmbToolType.MarkActivityRead => "mark_activity_read",
                SMBToolConfigParamsDiscriminatorSmbToolType.OptInSmsReminder => "opt_in_sms_reminder",
                SMBToolConfigParamsDiscriminatorSmbToolType.OptOutSmsReminder => "opt_out_sms_reminder",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerGetClientAppointments => "owner_get_client_appointments",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListAssets => "owner_list_assets",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListLocations => "owner_list_locations",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListProducts => "owner_list_products",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListServices => "owner_list_services",
                SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListStaff => "owner_list_staff",
                SMBToolConfigParamsDiscriminatorSmbToolType.RegisterForGroupSession => "register_for_group_session",
                SMBToolConfigParamsDiscriminatorSmbToolType.ReportKnowledgeGap => "report_knowledge_gap",
                SMBToolConfigParamsDiscriminatorSmbToolType.RestoreCalendarEvent => "restore_calendar_event",
                SMBToolConfigParamsDiscriminatorSmbToolType.ScheduleGroupSession => "schedule_group_session",
                SMBToolConfigParamsDiscriminatorSmbToolType.SearchClients => "search_clients",
                SMBToolConfigParamsDiscriminatorSmbToolType.SendCustomEmail => "send_custom_email",
                SMBToolConfigParamsDiscriminatorSmbToolType.SetBookingSlug => "set_booking_slug",
                SMBToolConfigParamsDiscriminatorSmbToolType.SmbConfirmChange => "smb_confirm_change",
                SMBToolConfigParamsDiscriminatorSmbToolType.SubmitBusinessInfo => "submit_business_info",
                SMBToolConfigParamsDiscriminatorSmbToolType.TriggerUserVerification => "trigger_user_verification",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentConfig => "update_agent_config",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentProcedure => "update_agent_procedure",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentRule => "update_agent_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAsset => "update_asset",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBookingPageAppearance => "update_booking_page_appearance",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBookingPageSettings => "update_booking_page_settings",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBusinessInfo => "update_business_info",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateCalendarEvent => "update_calendar_event",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateClient => "update_client",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateGroupSessionSeats => "update_group_session_seats",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateHoliday => "update_holiday",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateLocation => "update_location",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateOrder => "update_order",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateProduct => "update_product",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateService => "update_service",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateStaff => "update_staff",
                SMBToolConfigParamsDiscriminatorSmbToolType.UpdateTransferRule => "update_transfer_rule",
                SMBToolConfigParamsDiscriminatorSmbToolType.ValidateUserVerificationCode => "validate_user_verification_code",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SMBToolConfigParamsDiscriminatorSmbToolType? ToEnum(string value)
        {
            return value switch
            {
                "answer_knowledge_gap" => SMBToolConfigParamsDiscriminatorSmbToolType.AnswerKnowledgeGap,
                "cancel_calendar_event" => SMBToolConfigParamsDiscriminatorSmbToolType.CancelCalendarEvent,
                "cancel_group_session_for_all" => SMBToolConfigParamsDiscriminatorSmbToolType.CancelGroupSessionForAll,
                "cancel_group_session_registration" => SMBToolConfigParamsDiscriminatorSmbToolType.CancelGroupSessionRegistration,
                "cancel_order" => SMBToolConfigParamsDiscriminatorSmbToolType.CancelOrder,
                "check_service_availability" => SMBToolConfigParamsDiscriminatorSmbToolType.CheckServiceAvailability,
                "create_agent_procedure" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateAgentProcedure,
                "create_agent_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateAgentRule,
                "create_asset" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateAsset,
                "create_client" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateClient,
                "create_client_appointment" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateClientAppointment,
                "create_client_interaction" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateClientInteraction,
                "create_holiday" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateHoliday,
                "create_location" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateLocation,
                "create_order" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateOrder,
                "create_product" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateProduct,
                "create_product_quote_request" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateProductQuoteRequest,
                "create_service" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateService,
                "create_service_quote_request" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateServiceQuoteRequest,
                "create_staff" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateStaff,
                "create_transfer_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.CreateTransferRule,
                "delete_agent_procedure" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAgentProcedure,
                "delete_agent_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAgentRule,
                "delete_asset" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteAsset,
                "delete_calendar_event" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteCalendarEvent,
                "delete_client" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteClient,
                "delete_client_interaction" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteClientInteraction,
                "delete_group_session" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteGroupSession,
                "delete_holiday" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteHoliday,
                "delete_location" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteLocation,
                "delete_product" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteProduct,
                "delete_service" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteService,
                "delete_staff" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteStaff,
                "delete_transfer_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.DeleteTransferRule,
                "get_agent_config" => SMBToolConfigParamsDiscriminatorSmbToolType.GetAgentConfig,
                "get_analytics_summary" => SMBToolConfigParamsDiscriminatorSmbToolType.GetAnalyticsSummary,
                "get_appointment_by_confirmation_number" => SMBToolConfigParamsDiscriminatorSmbToolType.GetAppointmentByConfirmationNumber,
                "get_booking_page_settings" => SMBToolConfigParamsDiscriminatorSmbToolType.GetBookingPageSettings,
                "get_booking_slug_status" => SMBToolConfigParamsDiscriminatorSmbToolType.GetBookingSlugStatus,
                "get_client_appointments" => SMBToolConfigParamsDiscriminatorSmbToolType.GetClientAppointments,
                "get_client_by_phone" => SMBToolConfigParamsDiscriminatorSmbToolType.GetClientByPhone,
                "get_client_orders" => SMBToolConfigParamsDiscriminatorSmbToolType.GetClientOrders,
                "get_conversation_details" => SMBToolConfigParamsDiscriminatorSmbToolType.GetConversationDetails,
                "get_order_by_confirmation_number" => SMBToolConfigParamsDiscriminatorSmbToolType.GetOrderByConfirmationNumber,
                "get_schedule" => SMBToolConfigParamsDiscriminatorSmbToolType.GetSchedule,
                "get_workspace_plan" => SMBToolConfigParamsDiscriminatorSmbToolType.GetWorkspacePlan,
                "leave_message" => SMBToolConfigParamsDiscriminatorSmbToolType.LeaveMessage,
                "list_agent_procedures" => SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentProcedures,
                "list_agent_references" => SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentReferences,
                "list_agent_rules" => SMBToolConfigParamsDiscriminatorSmbToolType.ListAgentRules,
                "list_assets" => SMBToolConfigParamsDiscriminatorSmbToolType.ListAssets,
                "list_calendar_events" => SMBToolConfigParamsDiscriminatorSmbToolType.ListCalendarEvents,
                "list_client_interactions" => SMBToolConfigParamsDiscriminatorSmbToolType.ListClientInteractions,
                "list_clients" => SMBToolConfigParamsDiscriminatorSmbToolType.ListClients,
                "list_customer_facing_agents" => SMBToolConfigParamsDiscriminatorSmbToolType.ListCustomerFacingAgents,
                "list_group_sessions" => SMBToolConfigParamsDiscriminatorSmbToolType.ListGroupSessions,
                "list_holidays" => SMBToolConfigParamsDiscriminatorSmbToolType.ListHolidays,
                "list_knowledge_gaps" => SMBToolConfigParamsDiscriminatorSmbToolType.ListKnowledgeGaps,
                "list_locations" => SMBToolConfigParamsDiscriminatorSmbToolType.ListLocations,
                "list_new_activity" => SMBToolConfigParamsDiscriminatorSmbToolType.ListNewActivity,
                "list_products" => SMBToolConfigParamsDiscriminatorSmbToolType.ListProducts,
                "list_services" => SMBToolConfigParamsDiscriminatorSmbToolType.ListServices,
                "list_staff" => SMBToolConfigParamsDiscriminatorSmbToolType.ListStaff,
                "list_transfer_rules" => SMBToolConfigParamsDiscriminatorSmbToolType.ListTransferRules,
                "mark_activity_read" => SMBToolConfigParamsDiscriminatorSmbToolType.MarkActivityRead,
                "opt_in_sms_reminder" => SMBToolConfigParamsDiscriminatorSmbToolType.OptInSmsReminder,
                "opt_out_sms_reminder" => SMBToolConfigParamsDiscriminatorSmbToolType.OptOutSmsReminder,
                "owner_get_client_appointments" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerGetClientAppointments,
                "owner_list_assets" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListAssets,
                "owner_list_locations" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListLocations,
                "owner_list_products" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListProducts,
                "owner_list_services" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListServices,
                "owner_list_staff" => SMBToolConfigParamsDiscriminatorSmbToolType.OwnerListStaff,
                "register_for_group_session" => SMBToolConfigParamsDiscriminatorSmbToolType.RegisterForGroupSession,
                "report_knowledge_gap" => SMBToolConfigParamsDiscriminatorSmbToolType.ReportKnowledgeGap,
                "restore_calendar_event" => SMBToolConfigParamsDiscriminatorSmbToolType.RestoreCalendarEvent,
                "schedule_group_session" => SMBToolConfigParamsDiscriminatorSmbToolType.ScheduleGroupSession,
                "search_clients" => SMBToolConfigParamsDiscriminatorSmbToolType.SearchClients,
                "send_custom_email" => SMBToolConfigParamsDiscriminatorSmbToolType.SendCustomEmail,
                "set_booking_slug" => SMBToolConfigParamsDiscriminatorSmbToolType.SetBookingSlug,
                "smb_confirm_change" => SMBToolConfigParamsDiscriminatorSmbToolType.SmbConfirmChange,
                "submit_business_info" => SMBToolConfigParamsDiscriminatorSmbToolType.SubmitBusinessInfo,
                "trigger_user_verification" => SMBToolConfigParamsDiscriminatorSmbToolType.TriggerUserVerification,
                "update_agent_config" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentConfig,
                "update_agent_procedure" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentProcedure,
                "update_agent_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAgentRule,
                "update_asset" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateAsset,
                "update_booking_page_appearance" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBookingPageAppearance,
                "update_booking_page_settings" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBookingPageSettings,
                "update_business_info" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateBusinessInfo,
                "update_calendar_event" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateCalendarEvent,
                "update_client" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateClient,
                "update_group_session_seats" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateGroupSessionSeats,
                "update_holiday" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateHoliday,
                "update_location" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateLocation,
                "update_order" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateOrder,
                "update_product" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateProduct,
                "update_service" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateService,
                "update_staff" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateStaff,
                "update_transfer_rule" => SMBToolConfigParamsDiscriminatorSmbToolType.UpdateTransferRule,
                "validate_user_verification_code" => SMBToolConfigParamsDiscriminatorSmbToolType.ValidateUserVerificationCode,
                _ => null,
            };
        }
    }
}