#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Params : global::System.IEquatable<Params>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SMBToolConfigParamsDiscriminatorSmbToolType? SmbToolType { get; }

        /// <summary>
        /// Search for clients by name, phone number, or email.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SearchClientsParams? SearchClients { get; init; }
#else
        public global::ElevenLabs.SearchClientsParams? SearchClients { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SearchClients))]
#endif
        public bool IsSearchClients => SearchClients != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSearchClients(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SearchClientsParams? value)
        {
            value = SearchClients;
            return IsSearchClients;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SearchClientsParams PickSearchClients() => SearchClients is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SearchClients' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SendCustomEmailParams? SendCustomEmail { get; init; }
#else
        public global::ElevenLabs.SendCustomEmailParams? SendCustomEmail { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SendCustomEmail))]
#endif
        public bool IsSendCustomEmail => SendCustomEmail != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSendCustomEmail(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SendCustomEmailParams? value)
        {
            value = SendCustomEmail;
            return IsSendCustomEmail;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SendCustomEmailParams PickSendCustomEmail() => SendCustomEmail is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SendCustomEmail' but the value was {ToString()}.");

        /// <summary>
        /// List clients ordered by most recently updated, with an optional limit.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListClientsParams? ListClients { get; init; }
#else
        public global::ElevenLabs.ListClientsParams? ListClients { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListClients))]
#endif
        public bool IsListClients => ListClients != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListClients(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListClientsParams? value)
        {
            value = ListClients;
            return IsListClients;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListClientsParams PickListClients() => ListClients is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListClients' but the value was {ToString()}.");

        /// <summary>
        /// Look up a client by their exact phone number.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetClientByPhoneParams? GetClientByPhone { get; init; }
#else
        public global::ElevenLabs.GetClientByPhoneParams? GetClientByPhone { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetClientByPhone))]
#endif
        public bool IsGetClientByPhone => GetClientByPhone != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetClientByPhone(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetClientByPhoneParams? value)
        {
            value = GetClientByPhone;
            return IsGetClientByPhone;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetClientByPhoneParams PickGetClientByPhone() => GetClientByPhone is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetClientByPhone' but the value was {ToString()}.");

        /// <summary>
        /// Create a new client in the system.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateClientParams? CreateClient { get; init; }
#else
        public global::ElevenLabs.CreateClientParams? CreateClient { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateClient))]
#endif
        public bool IsCreateClient => CreateClient != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateClient(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateClientParams? value)
        {
            value = CreateClient;
            return IsCreateClient;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateClientParams PickCreateClient() => CreateClient is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateClient' but the value was {ToString()}.");

        /// <summary>
        /// Update an existing client's information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateClientParams? UpdateClient { get; init; }
#else
        public global::ElevenLabs.UpdateClientParams? UpdateClient { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateClient))]
#endif
        public bool IsUpdateClient => UpdateClient != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateClient(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateClientParams? value)
        {
            value = UpdateClient;
            return IsUpdateClient;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateClientParams PickUpdateClient() => UpdateClient is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateClient' but the value was {ToString()}.");

        /// <summary>
        /// Delete a client, cascading deletion of all their appointments first.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteClientParams? DeleteClient { get; init; }
#else
        public global::ElevenLabs.DeleteClientParams? DeleteClient { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteClient))]
#endif
        public bool IsDeleteClient => DeleteClient != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteClient(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteClientParams? value)
        {
            value = DeleteClient;
            return IsDeleteClient;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteClientParams PickDeleteClient() => DeleteClient is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteClient' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListStaffParams? ListStaff { get; init; }
#else
        public global::ElevenLabs.ListStaffParams? ListStaff { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListStaff))]
#endif
        public bool IsListStaff => ListStaff != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListStaff(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListStaffParams? value)
        {
            value = ListStaff;
            return IsListStaff;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListStaffParams PickListStaff() => ListStaff is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListStaff' but the value was {ToString()}.");

        /// <summary>
        /// Create a new staff member in the system.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateStaffParams? CreateStaff { get; init; }
#else
        public global::ElevenLabs.CreateStaffParams? CreateStaff { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateStaff))]
#endif
        public bool IsCreateStaff => CreateStaff != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateStaff(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateStaffParams? value)
        {
            value = CreateStaff;
            return IsCreateStaff;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateStaffParams PickCreateStaff() => CreateStaff is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateStaff' but the value was {ToString()}.");

        /// <summary>
        /// Update an existing staff member's information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateStaffParams? UpdateStaff { get; init; }
#else
        public global::ElevenLabs.UpdateStaffParams? UpdateStaff { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateStaff))]
#endif
        public bool IsUpdateStaff => UpdateStaff != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateStaff(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateStaffParams? value)
        {
            value = UpdateStaff;
            return IsUpdateStaff;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateStaffParams PickUpdateStaff() => UpdateStaff is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateStaff' but the value was {ToString()}.");

        /// <summary>
        /// Delete an existing staff member from the system.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteStaffParams? DeleteStaff { get; init; }
#else
        public global::ElevenLabs.DeleteStaffParams? DeleteStaff { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteStaff))]
#endif
        public bool IsDeleteStaff => DeleteStaff != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteStaff(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteStaffParams? value)
        {
            value = DeleteStaff;
            return IsDeleteStaff;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteStaffParams PickDeleteStaff() => DeleteStaff is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteStaff' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListAssetsParams? ListAssets { get; init; }
#else
        public global::ElevenLabs.ListAssetsParams? ListAssets { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListAssets))]
#endif
        public bool IsListAssets => ListAssets != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListAssets(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListAssetsParams? value)
        {
            value = ListAssets;
            return IsListAssets;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListAssetsParams PickListAssets() => ListAssets is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListAssets' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateAssetParams? CreateAsset { get; init; }
#else
        public global::ElevenLabs.CreateAssetParams? CreateAsset { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateAsset))]
#endif
        public bool IsCreateAsset => CreateAsset != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateAsset(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateAssetParams? value)
        {
            value = CreateAsset;
            return IsCreateAsset;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateAssetParams PickCreateAsset() => CreateAsset is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateAsset' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateAssetParams? UpdateAsset { get; init; }
#else
        public global::ElevenLabs.UpdateAssetParams? UpdateAsset { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateAsset))]
#endif
        public bool IsUpdateAsset => UpdateAsset != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateAsset(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateAssetParams? value)
        {
            value = UpdateAsset;
            return IsUpdateAsset;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateAssetParams PickUpdateAsset() => UpdateAsset is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateAsset' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteAssetParams? DeleteAsset { get; init; }
#else
        public global::ElevenLabs.DeleteAssetParams? DeleteAsset { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteAsset))]
#endif
        public bool IsDeleteAsset => DeleteAsset != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteAsset(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteAssetParams? value)
        {
            value = DeleteAsset;
            return IsDeleteAsset;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteAssetParams PickDeleteAsset() => DeleteAsset is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteAsset' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListServicesParams? ListServices { get; init; }
#else
        public global::ElevenLabs.ListServicesParams? ListServices { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListServices))]
#endif
        public bool IsListServices => ListServices != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListServices(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListServicesParams? value)
        {
            value = ListServices;
            return IsListServices;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListServicesParams PickListServices() => ListServices is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListServices' but the value was {ToString()}.");

        /// <summary>
        /// Create a new service (classic, rental, or group) in the system.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateServiceParams? CreateService { get; init; }
#else
        public global::ElevenLabs.CreateServiceParams? CreateService { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateService))]
#endif
        public bool IsCreateService => CreateService != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateService(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateServiceParams? value)
        {
            value = CreateService;
            return IsCreateService;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateServiceParams PickCreateService() => CreateService is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateService' but the value was {ToString()}.");

        /// <summary>
        /// Update an existing service's information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateServiceParams? UpdateService { get; init; }
#else
        public global::ElevenLabs.UpdateServiceParams? UpdateService { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateService))]
#endif
        public bool IsUpdateService => UpdateService != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateService(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateServiceParams? value)
        {
            value = UpdateService;
            return IsUpdateService;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateServiceParams PickUpdateService() => UpdateService is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateService' but the value was {ToString()}.");

        /// <summary>
        /// Delete an existing service from the system.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteServiceParams? DeleteService { get; init; }
#else
        public global::ElevenLabs.DeleteServiceParams? DeleteService { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteService))]
#endif
        public bool IsDeleteService => DeleteService != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteService(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteServiceParams? value)
        {
            value = DeleteService;
            return IsDeleteService;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteServiceParams PickDeleteService() => DeleteService is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteService' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListProductsParams? ListProducts { get; init; }
#else
        public global::ElevenLabs.ListProductsParams? ListProducts { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListProducts))]
#endif
        public bool IsListProducts => ListProducts != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListProducts(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListProductsParams? value)
        {
            value = ListProducts;
            return IsListProducts;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListProductsParams PickListProducts() => ListProducts is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListProducts' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateProductParams? CreateProduct { get; init; }
#else
        public global::ElevenLabs.CreateProductParams? CreateProduct { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateProduct))]
#endif
        public bool IsCreateProduct => CreateProduct != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateProduct(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateProductParams? value)
        {
            value = CreateProduct;
            return IsCreateProduct;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateProductParams PickCreateProduct() => CreateProduct is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateProduct' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateProductParams? UpdateProduct { get; init; }
#else
        public global::ElevenLabs.UpdateProductParams? UpdateProduct { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateProduct))]
#endif
        public bool IsUpdateProduct => UpdateProduct != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateProduct(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateProductParams? value)
        {
            value = UpdateProduct;
            return IsUpdateProduct;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateProductParams PickUpdateProduct() => UpdateProduct is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateProduct' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteProductParams? DeleteProduct { get; init; }
#else
        public global::ElevenLabs.DeleteProductParams? DeleteProduct { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteProduct))]
#endif
        public bool IsDeleteProduct => DeleteProduct != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteProduct(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteProductParams? value)
        {
            value = DeleteProduct;
            return IsDeleteProduct;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteProductParams PickDeleteProduct() => DeleteProduct is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteProduct' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CheckServiceAvailabilityParams? CheckServiceAvailability { get; init; }
#else
        public global::ElevenLabs.CheckServiceAvailabilityParams? CheckServiceAvailability { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CheckServiceAvailability))]
#endif
        public bool IsCheckServiceAvailability => CheckServiceAvailability != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCheckServiceAvailability(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CheckServiceAvailabilityParams? value)
        {
            value = CheckServiceAvailability;
            return IsCheckServiceAvailability;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CheckServiceAvailabilityParams PickCheckServiceAvailability() => CheckServiceAvailability is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CheckServiceAvailability' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateClientAppointmentParams? CreateClientAppointment { get; init; }
#else
        public global::ElevenLabs.CreateClientAppointmentParams? CreateClientAppointment { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateClientAppointment))]
#endif
        public bool IsCreateClientAppointment => CreateClientAppointment != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateClientAppointment(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateClientAppointmentParams? value)
        {
            value = CreateClientAppointment;
            return IsCreateClientAppointment;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateClientAppointmentParams PickCreateClientAppointment() => CreateClientAppointment is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateClientAppointment' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetClientAppointmentsParams? GetClientAppointments { get; init; }
#else
        public global::ElevenLabs.GetClientAppointmentsParams? GetClientAppointments { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetClientAppointments))]
#endif
        public bool IsGetClientAppointments => GetClientAppointments != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetClientAppointments(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetClientAppointmentsParams? value)
        {
            value = GetClientAppointments;
            return IsGetClientAppointments;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetClientAppointmentsParams PickGetClientAppointments() => GetClientAppointments is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetClientAppointments' but the value was {ToString()}.");

        /// <summary>
        /// Look up an appointment by the booking confirmation number the caller quotes.<br/>
        /// The confirmation number is the 8-character code shown on the booking<br/>
        /// confirmation page after a ``#``. Callers may read it back with or<br/>
        /// without the leading ``#`` and with varied spacing; the tool normalizes<br/>
        /// the input and does a prefix match on the stored calendar item id.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetAppointmentByConfirmationNumberParams? GetAppointmentByConfirmationNumber { get; init; }
#else
        public global::ElevenLabs.GetAppointmentByConfirmationNumberParams? GetAppointmentByConfirmationNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetAppointmentByConfirmationNumber))]
#endif
        public bool IsGetAppointmentByConfirmationNumber => GetAppointmentByConfirmationNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetAppointmentByConfirmationNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetAppointmentByConfirmationNumberParams? value)
        {
            value = GetAppointmentByConfirmationNumber;
            return IsGetAppointmentByConfirmationNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetAppointmentByConfirmationNumberParams PickGetAppointmentByConfirmationNumber() => GetAppointmentByConfirmationNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetAppointmentByConfirmationNumber' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateOrderParams? CreateOrder { get; init; }
#else
        public global::ElevenLabs.CreateOrderParams? CreateOrder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateOrder))]
#endif
        public bool IsCreateOrder => CreateOrder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateOrder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateOrderParams? value)
        {
            value = CreateOrder;
            return IsCreateOrder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateOrderParams PickCreateOrder() => CreateOrder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateOrder' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetOrderByConfirmationNumberParams? GetOrderByConfirmationNumber { get; init; }
#else
        public global::ElevenLabs.GetOrderByConfirmationNumberParams? GetOrderByConfirmationNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetOrderByConfirmationNumber))]
#endif
        public bool IsGetOrderByConfirmationNumber => GetOrderByConfirmationNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetOrderByConfirmationNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetOrderByConfirmationNumberParams? value)
        {
            value = GetOrderByConfirmationNumber;
            return IsGetOrderByConfirmationNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetOrderByConfirmationNumberParams PickGetOrderByConfirmationNumber() => GetOrderByConfirmationNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetOrderByConfirmationNumber' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetClientOrdersParams? GetClientOrders { get; init; }
#else
        public global::ElevenLabs.GetClientOrdersParams? GetClientOrders { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetClientOrders))]
#endif
        public bool IsGetClientOrders => GetClientOrders != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetClientOrders(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetClientOrdersParams? value)
        {
            value = GetClientOrders;
            return IsGetClientOrders;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetClientOrdersParams PickGetClientOrders() => GetClientOrders is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetClientOrders' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateOrderParams? UpdateOrder { get; init; }
#else
        public global::ElevenLabs.UpdateOrderParams? UpdateOrder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateOrder))]
#endif
        public bool IsUpdateOrder => UpdateOrder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateOrder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateOrderParams? value)
        {
            value = UpdateOrder;
            return IsUpdateOrder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateOrderParams PickUpdateOrder() => UpdateOrder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateOrder' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CancelOrderParams? CancelOrder { get; init; }
#else
        public global::ElevenLabs.CancelOrderParams? CancelOrder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CancelOrder))]
#endif
        public bool IsCancelOrder => CancelOrder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCancelOrder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CancelOrderParams? value)
        {
            value = CancelOrder;
            return IsCancelOrder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CancelOrderParams PickCancelOrder() => CancelOrder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CancelOrder' but the value was {ToString()}.");

        /// <summary>
        /// List scheduled group sessions for a group service in a date range.<br/>
        /// Group services are scheduled in advance (e.g. yoga classes, workshops) and<br/>
        /// callers register against an existing session. Use this for group services;<br/>
        /// use ``check_service_availability`` for appointment / rental services.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListGroupSessionsParams? ListGroupSessions { get; init; }
#else
        public global::ElevenLabs.ListGroupSessionsParams? ListGroupSessions { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListGroupSessions))]
#endif
        public bool IsListGroupSessions => ListGroupSessions != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListGroupSessions(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListGroupSessionsParams? value)
        {
            value = ListGroupSessions;
            return IsListGroupSessions;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListGroupSessionsParams PickListGroupSessions() => ListGroupSessions is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListGroupSessions' but the value was {ToString()}.");

        /// <summary>
        /// Schedule a single instance of a group service.<br/>
        /// The session's duration is derived from the parent service so the assistant<br/>
        /// only has to pin start time, the (optional) instructor / room, and the<br/>
        /// location. Participants register separately via<br/>
        /// ``register_for_group_session``.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ScheduleGroupSessionParams? ScheduleGroupSession { get; init; }
#else
        public global::ElevenLabs.ScheduleGroupSessionParams? ScheduleGroupSession { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ScheduleGroupSession))]
#endif
        public bool IsScheduleGroupSession => ScheduleGroupSession != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScheduleGroupSession(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ScheduleGroupSessionParams? value)
        {
            value = ScheduleGroupSession;
            return IsScheduleGroupSession;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ScheduleGroupSessionParams PickScheduleGroupSession() => ScheduleGroupSession is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ScheduleGroupSession' but the value was {ToString()}.");

        /// <summary>
        /// Register a client for a scheduled group session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.RegisterForGroupSessionParams? RegisterForGroupSession { get; init; }
#else
        public global::ElevenLabs.RegisterForGroupSessionParams? RegisterForGroupSession { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RegisterForGroupSession))]
#endif
        public bool IsRegisterForGroupSession => RegisterForGroupSession != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRegisterForGroupSession(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.RegisterForGroupSessionParams? value)
        {
            value = RegisterForGroupSession;
            return IsRegisterForGroupSession;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.RegisterForGroupSessionParams PickRegisterForGroupSession() => RegisterForGroupSession is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RegisterForGroupSession' but the value was {ToString()}.");

        /// <summary>
        /// Cancel a single client's registration for a group session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CancelGroupSessionRegistrationParams? CancelGroupSessionRegistration { get; init; }
#else
        public global::ElevenLabs.CancelGroupSessionRegistrationParams? CancelGroupSessionRegistration { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CancelGroupSessionRegistration))]
#endif
        public bool IsCancelGroupSessionRegistration => CancelGroupSessionRegistration != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCancelGroupSessionRegistration(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CancelGroupSessionRegistrationParams? value)
        {
            value = CancelGroupSessionRegistration;
            return IsCancelGroupSessionRegistration;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CancelGroupSessionRegistrationParams PickCancelGroupSessionRegistration() => CancelGroupSessionRegistration is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CancelGroupSessionRegistration' but the value was {ToString()}.");

        /// <summary>
        /// Change the seat count of an existing group session registration.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateGroupSessionSeatsParams? UpdateGroupSessionSeats { get; init; }
#else
        public global::ElevenLabs.UpdateGroupSessionSeatsParams? UpdateGroupSessionSeats { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateGroupSessionSeats))]
#endif
        public bool IsUpdateGroupSessionSeats => UpdateGroupSessionSeats != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateGroupSessionSeats(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateGroupSessionSeatsParams? value)
        {
            value = UpdateGroupSessionSeats;
            return IsUpdateGroupSessionSeats;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateGroupSessionSeatsParams PickUpdateGroupSessionSeats() => UpdateGroupSessionSeats is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateGroupSessionSeats' but the value was {ToString()}.");

        /// <summary>
        /// Cancel an entire group session and notify every registered participant.<br/>
        /// Destructive -- prefer ``cancel_group_session_registration`` for cancelling<br/>
        /// a single attendee.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CancelGroupSessionForAllParams? CancelGroupSessionForAll { get; init; }
#else
        public global::ElevenLabs.CancelGroupSessionForAllParams? CancelGroupSessionForAll { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CancelGroupSessionForAll))]
#endif
        public bool IsCancelGroupSessionForAll => CancelGroupSessionForAll != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCancelGroupSessionForAll(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CancelGroupSessionForAllParams? value)
        {
            value = CancelGroupSessionForAll;
            return IsCancelGroupSessionForAll;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CancelGroupSessionForAllParams PickCancelGroupSessionForAll() => CancelGroupSessionForAll is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CancelGroupSessionForAll' but the value was {ToString()}.");

        /// <summary>
        /// Permanently remove a previously-cancelled group session.<br/>
        /// Group analogue of ``delete_calendar_event``: cancel<br/>
        /// (``cancel_group_session_for_all``) is the soft, history-preserving step;<br/>
        /// this tool is the irreversible follow-up that drops the row from Mongo<br/>
        /// and the staff Google Calendar entirely. The backend rejects the call<br/>
        /// (422) if the session hasn't been cancelled yet, so the only safe path<br/>
        /// is cancel-then-delete.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteGroupSessionParams? DeleteGroupSession { get; init; }
#else
        public global::ElevenLabs.DeleteGroupSessionParams? DeleteGroupSession { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteGroupSession))]
#endif
        public bool IsDeleteGroupSession => DeleteGroupSession != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteGroupSession(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteGroupSessionParams? value)
        {
            value = DeleteGroupSession;
            return IsDeleteGroupSession;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteGroupSessionParams PickDeleteGroupSession() => DeleteGroupSession is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteGroupSession' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListCalendarEventsParams? ListCalendarEvents { get; init; }
#else
        public global::ElevenLabs.ListCalendarEventsParams? ListCalendarEvents { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListCalendarEvents))]
#endif
        public bool IsListCalendarEvents => ListCalendarEvents != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListCalendarEvents(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListCalendarEventsParams? value)
        {
            value = ListCalendarEvents;
            return IsListCalendarEvents;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListCalendarEventsParams PickListCalendarEvents() => ListCalendarEvents is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListCalendarEvents' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateCalendarEventParams? UpdateCalendarEvent { get; init; }
#else
        public global::ElevenLabs.UpdateCalendarEventParams? UpdateCalendarEvent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateCalendarEvent))]
#endif
        public bool IsUpdateCalendarEvent => UpdateCalendarEvent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateCalendarEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateCalendarEventParams? value)
        {
            value = UpdateCalendarEvent;
            return IsUpdateCalendarEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateCalendarEventParams PickUpdateCalendarEvent() => UpdateCalendarEvent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateCalendarEvent' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CancelCalendarEventParams? CancelCalendarEvent { get; init; }
#else
        public global::ElevenLabs.CancelCalendarEventParams? CancelCalendarEvent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CancelCalendarEvent))]
#endif
        public bool IsCancelCalendarEvent => CancelCalendarEvent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCancelCalendarEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CancelCalendarEventParams? value)
        {
            value = CancelCalendarEvent;
            return IsCancelCalendarEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CancelCalendarEventParams PickCancelCalendarEvent() => CancelCalendarEvent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CancelCalendarEvent' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.RestoreCalendarEventParams? RestoreCalendarEvent { get; init; }
#else
        public global::ElevenLabs.RestoreCalendarEventParams? RestoreCalendarEvent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RestoreCalendarEvent))]
#endif
        public bool IsRestoreCalendarEvent => RestoreCalendarEvent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRestoreCalendarEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.RestoreCalendarEventParams? value)
        {
            value = RestoreCalendarEvent;
            return IsRestoreCalendarEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.RestoreCalendarEventParams PickRestoreCalendarEvent() => RestoreCalendarEvent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RestoreCalendarEvent' but the value was {ToString()}.");

        /// <summary>
        /// Permanently remove a previously-cancelled calendar event.<br/>
        /// This delete tool is the irreversible follow-up to cancel_calendar_event.<br/>
        /// The backend rejects the call (422) if the event hasn't been<br/>
        /// cancelled yet, so the only safe path is cancel-then-delete.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteCalendarEventParams? DeleteCalendarEvent { get; init; }
#else
        public global::ElevenLabs.DeleteCalendarEventParams? DeleteCalendarEvent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteCalendarEvent))]
#endif
        public bool IsDeleteCalendarEvent => DeleteCalendarEvent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteCalendarEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteCalendarEventParams? value)
        {
            value = DeleteCalendarEvent;
            return IsDeleteCalendarEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteCalendarEventParams PickDeleteCalendarEvent() => DeleteCalendarEvent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteCalendarEvent' but the value was {ToString()}.");

        /// <summary>
        /// List every customer-facing agent on the workspace.<br/>
        /// The assistant uses this whenever it needs to act on a specific customer-facing<br/>
        /// agent (rules, config edits, etc.) so it can pick the right ``agent_id`` to pass<br/>
        /// to mutating tools. Mirrors the ``list_services`` / ``list_clients``<br/>
        /// pattern: read once, then mutate by id.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListCustomerFacingAgentsParams? ListCustomerFacingAgents { get; init; }
#else
        public global::ElevenLabs.ListCustomerFacingAgentsParams? ListCustomerFacingAgents { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListCustomerFacingAgents))]
#endif
        public bool IsListCustomerFacingAgents => ListCustomerFacingAgents != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListCustomerFacingAgents(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListCustomerFacingAgentsParams? value)
        {
            value = ListCustomerFacingAgents;
            return IsListCustomerFacingAgents;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListCustomerFacingAgentsParams PickListCustomerFacingAgents() => ListCustomerFacingAgents is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListCustomerFacingAgents' but the value was {ToString()}.");

        /// <summary>
        /// Return the full editable config of a single receptionist, including the<br/>
        /// current ``additional_instructions`` text.<br/>
        /// ``list_customer_facing_agents`` is intentionally lightweight (metadata and a<br/>
        /// truncated greeting preview) and omits ``additional_instructions``. Call this<br/>
        /// tool whenever you need the current full text before calling<br/>
        /// ``update_agent_config`` on ``first_message`` or ``additional_instructions``<br/>
        /// so you can preserve what is already there.<br/>
        /// Also returns the read-only call-handling settings the owner edits in the<br/>
        /// app: ``staff_answers_first`` (whether the staff phone rings before the<br/>
        /// receptionist, the staff phone number, the maximum ring time, the staff<br/>
        /// hours per day with their timezone, and whether those hours cover the<br/>
        /// current time), ``turn_eagerness`` (response speed: eager / normal /<br/>
        /// patient), ``background_voice_detection`` (filter background speech on/off),<br/>
        /// ``tool_call_sound`` (hold sound; null means off) and<br/>
        /// ``enable_play_keypad_touch_tone_tool`` (allow touch tones). Call it to<br/>
        /// answer what any of these are currently set to, or to check the setup when<br/>
        /// the owner says calls are not reaching the staff phone.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetAgentConfigParams? GetAgentConfig { get; init; }
#else
        public global::ElevenLabs.GetAgentConfigParams? GetAgentConfig { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetAgentConfig))]
#endif
        public bool IsGetAgentConfig => GetAgentConfig != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetAgentConfig(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetAgentConfigParams? value)
        {
            value = GetAgentConfig;
            return IsGetAgentConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetAgentConfigParams PickGetAgentConfig() => GetAgentConfig is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetAgentConfig' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListAgentRulesParams? ListAgentRules { get; init; }
#else
        public global::ElevenLabs.ListAgentRulesParams? ListAgentRules { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListAgentRules))]
#endif
        public bool IsListAgentRules => ListAgentRules != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListAgentRules(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListAgentRulesParams? value)
        {
            value = ListAgentRules;
            return IsListAgentRules;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListAgentRulesParams PickListAgentRules() => ListAgentRules is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListAgentRules' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateAgentRuleParams? CreateAgentRule { get; init; }
#else
        public global::ElevenLabs.CreateAgentRuleParams? CreateAgentRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateAgentRule))]
#endif
        public bool IsCreateAgentRule => CreateAgentRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateAgentRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateAgentRuleParams? value)
        {
            value = CreateAgentRule;
            return IsCreateAgentRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateAgentRuleParams PickCreateAgentRule() => CreateAgentRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateAgentRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateAgentRuleParams? UpdateAgentRule { get; init; }
#else
        public global::ElevenLabs.UpdateAgentRuleParams? UpdateAgentRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateAgentRule))]
#endif
        public bool IsUpdateAgentRule => UpdateAgentRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateAgentRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateAgentRuleParams? value)
        {
            value = UpdateAgentRule;
            return IsUpdateAgentRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateAgentRuleParams PickUpdateAgentRule() => UpdateAgentRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateAgentRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteAgentRuleParams? DeleteAgentRule { get; init; }
#else
        public global::ElevenLabs.DeleteAgentRuleParams? DeleteAgentRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteAgentRule))]
#endif
        public bool IsDeleteAgentRule => DeleteAgentRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteAgentRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteAgentRuleParams? value)
        {
            value = DeleteAgentRule;
            return IsDeleteAgentRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteAgentRuleParams PickDeleteAgentRule() => DeleteAgentRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteAgentRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListTransferRulesParams? ListTransferRules { get; init; }
#else
        public global::ElevenLabs.ListTransferRulesParams? ListTransferRules { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListTransferRules))]
#endif
        public bool IsListTransferRules => ListTransferRules != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListTransferRules(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListTransferRulesParams? value)
        {
            value = ListTransferRules;
            return IsListTransferRules;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListTransferRulesParams PickListTransferRules() => ListTransferRules is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListTransferRules' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateTransferRuleParams? CreateTransferRule { get; init; }
#else
        public global::ElevenLabs.CreateTransferRuleParams? CreateTransferRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateTransferRule))]
#endif
        public bool IsCreateTransferRule => CreateTransferRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateTransferRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateTransferRuleParams? value)
        {
            value = CreateTransferRule;
            return IsCreateTransferRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateTransferRuleParams PickCreateTransferRule() => CreateTransferRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateTransferRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateTransferRuleParams? UpdateTransferRule { get; init; }
#else
        public global::ElevenLabs.UpdateTransferRuleParams? UpdateTransferRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateTransferRule))]
#endif
        public bool IsUpdateTransferRule => UpdateTransferRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateTransferRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateTransferRuleParams? value)
        {
            value = UpdateTransferRule;
            return IsUpdateTransferRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateTransferRuleParams PickUpdateTransferRule() => UpdateTransferRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateTransferRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteTransferRuleParams? DeleteTransferRule { get; init; }
#else
        public global::ElevenLabs.DeleteTransferRuleParams? DeleteTransferRule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteTransferRule))]
#endif
        public bool IsDeleteTransferRule => DeleteTransferRule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteTransferRule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteTransferRuleParams? value)
        {
            value = DeleteTransferRule;
            return IsDeleteTransferRule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteTransferRuleParams PickDeleteTransferRule() => DeleteTransferRule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteTransferRule' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListAgentProceduresParams? ListAgentProcedures { get; init; }
#else
        public global::ElevenLabs.ListAgentProceduresParams? ListAgentProcedures { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListAgentProcedures))]
#endif
        public bool IsListAgentProcedures => ListAgentProcedures != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListAgentProcedures(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListAgentProceduresParams? value)
        {
            value = ListAgentProcedures;
            return IsListAgentProcedures;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListAgentProceduresParams PickListAgentProcedures() => ListAgentProcedures is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListAgentProcedures' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListAgentReferencesParams? ListAgentReferences { get; init; }
#else
        public global::ElevenLabs.ListAgentReferencesParams? ListAgentReferences { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListAgentReferences))]
#endif
        public bool IsListAgentReferences => ListAgentReferences != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListAgentReferences(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListAgentReferencesParams? value)
        {
            value = ListAgentReferences;
            return IsListAgentReferences;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListAgentReferencesParams PickListAgentReferences() => ListAgentReferences is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListAgentReferences' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetConversationDetailsParams? GetConversationDetails { get; init; }
#else
        public global::ElevenLabs.GetConversationDetailsParams? GetConversationDetails { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetConversationDetails))]
#endif
        public bool IsGetConversationDetails => GetConversationDetails != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetConversationDetails(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetConversationDetailsParams? value)
        {
            value = GetConversationDetails;
            return IsGetConversationDetails;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetConversationDetailsParams PickGetConversationDetails() => GetConversationDetails is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetConversationDetails' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateAgentProcedureParams? CreateAgentProcedure { get; init; }
#else
        public global::ElevenLabs.CreateAgentProcedureParams? CreateAgentProcedure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateAgentProcedure))]
#endif
        public bool IsCreateAgentProcedure => CreateAgentProcedure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateAgentProcedure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateAgentProcedureParams? value)
        {
            value = CreateAgentProcedure;
            return IsCreateAgentProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateAgentProcedureParams PickCreateAgentProcedure() => CreateAgentProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateAgentProcedure' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateAgentProcedureParams? UpdateAgentProcedure { get; init; }
#else
        public global::ElevenLabs.UpdateAgentProcedureParams? UpdateAgentProcedure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateAgentProcedure))]
#endif
        public bool IsUpdateAgentProcedure => UpdateAgentProcedure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateAgentProcedure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateAgentProcedureParams? value)
        {
            value = UpdateAgentProcedure;
            return IsUpdateAgentProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateAgentProcedureParams PickUpdateAgentProcedure() => UpdateAgentProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateAgentProcedure' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteAgentProcedureParams? DeleteAgentProcedure { get; init; }
#else
        public global::ElevenLabs.DeleteAgentProcedureParams? DeleteAgentProcedure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteAgentProcedure))]
#endif
        public bool IsDeleteAgentProcedure => DeleteAgentProcedure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteAgentProcedure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteAgentProcedureParams? value)
        {
            value = DeleteAgentProcedure;
            return IsDeleteAgentProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteAgentProcedureParams PickDeleteAgentProcedure() => DeleteAgentProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteAgentProcedure' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListHolidaysParams? ListHolidays { get; init; }
#else
        public global::ElevenLabs.ListHolidaysParams? ListHolidays { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListHolidays))]
#endif
        public bool IsListHolidays => ListHolidays != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListHolidays(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListHolidaysParams? value)
        {
            value = ListHolidays;
            return IsListHolidays;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListHolidaysParams PickListHolidays() => ListHolidays is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListHolidays' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListKnowledgeGapsParams? ListKnowledgeGaps { get; init; }
#else
        public global::ElevenLabs.ListKnowledgeGapsParams? ListKnowledgeGaps { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListKnowledgeGaps))]
#endif
        public bool IsListKnowledgeGaps => ListKnowledgeGaps != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListKnowledgeGaps(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListKnowledgeGapsParams? value)
        {
            value = ListKnowledgeGaps;
            return IsListKnowledgeGaps;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListKnowledgeGapsParams PickListKnowledgeGaps() => ListKnowledgeGaps is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListKnowledgeGaps' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.AnswerKnowledgeGapParams? AnswerKnowledgeGap { get; init; }
#else
        public global::ElevenLabs.AnswerKnowledgeGapParams? AnswerKnowledgeGap { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AnswerKnowledgeGap))]
#endif
        public bool IsAnswerKnowledgeGap => AnswerKnowledgeGap != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAnswerKnowledgeGap(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.AnswerKnowledgeGapParams? value)
        {
            value = AnswerKnowledgeGap;
            return IsAnswerKnowledgeGap;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.AnswerKnowledgeGapParams PickAnswerKnowledgeGap() => AnswerKnowledgeGap is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AnswerKnowledgeGap' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListNewActivityParams? ListNewActivity { get; init; }
#else
        public global::ElevenLabs.ListNewActivityParams? ListNewActivity { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListNewActivity))]
#endif
        public bool IsListNewActivity => ListNewActivity != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListNewActivity(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListNewActivityParams? value)
        {
            value = ListNewActivity;
            return IsListNewActivity;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListNewActivityParams PickListNewActivity() => ListNewActivity is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListNewActivity' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.MarkActivityReadParams? MarkActivityRead { get; init; }
#else
        public global::ElevenLabs.MarkActivityReadParams? MarkActivityRead { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MarkActivityRead))]
#endif
        public bool IsMarkActivityRead => MarkActivityRead != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMarkActivityRead(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.MarkActivityReadParams? value)
        {
            value = MarkActivityRead;
            return IsMarkActivityRead;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.MarkActivityReadParams PickMarkActivityRead() => MarkActivityRead is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MarkActivityRead' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateHolidayParams? CreateHoliday { get; init; }
#else
        public global::ElevenLabs.CreateHolidayParams? CreateHoliday { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateHoliday))]
#endif
        public bool IsCreateHoliday => CreateHoliday != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateHoliday(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateHolidayParams? value)
        {
            value = CreateHoliday;
            return IsCreateHoliday;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateHolidayParams PickCreateHoliday() => CreateHoliday is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateHoliday' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateHolidayParams? UpdateHoliday { get; init; }
#else
        public global::ElevenLabs.UpdateHolidayParams? UpdateHoliday { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateHoliday))]
#endif
        public bool IsUpdateHoliday => UpdateHoliday != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateHoliday(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateHolidayParams? value)
        {
            value = UpdateHoliday;
            return IsUpdateHoliday;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateHolidayParams PickUpdateHoliday() => UpdateHoliday is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateHoliday' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteHolidayParams? DeleteHoliday { get; init; }
#else
        public global::ElevenLabs.DeleteHolidayParams? DeleteHoliday { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteHoliday))]
#endif
        public bool IsDeleteHoliday => DeleteHoliday != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteHoliday(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteHolidayParams? value)
        {
            value = DeleteHoliday;
            return IsDeleteHoliday;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteHolidayParams PickDeleteHoliday() => DeleteHoliday is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteHoliday' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetScheduleParams? GetSchedule { get; init; }
#else
        public global::ElevenLabs.GetScheduleParams? GetSchedule { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetSchedule))]
#endif
        public bool IsGetSchedule => GetSchedule != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetSchedule(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetScheduleParams? value)
        {
            value = GetSchedule;
            return IsGetSchedule;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetScheduleParams PickGetSchedule() => GetSchedule is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetSchedule' but the value was {ToString()}.");

        /// <summary>
        /// Finalize the onboarding interview: create a text knowledge source and mark done.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SubmitBusinessInfoParams? SubmitBusinessInfo { get; init; }
#else
        public global::ElevenLabs.SubmitBusinessInfoParams? SubmitBusinessInfo { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SubmitBusinessInfo))]
#endif
        public bool IsSubmitBusinessInfo => SubmitBusinessInfo != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSubmitBusinessInfo(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SubmitBusinessInfoParams? value)
        {
            value = SubmitBusinessInfo;
            return IsSubmitBusinessInfo;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SubmitBusinessInfoParams PickSubmitBusinessInfo() => SubmitBusinessInfo is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SubmitBusinessInfo' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateBusinessInfoParams? UpdateBusinessInfo { get; init; }
#else
        public global::ElevenLabs.UpdateBusinessInfoParams? UpdateBusinessInfo { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateBusinessInfo))]
#endif
        public bool IsUpdateBusinessInfo => UpdateBusinessInfo != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateBusinessInfo(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateBusinessInfoParams? value)
        {
            value = UpdateBusinessInfo;
            return IsUpdateBusinessInfo;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateBusinessInfoParams PickUpdateBusinessInfo() => UpdateBusinessInfo is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateBusinessInfo' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateAgentConfigParams? UpdateAgentConfig { get; init; }
#else
        public global::ElevenLabs.UpdateAgentConfigParams? UpdateAgentConfig { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateAgentConfig))]
#endif
        public bool IsUpdateAgentConfig => UpdateAgentConfig != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateAgentConfig(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateAgentConfigParams? value)
        {
            value = UpdateAgentConfig;
            return IsUpdateAgentConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateAgentConfigParams PickUpdateAgentConfig() => UpdateAgentConfig is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateAgentConfig' but the value was {ToString()}.");

        /// <summary>
        /// Get a summary of key business analytics for a time period.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetAnalyticsSummaryParams? GetAnalyticsSummary { get; init; }
#else
        public global::ElevenLabs.GetAnalyticsSummaryParams? GetAnalyticsSummary { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetAnalyticsSummary))]
#endif
        public bool IsGetAnalyticsSummary => GetAnalyticsSummary != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetAnalyticsSummary(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetAnalyticsSummaryParams? value)
        {
            value = GetAnalyticsSummary;
            return IsGetAnalyticsSummary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetAnalyticsSummaryParams PickGetAnalyticsSummary() => GetAnalyticsSummary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetAnalyticsSummary' but the value was {ToString()}.");

        /// <summary>
        /// Read the workspace's current Reception plan and its hard limits.<br/>
        /// Call this before answering any plan, pricing, trial, or limit question so<br/>
        /// the assistant stops guessing (e.g. telling a paying owner they're on the<br/>
        /// trial, or hallucinating concurrent-call / receptionist / voice-cloning<br/>
        /// caps). The tool exposes only the shape of the plan — a display name;<br/>
        /// whether it's trial / paid / untiered; the entitlement caps (max<br/>
        /// receptionists, phone numbers, active locations, team members, concurrent<br/>
        /// calls, voice-cloning quota) alongside the current counts; and whether<br/>
        /// there's a payment issue. It deliberately does NOT return list prices or<br/>
        /// dollar amounts, nor the trial / renewal end date: pricing and renewal<br/>
        /// dates are a product decision and live in the Settings &gt; Billing plan<br/>
        /// picker.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetWorkspacePlanParams? GetWorkspacePlan { get; init; }
#else
        public global::ElevenLabs.GetWorkspacePlanParams? GetWorkspacePlan { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetWorkspacePlan))]
#endif
        public bool IsGetWorkspacePlan => GetWorkspacePlan != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetWorkspacePlan(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetWorkspacePlanParams? value)
        {
            value = GetWorkspacePlan;
            return IsGetWorkspacePlan;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetWorkspacePlanParams PickGetWorkspacePlan() => GetWorkspacePlan is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetWorkspacePlan' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetBookingPageSettingsParams? GetBookingPageSettings { get; init; }
#else
        public global::ElevenLabs.GetBookingPageSettingsParams? GetBookingPageSettings { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetBookingPageSettings))]
#endif
        public bool IsGetBookingPageSettings => GetBookingPageSettings != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetBookingPageSettings(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetBookingPageSettingsParams? value)
        {
            value = GetBookingPageSettings;
            return IsGetBookingPageSettings;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetBookingPageSettingsParams PickGetBookingPageSettings() => GetBookingPageSettings is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetBookingPageSettings' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateBookingPageSettingsParams? UpdateBookingPageSettings { get; init; }
#else
        public global::ElevenLabs.UpdateBookingPageSettingsParams? UpdateBookingPageSettings { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateBookingPageSettings))]
#endif
        public bool IsUpdateBookingPageSettings => UpdateBookingPageSettings != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateBookingPageSettings(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateBookingPageSettingsParams? value)
        {
            value = UpdateBookingPageSettings;
            return IsUpdateBookingPageSettings;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateBookingPageSettingsParams PickUpdateBookingPageSettings() => UpdateBookingPageSettings is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateBookingPageSettings' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateBookingPageAppearanceParams? UpdateBookingPageAppearance { get; init; }
#else
        public global::ElevenLabs.UpdateBookingPageAppearanceParams? UpdateBookingPageAppearance { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateBookingPageAppearance))]
#endif
        public bool IsUpdateBookingPageAppearance => UpdateBookingPageAppearance != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateBookingPageAppearance(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateBookingPageAppearanceParams? value)
        {
            value = UpdateBookingPageAppearance;
            return IsUpdateBookingPageAppearance;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateBookingPageAppearanceParams PickUpdateBookingPageAppearance() => UpdateBookingPageAppearance is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateBookingPageAppearance' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GetBookingSlugStatusParams? GetBookingSlugStatus { get; init; }
#else
        public global::ElevenLabs.GetBookingSlugStatusParams? GetBookingSlugStatus { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GetBookingSlugStatus))]
#endif
        public bool IsGetBookingSlugStatus => GetBookingSlugStatus != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGetBookingSlugStatus(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GetBookingSlugStatusParams? value)
        {
            value = GetBookingSlugStatus;
            return IsGetBookingSlugStatus;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GetBookingSlugStatusParams PickGetBookingSlugStatus() => GetBookingSlugStatus is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GetBookingSlugStatus' but the value was {ToString()}.");

        /// <summary>
        /// The owner's spoken answer to changes the assistant read back to them.<br/>
        /// Runs in the agent runtime rather than Reception: it needs the conversation's<br/>
        /// chat to check the owner actually answered after hearing the changes.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ConfirmChangeParams? SmbConfirmChange { get; init; }
#else
        public global::ElevenLabs.ConfirmChangeParams? SmbConfirmChange { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SmbConfirmChange))]
#endif
        public bool IsSmbConfirmChange => SmbConfirmChange != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSmbConfirmChange(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ConfirmChangeParams? value)
        {
            value = SmbConfirmChange;
            return IsSmbConfirmChange;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ConfirmChangeParams PickSmbConfirmChange() => SmbConfirmChange is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SmbConfirmChange' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SetBookingSlugParams? SetBookingSlug { get; init; }
#else
        public global::ElevenLabs.SetBookingSlugParams? SetBookingSlug { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SetBookingSlug))]
#endif
        public bool IsSetBookingSlug => SetBookingSlug != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSetBookingSlug(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SetBookingSlugParams? value)
        {
            value = SetBookingSlug;
            return IsSetBookingSlug;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SetBookingSlugParams PickSetBookingSlug() => SetBookingSlug is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SetBookingSlug' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListClientInteractionsParams? ListClientInteractions { get; init; }
#else
        public global::ElevenLabs.ListClientInteractionsParams? ListClientInteractions { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListClientInteractions))]
#endif
        public bool IsListClientInteractions => ListClientInteractions != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListClientInteractions(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListClientInteractionsParams? value)
        {
            value = ListClientInteractions;
            return IsListClientInteractions;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListClientInteractionsParams PickListClientInteractions() => ListClientInteractions is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListClientInteractions' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateClientInteractionParams? CreateClientInteraction { get; init; }
#else
        public global::ElevenLabs.CreateClientInteractionParams? CreateClientInteraction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateClientInteraction))]
#endif
        public bool IsCreateClientInteraction => CreateClientInteraction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateClientInteraction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateClientInteractionParams? value)
        {
            value = CreateClientInteraction;
            return IsCreateClientInteraction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateClientInteractionParams PickCreateClientInteraction() => CreateClientInteraction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateClientInteraction' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteClientInteractionParams? DeleteClientInteraction { get; init; }
#else
        public global::ElevenLabs.DeleteClientInteractionParams? DeleteClientInteraction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteClientInteraction))]
#endif
        public bool IsDeleteClientInteraction => DeleteClientInteraction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteClientInteraction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteClientInteractionParams? value)
        {
            value = DeleteClientInteraction;
            return IsDeleteClientInteraction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteClientInteractionParams PickDeleteClientInteraction() => DeleteClientInteraction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteClientInteraction' but the value was {ToString()}.");

        /// <summary>
        /// Params + Reception-proxied ``run()`` for list_locations.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ListLocationsParams? ListLocations { get; init; }
#else
        public global::ElevenLabs.ListLocationsParams? ListLocations { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListLocations))]
#endif
        public bool IsListLocations => ListLocations != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListLocations(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ListLocationsParams? value)
        {
            value = ListLocations;
            return IsListLocations;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ListLocationsParams PickListLocations() => ListLocations is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListLocations' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateLocationParams? CreateLocation { get; init; }
#else
        public global::ElevenLabs.CreateLocationParams? CreateLocation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateLocation))]
#endif
        public bool IsCreateLocation => CreateLocation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateLocation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateLocationParams? value)
        {
            value = CreateLocation;
            return IsCreateLocation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateLocationParams PickCreateLocation() => CreateLocation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateLocation' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateLocationParams? UpdateLocation { get; init; }
#else
        public global::ElevenLabs.UpdateLocationParams? UpdateLocation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateLocation))]
#endif
        public bool IsUpdateLocation => UpdateLocation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateLocation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateLocationParams? value)
        {
            value = UpdateLocation;
            return IsUpdateLocation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateLocationParams PickUpdateLocation() => UpdateLocation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateLocation' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DeleteLocationParams? DeleteLocation { get; init; }
#else
        public global::ElevenLabs.DeleteLocationParams? DeleteLocation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeleteLocation))]
#endif
        public bool IsDeleteLocation => DeleteLocation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeleteLocation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DeleteLocationParams? value)
        {
            value = DeleteLocation;
            return IsDeleteLocation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DeleteLocationParams PickDeleteLocation() => DeleteLocation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeleteLocation' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.LeaveMessageParams? LeaveMessage { get; init; }
#else
        public global::ElevenLabs.LeaveMessageParams? LeaveMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LeaveMessage))]
#endif
        public bool IsLeaveMessage => LeaveMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLeaveMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.LeaveMessageParams? value)
        {
            value = LeaveMessage;
            return IsLeaveMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.LeaveMessageParams PickLeaveMessage() => LeaveMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LeaveMessage' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateServiceQuoteRequestParams? CreateServiceQuoteRequest { get; init; }
#else
        public global::ElevenLabs.CreateServiceQuoteRequestParams? CreateServiceQuoteRequest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateServiceQuoteRequest))]
#endif
        public bool IsCreateServiceQuoteRequest => CreateServiceQuoteRequest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateServiceQuoteRequest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateServiceQuoteRequestParams? value)
        {
            value = CreateServiceQuoteRequest;
            return IsCreateServiceQuoteRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateServiceQuoteRequestParams PickCreateServiceQuoteRequest() => CreateServiceQuoteRequest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateServiceQuoteRequest' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CreateProductQuoteRequestParams? CreateProductQuoteRequest { get; init; }
#else
        public global::ElevenLabs.CreateProductQuoteRequestParams? CreateProductQuoteRequest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateProductQuoteRequest))]
#endif
        public bool IsCreateProductQuoteRequest => CreateProductQuoteRequest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateProductQuoteRequest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CreateProductQuoteRequestParams? value)
        {
            value = CreateProductQuoteRequest;
            return IsCreateProductQuoteRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CreateProductQuoteRequestParams PickCreateProductQuoteRequest() => CreateProductQuoteRequest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateProductQuoteRequest' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ReportKnowledgeGapParams? ReportKnowledgeGap { get; init; }
#else
        public global::ElevenLabs.ReportKnowledgeGapParams? ReportKnowledgeGap { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ReportKnowledgeGap))]
#endif
        public bool IsReportKnowledgeGap => ReportKnowledgeGap != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReportKnowledgeGap(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ReportKnowledgeGapParams? value)
        {
            value = ReportKnowledgeGap;
            return IsReportKnowledgeGap;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ReportKnowledgeGapParams PickReportKnowledgeGap() => ReportKnowledgeGap is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReportKnowledgeGap' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OptInSmsReminderParams? OptInSmsReminder { get; init; }
#else
        public global::ElevenLabs.OptInSmsReminderParams? OptInSmsReminder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OptInSmsReminder))]
#endif
        public bool IsOptInSmsReminder => OptInSmsReminder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOptInSmsReminder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OptInSmsReminderParams? value)
        {
            value = OptInSmsReminder;
            return IsOptInSmsReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OptInSmsReminderParams PickOptInSmsReminder() => OptInSmsReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OptInSmsReminder' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OptOutSmsReminderParams? OptOutSmsReminder { get; init; }
#else
        public global::ElevenLabs.OptOutSmsReminderParams? OptOutSmsReminder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OptOutSmsReminder))]
#endif
        public bool IsOptOutSmsReminder => OptOutSmsReminder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOptOutSmsReminder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OptOutSmsReminderParams? value)
        {
            value = OptOutSmsReminder;
            return IsOptOutSmsReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OptOutSmsReminderParams PickOptOutSmsReminder() => OptOutSmsReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OptOutSmsReminder' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TriggerUserVerificationParams? TriggerUserVerification { get; init; }
#else
        public global::ElevenLabs.TriggerUserVerificationParams? TriggerUserVerification { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TriggerUserVerification))]
#endif
        public bool IsTriggerUserVerification => TriggerUserVerification != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTriggerUserVerification(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TriggerUserVerificationParams? value)
        {
            value = TriggerUserVerification;
            return IsTriggerUserVerification;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TriggerUserVerificationParams PickTriggerUserVerification() => TriggerUserVerification is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TriggerUserVerification' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ValidateUserVerificationCodeParams? ValidateUserVerificationCode { get; init; }
#else
        public global::ElevenLabs.ValidateUserVerificationCodeParams? ValidateUserVerificationCode { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ValidateUserVerificationCode))]
#endif
        public bool IsValidateUserVerificationCode => ValidateUserVerificationCode != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValidateUserVerificationCode(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ValidateUserVerificationCodeParams? value)
        {
            value = ValidateUserVerificationCode;
            return IsValidateUserVerificationCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ValidateUserVerificationCodeParams PickValidateUserVerificationCode() => ValidateUserVerificationCode is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ValidateUserVerificationCode' but the value was {ToString()}.");

        /// <summary>
        /// Every owner-editable field, working hours included.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerListStaffParams? OwnerListStaff { get; init; }
#else
        public global::ElevenLabs.OwnerListStaffParams? OwnerListStaff { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerListStaff))]
#endif
        public bool IsOwnerListStaff => OwnerListStaff != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerListStaff(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerListStaffParams? value)
        {
            value = OwnerListStaff;
            return IsOwnerListStaff;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerListStaffParams PickOwnerListStaff() => OwnerListStaff is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerListStaff' but the value was {ToString()}.");

        /// <summary>
        /// Every owner-editable field, available hours included.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerListAssetsParams? OwnerListAssets { get; init; }
#else
        public global::ElevenLabs.OwnerListAssetsParams? OwnerListAssets { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerListAssets))]
#endif
        public bool IsOwnerListAssets => OwnerListAssets != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerListAssets(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerListAssetsParams? value)
        {
            value = OwnerListAssets;
            return IsOwnerListAssets;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerListAssetsParams PickOwnerListAssets() => OwnerListAssets is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerListAssets' but the value was {ToString()}.");

        /// <summary>
        /// Every location, inactive ones included, with every owner-editable field.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerListLocationsParams? OwnerListLocations { get; init; }
#else
        public global::ElevenLabs.OwnerListLocationsParams? OwnerListLocations { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerListLocations))]
#endif
        public bool IsOwnerListLocations => OwnerListLocations != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerListLocations(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerListLocationsParams? value)
        {
            value = OwnerListLocations;
            return IsOwnerListLocations;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerListLocationsParams PickOwnerListLocations() => OwnerListLocations is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerListLocations' but the value was {ToString()}.");

        /// <summary>
        /// Every owner-editable field, including what callers must not hear.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerListServicesParams? OwnerListServices { get; init; }
#else
        public global::ElevenLabs.OwnerListServicesParams? OwnerListServices { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerListServices))]
#endif
        public bool IsOwnerListServices => OwnerListServices != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerListServices(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerListServicesParams? value)
        {
            value = OwnerListServices;
            return IsOwnerListServices;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerListServicesParams PickOwnerListServices() => OwnerListServices is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerListServices' but the value was {ToString()}.");

        /// <summary>
        /// Every owner-editable field, including what callers must not hear.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerListProductsParams? OwnerListProducts { get; init; }
#else
        public global::ElevenLabs.OwnerListProductsParams? OwnerListProducts { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerListProducts))]
#endif
        public bool IsOwnerListProducts => OwnerListProducts != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerListProducts(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerListProductsParams? value)
        {
            value = OwnerListProducts;
            return IsOwnerListProducts;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerListProductsParams PickOwnerListProducts() => OwnerListProducts is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerListProducts' but the value was {ToString()}.");

        /// <summary>
        /// Appointments with the booking channel, internal notes and intake answers.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OwnerGetClientAppointmentsParams? OwnerGetClientAppointments { get; init; }
#else
        public global::ElevenLabs.OwnerGetClientAppointmentsParams? OwnerGetClientAppointments { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OwnerGetClientAppointments))]
#endif
        public bool IsOwnerGetClientAppointments => OwnerGetClientAppointments != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOwnerGetClientAppointments(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OwnerGetClientAppointmentsParams? value)
        {
            value = OwnerGetClientAppointments;
            return IsOwnerGetClientAppointments;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OwnerGetClientAppointmentsParams PickOwnerGetClientAppointments() => OwnerGetClientAppointments is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OwnerGetClientAppointments' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.SearchClientsParams value) => new Params((global::ElevenLabs.SearchClientsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SearchClientsParams?(Params @this) => @this.SearchClients;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.SearchClientsParams? value)
        {
            SearchClients = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromSearchClients(global::ElevenLabs.SearchClientsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.SendCustomEmailParams value) => new Params((global::ElevenLabs.SendCustomEmailParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SendCustomEmailParams?(Params @this) => @this.SendCustomEmail;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.SendCustomEmailParams? value)
        {
            SendCustomEmail = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromSendCustomEmail(global::ElevenLabs.SendCustomEmailParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListClientsParams value) => new Params((global::ElevenLabs.ListClientsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListClientsParams?(Params @this) => @this.ListClients;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListClientsParams? value)
        {
            ListClients = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListClients(global::ElevenLabs.ListClientsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetClientByPhoneParams value) => new Params((global::ElevenLabs.GetClientByPhoneParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetClientByPhoneParams?(Params @this) => @this.GetClientByPhone;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetClientByPhoneParams? value)
        {
            GetClientByPhone = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetClientByPhone(global::ElevenLabs.GetClientByPhoneParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateClientParams value) => new Params((global::ElevenLabs.CreateClientParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateClientParams?(Params @this) => @this.CreateClient;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateClientParams? value)
        {
            CreateClient = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateClient(global::ElevenLabs.CreateClientParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateClientParams value) => new Params((global::ElevenLabs.UpdateClientParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateClientParams?(Params @this) => @this.UpdateClient;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateClientParams? value)
        {
            UpdateClient = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateClient(global::ElevenLabs.UpdateClientParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteClientParams value) => new Params((global::ElevenLabs.DeleteClientParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteClientParams?(Params @this) => @this.DeleteClient;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteClientParams? value)
        {
            DeleteClient = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteClient(global::ElevenLabs.DeleteClientParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListStaffParams value) => new Params((global::ElevenLabs.ListStaffParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListStaffParams?(Params @this) => @this.ListStaff;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListStaffParams? value)
        {
            ListStaff = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListStaff(global::ElevenLabs.ListStaffParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateStaffParams value) => new Params((global::ElevenLabs.CreateStaffParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateStaffParams?(Params @this) => @this.CreateStaff;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateStaffParams? value)
        {
            CreateStaff = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateStaff(global::ElevenLabs.CreateStaffParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateStaffParams value) => new Params((global::ElevenLabs.UpdateStaffParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateStaffParams?(Params @this) => @this.UpdateStaff;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateStaffParams? value)
        {
            UpdateStaff = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateStaff(global::ElevenLabs.UpdateStaffParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteStaffParams value) => new Params((global::ElevenLabs.DeleteStaffParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteStaffParams?(Params @this) => @this.DeleteStaff;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteStaffParams? value)
        {
            DeleteStaff = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteStaff(global::ElevenLabs.DeleteStaffParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListAssetsParams value) => new Params((global::ElevenLabs.ListAssetsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListAssetsParams?(Params @this) => @this.ListAssets;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListAssetsParams? value)
        {
            ListAssets = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListAssets(global::ElevenLabs.ListAssetsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateAssetParams value) => new Params((global::ElevenLabs.CreateAssetParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateAssetParams?(Params @this) => @this.CreateAsset;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateAssetParams? value)
        {
            CreateAsset = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateAsset(global::ElevenLabs.CreateAssetParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateAssetParams value) => new Params((global::ElevenLabs.UpdateAssetParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateAssetParams?(Params @this) => @this.UpdateAsset;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateAssetParams? value)
        {
            UpdateAsset = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateAsset(global::ElevenLabs.UpdateAssetParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteAssetParams value) => new Params((global::ElevenLabs.DeleteAssetParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteAssetParams?(Params @this) => @this.DeleteAsset;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteAssetParams? value)
        {
            DeleteAsset = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteAsset(global::ElevenLabs.DeleteAssetParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListServicesParams value) => new Params((global::ElevenLabs.ListServicesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListServicesParams?(Params @this) => @this.ListServices;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListServicesParams? value)
        {
            ListServices = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListServices(global::ElevenLabs.ListServicesParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateServiceParams value) => new Params((global::ElevenLabs.CreateServiceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateServiceParams?(Params @this) => @this.CreateService;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateServiceParams? value)
        {
            CreateService = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateService(global::ElevenLabs.CreateServiceParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateServiceParams value) => new Params((global::ElevenLabs.UpdateServiceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateServiceParams?(Params @this) => @this.UpdateService;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateServiceParams? value)
        {
            UpdateService = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateService(global::ElevenLabs.UpdateServiceParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteServiceParams value) => new Params((global::ElevenLabs.DeleteServiceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteServiceParams?(Params @this) => @this.DeleteService;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteServiceParams? value)
        {
            DeleteService = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteService(global::ElevenLabs.DeleteServiceParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListProductsParams value) => new Params((global::ElevenLabs.ListProductsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListProductsParams?(Params @this) => @this.ListProducts;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListProductsParams? value)
        {
            ListProducts = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListProducts(global::ElevenLabs.ListProductsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateProductParams value) => new Params((global::ElevenLabs.CreateProductParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateProductParams?(Params @this) => @this.CreateProduct;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateProductParams? value)
        {
            CreateProduct = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateProduct(global::ElevenLabs.CreateProductParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateProductParams value) => new Params((global::ElevenLabs.UpdateProductParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateProductParams?(Params @this) => @this.UpdateProduct;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateProductParams? value)
        {
            UpdateProduct = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateProduct(global::ElevenLabs.UpdateProductParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteProductParams value) => new Params((global::ElevenLabs.DeleteProductParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteProductParams?(Params @this) => @this.DeleteProduct;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteProductParams? value)
        {
            DeleteProduct = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteProduct(global::ElevenLabs.DeleteProductParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CheckServiceAvailabilityParams value) => new Params((global::ElevenLabs.CheckServiceAvailabilityParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CheckServiceAvailabilityParams?(Params @this) => @this.CheckServiceAvailability;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CheckServiceAvailabilityParams? value)
        {
            CheckServiceAvailability = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCheckServiceAvailability(global::ElevenLabs.CheckServiceAvailabilityParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateClientAppointmentParams value) => new Params((global::ElevenLabs.CreateClientAppointmentParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateClientAppointmentParams?(Params @this) => @this.CreateClientAppointment;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateClientAppointmentParams? value)
        {
            CreateClientAppointment = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateClientAppointment(global::ElevenLabs.CreateClientAppointmentParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetClientAppointmentsParams value) => new Params((global::ElevenLabs.GetClientAppointmentsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetClientAppointmentsParams?(Params @this) => @this.GetClientAppointments;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetClientAppointmentsParams? value)
        {
            GetClientAppointments = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetClientAppointments(global::ElevenLabs.GetClientAppointmentsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetAppointmentByConfirmationNumberParams value) => new Params((global::ElevenLabs.GetAppointmentByConfirmationNumberParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetAppointmentByConfirmationNumberParams?(Params @this) => @this.GetAppointmentByConfirmationNumber;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetAppointmentByConfirmationNumberParams? value)
        {
            GetAppointmentByConfirmationNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetAppointmentByConfirmationNumber(global::ElevenLabs.GetAppointmentByConfirmationNumberParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateOrderParams value) => new Params((global::ElevenLabs.CreateOrderParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateOrderParams?(Params @this) => @this.CreateOrder;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateOrderParams? value)
        {
            CreateOrder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateOrder(global::ElevenLabs.CreateOrderParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetOrderByConfirmationNumberParams value) => new Params((global::ElevenLabs.GetOrderByConfirmationNumberParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetOrderByConfirmationNumberParams?(Params @this) => @this.GetOrderByConfirmationNumber;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetOrderByConfirmationNumberParams? value)
        {
            GetOrderByConfirmationNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetOrderByConfirmationNumber(global::ElevenLabs.GetOrderByConfirmationNumberParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetClientOrdersParams value) => new Params((global::ElevenLabs.GetClientOrdersParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetClientOrdersParams?(Params @this) => @this.GetClientOrders;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetClientOrdersParams? value)
        {
            GetClientOrders = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetClientOrders(global::ElevenLabs.GetClientOrdersParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateOrderParams value) => new Params((global::ElevenLabs.UpdateOrderParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateOrderParams?(Params @this) => @this.UpdateOrder;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateOrderParams? value)
        {
            UpdateOrder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateOrder(global::ElevenLabs.UpdateOrderParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CancelOrderParams value) => new Params((global::ElevenLabs.CancelOrderParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CancelOrderParams?(Params @this) => @this.CancelOrder;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CancelOrderParams? value)
        {
            CancelOrder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCancelOrder(global::ElevenLabs.CancelOrderParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListGroupSessionsParams value) => new Params((global::ElevenLabs.ListGroupSessionsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListGroupSessionsParams?(Params @this) => @this.ListGroupSessions;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListGroupSessionsParams? value)
        {
            ListGroupSessions = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListGroupSessions(global::ElevenLabs.ListGroupSessionsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ScheduleGroupSessionParams value) => new Params((global::ElevenLabs.ScheduleGroupSessionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ScheduleGroupSessionParams?(Params @this) => @this.ScheduleGroupSession;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ScheduleGroupSessionParams? value)
        {
            ScheduleGroupSession = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromScheduleGroupSession(global::ElevenLabs.ScheduleGroupSessionParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.RegisterForGroupSessionParams value) => new Params((global::ElevenLabs.RegisterForGroupSessionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.RegisterForGroupSessionParams?(Params @this) => @this.RegisterForGroupSession;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.RegisterForGroupSessionParams? value)
        {
            RegisterForGroupSession = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromRegisterForGroupSession(global::ElevenLabs.RegisterForGroupSessionParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CancelGroupSessionRegistrationParams value) => new Params((global::ElevenLabs.CancelGroupSessionRegistrationParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CancelGroupSessionRegistrationParams?(Params @this) => @this.CancelGroupSessionRegistration;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CancelGroupSessionRegistrationParams? value)
        {
            CancelGroupSessionRegistration = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCancelGroupSessionRegistration(global::ElevenLabs.CancelGroupSessionRegistrationParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateGroupSessionSeatsParams value) => new Params((global::ElevenLabs.UpdateGroupSessionSeatsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateGroupSessionSeatsParams?(Params @this) => @this.UpdateGroupSessionSeats;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateGroupSessionSeatsParams? value)
        {
            UpdateGroupSessionSeats = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateGroupSessionSeats(global::ElevenLabs.UpdateGroupSessionSeatsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CancelGroupSessionForAllParams value) => new Params((global::ElevenLabs.CancelGroupSessionForAllParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CancelGroupSessionForAllParams?(Params @this) => @this.CancelGroupSessionForAll;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CancelGroupSessionForAllParams? value)
        {
            CancelGroupSessionForAll = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCancelGroupSessionForAll(global::ElevenLabs.CancelGroupSessionForAllParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteGroupSessionParams value) => new Params((global::ElevenLabs.DeleteGroupSessionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteGroupSessionParams?(Params @this) => @this.DeleteGroupSession;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteGroupSessionParams? value)
        {
            DeleteGroupSession = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteGroupSession(global::ElevenLabs.DeleteGroupSessionParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListCalendarEventsParams value) => new Params((global::ElevenLabs.ListCalendarEventsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListCalendarEventsParams?(Params @this) => @this.ListCalendarEvents;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListCalendarEventsParams? value)
        {
            ListCalendarEvents = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListCalendarEvents(global::ElevenLabs.ListCalendarEventsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateCalendarEventParams value) => new Params((global::ElevenLabs.UpdateCalendarEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateCalendarEventParams?(Params @this) => @this.UpdateCalendarEvent;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateCalendarEventParams? value)
        {
            UpdateCalendarEvent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateCalendarEvent(global::ElevenLabs.UpdateCalendarEventParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CancelCalendarEventParams value) => new Params((global::ElevenLabs.CancelCalendarEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CancelCalendarEventParams?(Params @this) => @this.CancelCalendarEvent;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CancelCalendarEventParams? value)
        {
            CancelCalendarEvent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCancelCalendarEvent(global::ElevenLabs.CancelCalendarEventParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.RestoreCalendarEventParams value) => new Params((global::ElevenLabs.RestoreCalendarEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.RestoreCalendarEventParams?(Params @this) => @this.RestoreCalendarEvent;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.RestoreCalendarEventParams? value)
        {
            RestoreCalendarEvent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromRestoreCalendarEvent(global::ElevenLabs.RestoreCalendarEventParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteCalendarEventParams value) => new Params((global::ElevenLabs.DeleteCalendarEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteCalendarEventParams?(Params @this) => @this.DeleteCalendarEvent;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteCalendarEventParams? value)
        {
            DeleteCalendarEvent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteCalendarEvent(global::ElevenLabs.DeleteCalendarEventParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListCustomerFacingAgentsParams value) => new Params((global::ElevenLabs.ListCustomerFacingAgentsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListCustomerFacingAgentsParams?(Params @this) => @this.ListCustomerFacingAgents;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListCustomerFacingAgentsParams? value)
        {
            ListCustomerFacingAgents = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListCustomerFacingAgents(global::ElevenLabs.ListCustomerFacingAgentsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetAgentConfigParams value) => new Params((global::ElevenLabs.GetAgentConfigParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetAgentConfigParams?(Params @this) => @this.GetAgentConfig;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetAgentConfigParams? value)
        {
            GetAgentConfig = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetAgentConfig(global::ElevenLabs.GetAgentConfigParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListAgentRulesParams value) => new Params((global::ElevenLabs.ListAgentRulesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListAgentRulesParams?(Params @this) => @this.ListAgentRules;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListAgentRulesParams? value)
        {
            ListAgentRules = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListAgentRules(global::ElevenLabs.ListAgentRulesParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateAgentRuleParams value) => new Params((global::ElevenLabs.CreateAgentRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateAgentRuleParams?(Params @this) => @this.CreateAgentRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateAgentRuleParams? value)
        {
            CreateAgentRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateAgentRule(global::ElevenLabs.CreateAgentRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateAgentRuleParams value) => new Params((global::ElevenLabs.UpdateAgentRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateAgentRuleParams?(Params @this) => @this.UpdateAgentRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateAgentRuleParams? value)
        {
            UpdateAgentRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateAgentRule(global::ElevenLabs.UpdateAgentRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteAgentRuleParams value) => new Params((global::ElevenLabs.DeleteAgentRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteAgentRuleParams?(Params @this) => @this.DeleteAgentRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteAgentRuleParams? value)
        {
            DeleteAgentRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteAgentRule(global::ElevenLabs.DeleteAgentRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListTransferRulesParams value) => new Params((global::ElevenLabs.ListTransferRulesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListTransferRulesParams?(Params @this) => @this.ListTransferRules;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListTransferRulesParams? value)
        {
            ListTransferRules = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListTransferRules(global::ElevenLabs.ListTransferRulesParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateTransferRuleParams value) => new Params((global::ElevenLabs.CreateTransferRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateTransferRuleParams?(Params @this) => @this.CreateTransferRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateTransferRuleParams? value)
        {
            CreateTransferRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateTransferRule(global::ElevenLabs.CreateTransferRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateTransferRuleParams value) => new Params((global::ElevenLabs.UpdateTransferRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateTransferRuleParams?(Params @this) => @this.UpdateTransferRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateTransferRuleParams? value)
        {
            UpdateTransferRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateTransferRule(global::ElevenLabs.UpdateTransferRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteTransferRuleParams value) => new Params((global::ElevenLabs.DeleteTransferRuleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteTransferRuleParams?(Params @this) => @this.DeleteTransferRule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteTransferRuleParams? value)
        {
            DeleteTransferRule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteTransferRule(global::ElevenLabs.DeleteTransferRuleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListAgentProceduresParams value) => new Params((global::ElevenLabs.ListAgentProceduresParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListAgentProceduresParams?(Params @this) => @this.ListAgentProcedures;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListAgentProceduresParams? value)
        {
            ListAgentProcedures = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListAgentProcedures(global::ElevenLabs.ListAgentProceduresParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListAgentReferencesParams value) => new Params((global::ElevenLabs.ListAgentReferencesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListAgentReferencesParams?(Params @this) => @this.ListAgentReferences;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListAgentReferencesParams? value)
        {
            ListAgentReferences = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListAgentReferences(global::ElevenLabs.ListAgentReferencesParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetConversationDetailsParams value) => new Params((global::ElevenLabs.GetConversationDetailsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetConversationDetailsParams?(Params @this) => @this.GetConversationDetails;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetConversationDetailsParams? value)
        {
            GetConversationDetails = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetConversationDetails(global::ElevenLabs.GetConversationDetailsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateAgentProcedureParams value) => new Params((global::ElevenLabs.CreateAgentProcedureParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateAgentProcedureParams?(Params @this) => @this.CreateAgentProcedure;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateAgentProcedureParams? value)
        {
            CreateAgentProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateAgentProcedure(global::ElevenLabs.CreateAgentProcedureParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateAgentProcedureParams value) => new Params((global::ElevenLabs.UpdateAgentProcedureParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateAgentProcedureParams?(Params @this) => @this.UpdateAgentProcedure;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateAgentProcedureParams? value)
        {
            UpdateAgentProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateAgentProcedure(global::ElevenLabs.UpdateAgentProcedureParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteAgentProcedureParams value) => new Params((global::ElevenLabs.DeleteAgentProcedureParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteAgentProcedureParams?(Params @this) => @this.DeleteAgentProcedure;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteAgentProcedureParams? value)
        {
            DeleteAgentProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteAgentProcedure(global::ElevenLabs.DeleteAgentProcedureParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListHolidaysParams value) => new Params((global::ElevenLabs.ListHolidaysParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListHolidaysParams?(Params @this) => @this.ListHolidays;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListHolidaysParams? value)
        {
            ListHolidays = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListHolidays(global::ElevenLabs.ListHolidaysParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListKnowledgeGapsParams value) => new Params((global::ElevenLabs.ListKnowledgeGapsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListKnowledgeGapsParams?(Params @this) => @this.ListKnowledgeGaps;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListKnowledgeGapsParams? value)
        {
            ListKnowledgeGaps = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListKnowledgeGaps(global::ElevenLabs.ListKnowledgeGapsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.AnswerKnowledgeGapParams value) => new Params((global::ElevenLabs.AnswerKnowledgeGapParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.AnswerKnowledgeGapParams?(Params @this) => @this.AnswerKnowledgeGap;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.AnswerKnowledgeGapParams? value)
        {
            AnswerKnowledgeGap = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromAnswerKnowledgeGap(global::ElevenLabs.AnswerKnowledgeGapParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListNewActivityParams value) => new Params((global::ElevenLabs.ListNewActivityParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListNewActivityParams?(Params @this) => @this.ListNewActivity;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListNewActivityParams? value)
        {
            ListNewActivity = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListNewActivity(global::ElevenLabs.ListNewActivityParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.MarkActivityReadParams value) => new Params((global::ElevenLabs.MarkActivityReadParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.MarkActivityReadParams?(Params @this) => @this.MarkActivityRead;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.MarkActivityReadParams? value)
        {
            MarkActivityRead = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromMarkActivityRead(global::ElevenLabs.MarkActivityReadParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateHolidayParams value) => new Params((global::ElevenLabs.CreateHolidayParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateHolidayParams?(Params @this) => @this.CreateHoliday;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateHolidayParams? value)
        {
            CreateHoliday = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateHoliday(global::ElevenLabs.CreateHolidayParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateHolidayParams value) => new Params((global::ElevenLabs.UpdateHolidayParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateHolidayParams?(Params @this) => @this.UpdateHoliday;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateHolidayParams? value)
        {
            UpdateHoliday = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateHoliday(global::ElevenLabs.UpdateHolidayParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteHolidayParams value) => new Params((global::ElevenLabs.DeleteHolidayParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteHolidayParams?(Params @this) => @this.DeleteHoliday;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteHolidayParams? value)
        {
            DeleteHoliday = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteHoliday(global::ElevenLabs.DeleteHolidayParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetScheduleParams value) => new Params((global::ElevenLabs.GetScheduleParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetScheduleParams?(Params @this) => @this.GetSchedule;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetScheduleParams? value)
        {
            GetSchedule = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetSchedule(global::ElevenLabs.GetScheduleParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.SubmitBusinessInfoParams value) => new Params((global::ElevenLabs.SubmitBusinessInfoParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SubmitBusinessInfoParams?(Params @this) => @this.SubmitBusinessInfo;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.SubmitBusinessInfoParams? value)
        {
            SubmitBusinessInfo = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromSubmitBusinessInfo(global::ElevenLabs.SubmitBusinessInfoParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateBusinessInfoParams value) => new Params((global::ElevenLabs.UpdateBusinessInfoParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateBusinessInfoParams?(Params @this) => @this.UpdateBusinessInfo;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateBusinessInfoParams? value)
        {
            UpdateBusinessInfo = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateBusinessInfo(global::ElevenLabs.UpdateBusinessInfoParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateAgentConfigParams value) => new Params((global::ElevenLabs.UpdateAgentConfigParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateAgentConfigParams?(Params @this) => @this.UpdateAgentConfig;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateAgentConfigParams? value)
        {
            UpdateAgentConfig = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateAgentConfig(global::ElevenLabs.UpdateAgentConfigParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetAnalyticsSummaryParams value) => new Params((global::ElevenLabs.GetAnalyticsSummaryParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetAnalyticsSummaryParams?(Params @this) => @this.GetAnalyticsSummary;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetAnalyticsSummaryParams? value)
        {
            GetAnalyticsSummary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetAnalyticsSummary(global::ElevenLabs.GetAnalyticsSummaryParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetWorkspacePlanParams value) => new Params((global::ElevenLabs.GetWorkspacePlanParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetWorkspacePlanParams?(Params @this) => @this.GetWorkspacePlan;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetWorkspacePlanParams? value)
        {
            GetWorkspacePlan = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetWorkspacePlan(global::ElevenLabs.GetWorkspacePlanParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetBookingPageSettingsParams value) => new Params((global::ElevenLabs.GetBookingPageSettingsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetBookingPageSettingsParams?(Params @this) => @this.GetBookingPageSettings;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetBookingPageSettingsParams? value)
        {
            GetBookingPageSettings = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetBookingPageSettings(global::ElevenLabs.GetBookingPageSettingsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateBookingPageSettingsParams value) => new Params((global::ElevenLabs.UpdateBookingPageSettingsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateBookingPageSettingsParams?(Params @this) => @this.UpdateBookingPageSettings;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateBookingPageSettingsParams? value)
        {
            UpdateBookingPageSettings = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateBookingPageSettings(global::ElevenLabs.UpdateBookingPageSettingsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateBookingPageAppearanceParams value) => new Params((global::ElevenLabs.UpdateBookingPageAppearanceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateBookingPageAppearanceParams?(Params @this) => @this.UpdateBookingPageAppearance;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateBookingPageAppearanceParams? value)
        {
            UpdateBookingPageAppearance = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateBookingPageAppearance(global::ElevenLabs.UpdateBookingPageAppearanceParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.GetBookingSlugStatusParams value) => new Params((global::ElevenLabs.GetBookingSlugStatusParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GetBookingSlugStatusParams?(Params @this) => @this.GetBookingSlugStatus;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.GetBookingSlugStatusParams? value)
        {
            GetBookingSlugStatus = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromGetBookingSlugStatus(global::ElevenLabs.GetBookingSlugStatusParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ConfirmChangeParams value) => new Params((global::ElevenLabs.ConfirmChangeParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ConfirmChangeParams?(Params @this) => @this.SmbConfirmChange;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ConfirmChangeParams? value)
        {
            SmbConfirmChange = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromSmbConfirmChange(global::ElevenLabs.ConfirmChangeParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.SetBookingSlugParams value) => new Params((global::ElevenLabs.SetBookingSlugParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SetBookingSlugParams?(Params @this) => @this.SetBookingSlug;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.SetBookingSlugParams? value)
        {
            SetBookingSlug = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromSetBookingSlug(global::ElevenLabs.SetBookingSlugParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListClientInteractionsParams value) => new Params((global::ElevenLabs.ListClientInteractionsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListClientInteractionsParams?(Params @this) => @this.ListClientInteractions;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListClientInteractionsParams? value)
        {
            ListClientInteractions = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListClientInteractions(global::ElevenLabs.ListClientInteractionsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateClientInteractionParams value) => new Params((global::ElevenLabs.CreateClientInteractionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateClientInteractionParams?(Params @this) => @this.CreateClientInteraction;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateClientInteractionParams? value)
        {
            CreateClientInteraction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateClientInteraction(global::ElevenLabs.CreateClientInteractionParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteClientInteractionParams value) => new Params((global::ElevenLabs.DeleteClientInteractionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteClientInteractionParams?(Params @this) => @this.DeleteClientInteraction;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteClientInteractionParams? value)
        {
            DeleteClientInteraction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteClientInteraction(global::ElevenLabs.DeleteClientInteractionParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ListLocationsParams value) => new Params((global::ElevenLabs.ListLocationsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ListLocationsParams?(Params @this) => @this.ListLocations;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ListLocationsParams? value)
        {
            ListLocations = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromListLocations(global::ElevenLabs.ListLocationsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateLocationParams value) => new Params((global::ElevenLabs.CreateLocationParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateLocationParams?(Params @this) => @this.CreateLocation;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateLocationParams? value)
        {
            CreateLocation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateLocation(global::ElevenLabs.CreateLocationParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.UpdateLocationParams value) => new Params((global::ElevenLabs.UpdateLocationParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateLocationParams?(Params @this) => @this.UpdateLocation;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.UpdateLocationParams? value)
        {
            UpdateLocation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromUpdateLocation(global::ElevenLabs.UpdateLocationParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.DeleteLocationParams value) => new Params((global::ElevenLabs.DeleteLocationParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DeleteLocationParams?(Params @this) => @this.DeleteLocation;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.DeleteLocationParams? value)
        {
            DeleteLocation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromDeleteLocation(global::ElevenLabs.DeleteLocationParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.LeaveMessageParams value) => new Params((global::ElevenLabs.LeaveMessageParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.LeaveMessageParams?(Params @this) => @this.LeaveMessage;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.LeaveMessageParams? value)
        {
            LeaveMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromLeaveMessage(global::ElevenLabs.LeaveMessageParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateServiceQuoteRequestParams value) => new Params((global::ElevenLabs.CreateServiceQuoteRequestParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateServiceQuoteRequestParams?(Params @this) => @this.CreateServiceQuoteRequest;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateServiceQuoteRequestParams? value)
        {
            CreateServiceQuoteRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateServiceQuoteRequest(global::ElevenLabs.CreateServiceQuoteRequestParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.CreateProductQuoteRequestParams value) => new Params((global::ElevenLabs.CreateProductQuoteRequestParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CreateProductQuoteRequestParams?(Params @this) => @this.CreateProductQuoteRequest;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.CreateProductQuoteRequestParams? value)
        {
            CreateProductQuoteRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromCreateProductQuoteRequest(global::ElevenLabs.CreateProductQuoteRequestParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ReportKnowledgeGapParams value) => new Params((global::ElevenLabs.ReportKnowledgeGapParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ReportKnowledgeGapParams?(Params @this) => @this.ReportKnowledgeGap;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ReportKnowledgeGapParams? value)
        {
            ReportKnowledgeGap = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromReportKnowledgeGap(global::ElevenLabs.ReportKnowledgeGapParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OptInSmsReminderParams value) => new Params((global::ElevenLabs.OptInSmsReminderParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OptInSmsReminderParams?(Params @this) => @this.OptInSmsReminder;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OptInSmsReminderParams? value)
        {
            OptInSmsReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOptInSmsReminder(global::ElevenLabs.OptInSmsReminderParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OptOutSmsReminderParams value) => new Params((global::ElevenLabs.OptOutSmsReminderParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OptOutSmsReminderParams?(Params @this) => @this.OptOutSmsReminder;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OptOutSmsReminderParams? value)
        {
            OptOutSmsReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOptOutSmsReminder(global::ElevenLabs.OptOutSmsReminderParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.TriggerUserVerificationParams value) => new Params((global::ElevenLabs.TriggerUserVerificationParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TriggerUserVerificationParams?(Params @this) => @this.TriggerUserVerification;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.TriggerUserVerificationParams? value)
        {
            TriggerUserVerification = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromTriggerUserVerification(global::ElevenLabs.TriggerUserVerificationParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.ValidateUserVerificationCodeParams value) => new Params((global::ElevenLabs.ValidateUserVerificationCodeParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ValidateUserVerificationCodeParams?(Params @this) => @this.ValidateUserVerificationCode;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.ValidateUserVerificationCodeParams? value)
        {
            ValidateUserVerificationCode = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromValidateUserVerificationCode(global::ElevenLabs.ValidateUserVerificationCodeParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerListStaffParams value) => new Params((global::ElevenLabs.OwnerListStaffParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerListStaffParams?(Params @this) => @this.OwnerListStaff;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerListStaffParams? value)
        {
            OwnerListStaff = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerListStaff(global::ElevenLabs.OwnerListStaffParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerListAssetsParams value) => new Params((global::ElevenLabs.OwnerListAssetsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerListAssetsParams?(Params @this) => @this.OwnerListAssets;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerListAssetsParams? value)
        {
            OwnerListAssets = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerListAssets(global::ElevenLabs.OwnerListAssetsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerListLocationsParams value) => new Params((global::ElevenLabs.OwnerListLocationsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerListLocationsParams?(Params @this) => @this.OwnerListLocations;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerListLocationsParams? value)
        {
            OwnerListLocations = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerListLocations(global::ElevenLabs.OwnerListLocationsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerListServicesParams value) => new Params((global::ElevenLabs.OwnerListServicesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerListServicesParams?(Params @this) => @this.OwnerListServices;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerListServicesParams? value)
        {
            OwnerListServices = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerListServices(global::ElevenLabs.OwnerListServicesParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerListProductsParams value) => new Params((global::ElevenLabs.OwnerListProductsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerListProductsParams?(Params @this) => @this.OwnerListProducts;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerListProductsParams? value)
        {
            OwnerListProducts = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerListProducts(global::ElevenLabs.OwnerListProductsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params(global::ElevenLabs.OwnerGetClientAppointmentsParams value) => new Params((global::ElevenLabs.OwnerGetClientAppointmentsParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OwnerGetClientAppointmentsParams?(Params @this) => @this.OwnerGetClientAppointments;

        /// <summary>
        ///
        /// </summary>
        public Params(global::ElevenLabs.OwnerGetClientAppointmentsParams? value)
        {
            OwnerGetClientAppointments = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params FromOwnerGetClientAppointments(global::ElevenLabs.OwnerGetClientAppointmentsParams? value) => new Params(value);

        /// <summary>
        ///
        /// </summary>
        public Params(
            global::ElevenLabs.SMBToolConfigParamsDiscriminatorSmbToolType? smbToolType,
            global::ElevenLabs.SearchClientsParams? searchClients,
            global::ElevenLabs.SendCustomEmailParams? sendCustomEmail,
            global::ElevenLabs.ListClientsParams? listClients,
            global::ElevenLabs.GetClientByPhoneParams? getClientByPhone,
            global::ElevenLabs.CreateClientParams? createClient,
            global::ElevenLabs.UpdateClientParams? updateClient,
            global::ElevenLabs.DeleteClientParams? deleteClient,
            global::ElevenLabs.ListStaffParams? listStaff,
            global::ElevenLabs.CreateStaffParams? createStaff,
            global::ElevenLabs.UpdateStaffParams? updateStaff,
            global::ElevenLabs.DeleteStaffParams? deleteStaff,
            global::ElevenLabs.ListAssetsParams? listAssets,
            global::ElevenLabs.CreateAssetParams? createAsset,
            global::ElevenLabs.UpdateAssetParams? updateAsset,
            global::ElevenLabs.DeleteAssetParams? deleteAsset,
            global::ElevenLabs.ListServicesParams? listServices,
            global::ElevenLabs.CreateServiceParams? createService,
            global::ElevenLabs.UpdateServiceParams? updateService,
            global::ElevenLabs.DeleteServiceParams? deleteService,
            global::ElevenLabs.ListProductsParams? listProducts,
            global::ElevenLabs.CreateProductParams? createProduct,
            global::ElevenLabs.UpdateProductParams? updateProduct,
            global::ElevenLabs.DeleteProductParams? deleteProduct,
            global::ElevenLabs.CheckServiceAvailabilityParams? checkServiceAvailability,
            global::ElevenLabs.CreateClientAppointmentParams? createClientAppointment,
            global::ElevenLabs.GetClientAppointmentsParams? getClientAppointments,
            global::ElevenLabs.GetAppointmentByConfirmationNumberParams? getAppointmentByConfirmationNumber,
            global::ElevenLabs.CreateOrderParams? createOrder,
            global::ElevenLabs.GetOrderByConfirmationNumberParams? getOrderByConfirmationNumber,
            global::ElevenLabs.GetClientOrdersParams? getClientOrders,
            global::ElevenLabs.UpdateOrderParams? updateOrder,
            global::ElevenLabs.CancelOrderParams? cancelOrder,
            global::ElevenLabs.ListGroupSessionsParams? listGroupSessions,
            global::ElevenLabs.ScheduleGroupSessionParams? scheduleGroupSession,
            global::ElevenLabs.RegisterForGroupSessionParams? registerForGroupSession,
            global::ElevenLabs.CancelGroupSessionRegistrationParams? cancelGroupSessionRegistration,
            global::ElevenLabs.UpdateGroupSessionSeatsParams? updateGroupSessionSeats,
            global::ElevenLabs.CancelGroupSessionForAllParams? cancelGroupSessionForAll,
            global::ElevenLabs.DeleteGroupSessionParams? deleteGroupSession,
            global::ElevenLabs.ListCalendarEventsParams? listCalendarEvents,
            global::ElevenLabs.UpdateCalendarEventParams? updateCalendarEvent,
            global::ElevenLabs.CancelCalendarEventParams? cancelCalendarEvent,
            global::ElevenLabs.RestoreCalendarEventParams? restoreCalendarEvent,
            global::ElevenLabs.DeleteCalendarEventParams? deleteCalendarEvent,
            global::ElevenLabs.ListCustomerFacingAgentsParams? listCustomerFacingAgents,
            global::ElevenLabs.GetAgentConfigParams? getAgentConfig,
            global::ElevenLabs.ListAgentRulesParams? listAgentRules,
            global::ElevenLabs.CreateAgentRuleParams? createAgentRule,
            global::ElevenLabs.UpdateAgentRuleParams? updateAgentRule,
            global::ElevenLabs.DeleteAgentRuleParams? deleteAgentRule,
            global::ElevenLabs.ListTransferRulesParams? listTransferRules,
            global::ElevenLabs.CreateTransferRuleParams? createTransferRule,
            global::ElevenLabs.UpdateTransferRuleParams? updateTransferRule,
            global::ElevenLabs.DeleteTransferRuleParams? deleteTransferRule,
            global::ElevenLabs.ListAgentProceduresParams? listAgentProcedures,
            global::ElevenLabs.ListAgentReferencesParams? listAgentReferences,
            global::ElevenLabs.GetConversationDetailsParams? getConversationDetails,
            global::ElevenLabs.CreateAgentProcedureParams? createAgentProcedure,
            global::ElevenLabs.UpdateAgentProcedureParams? updateAgentProcedure,
            global::ElevenLabs.DeleteAgentProcedureParams? deleteAgentProcedure,
            global::ElevenLabs.ListHolidaysParams? listHolidays,
            global::ElevenLabs.ListKnowledgeGapsParams? listKnowledgeGaps,
            global::ElevenLabs.AnswerKnowledgeGapParams? answerKnowledgeGap,
            global::ElevenLabs.ListNewActivityParams? listNewActivity,
            global::ElevenLabs.MarkActivityReadParams? markActivityRead,
            global::ElevenLabs.CreateHolidayParams? createHoliday,
            global::ElevenLabs.UpdateHolidayParams? updateHoliday,
            global::ElevenLabs.DeleteHolidayParams? deleteHoliday,
            global::ElevenLabs.GetScheduleParams? getSchedule,
            global::ElevenLabs.SubmitBusinessInfoParams? submitBusinessInfo,
            global::ElevenLabs.UpdateBusinessInfoParams? updateBusinessInfo,
            global::ElevenLabs.UpdateAgentConfigParams? updateAgentConfig,
            global::ElevenLabs.GetAnalyticsSummaryParams? getAnalyticsSummary,
            global::ElevenLabs.GetWorkspacePlanParams? getWorkspacePlan,
            global::ElevenLabs.GetBookingPageSettingsParams? getBookingPageSettings,
            global::ElevenLabs.UpdateBookingPageSettingsParams? updateBookingPageSettings,
            global::ElevenLabs.UpdateBookingPageAppearanceParams? updateBookingPageAppearance,
            global::ElevenLabs.GetBookingSlugStatusParams? getBookingSlugStatus,
            global::ElevenLabs.ConfirmChangeParams? smbConfirmChange,
            global::ElevenLabs.SetBookingSlugParams? setBookingSlug,
            global::ElevenLabs.ListClientInteractionsParams? listClientInteractions,
            global::ElevenLabs.CreateClientInteractionParams? createClientInteraction,
            global::ElevenLabs.DeleteClientInteractionParams? deleteClientInteraction,
            global::ElevenLabs.ListLocationsParams? listLocations,
            global::ElevenLabs.CreateLocationParams? createLocation,
            global::ElevenLabs.UpdateLocationParams? updateLocation,
            global::ElevenLabs.DeleteLocationParams? deleteLocation,
            global::ElevenLabs.LeaveMessageParams? leaveMessage,
            global::ElevenLabs.CreateServiceQuoteRequestParams? createServiceQuoteRequest,
            global::ElevenLabs.CreateProductQuoteRequestParams? createProductQuoteRequest,
            global::ElevenLabs.ReportKnowledgeGapParams? reportKnowledgeGap,
            global::ElevenLabs.OptInSmsReminderParams? optInSmsReminder,
            global::ElevenLabs.OptOutSmsReminderParams? optOutSmsReminder,
            global::ElevenLabs.TriggerUserVerificationParams? triggerUserVerification,
            global::ElevenLabs.ValidateUserVerificationCodeParams? validateUserVerificationCode,
            global::ElevenLabs.OwnerListStaffParams? ownerListStaff,
            global::ElevenLabs.OwnerListAssetsParams? ownerListAssets,
            global::ElevenLabs.OwnerListLocationsParams? ownerListLocations,
            global::ElevenLabs.OwnerListServicesParams? ownerListServices,
            global::ElevenLabs.OwnerListProductsParams? ownerListProducts,
            global::ElevenLabs.OwnerGetClientAppointmentsParams? ownerGetClientAppointments
            )
        {
            SmbToolType = smbToolType;

            SearchClients = searchClients;
            SendCustomEmail = sendCustomEmail;
            ListClients = listClients;
            GetClientByPhone = getClientByPhone;
            CreateClient = createClient;
            UpdateClient = updateClient;
            DeleteClient = deleteClient;
            ListStaff = listStaff;
            CreateStaff = createStaff;
            UpdateStaff = updateStaff;
            DeleteStaff = deleteStaff;
            ListAssets = listAssets;
            CreateAsset = createAsset;
            UpdateAsset = updateAsset;
            DeleteAsset = deleteAsset;
            ListServices = listServices;
            CreateService = createService;
            UpdateService = updateService;
            DeleteService = deleteService;
            ListProducts = listProducts;
            CreateProduct = createProduct;
            UpdateProduct = updateProduct;
            DeleteProduct = deleteProduct;
            CheckServiceAvailability = checkServiceAvailability;
            CreateClientAppointment = createClientAppointment;
            GetClientAppointments = getClientAppointments;
            GetAppointmentByConfirmationNumber = getAppointmentByConfirmationNumber;
            CreateOrder = createOrder;
            GetOrderByConfirmationNumber = getOrderByConfirmationNumber;
            GetClientOrders = getClientOrders;
            UpdateOrder = updateOrder;
            CancelOrder = cancelOrder;
            ListGroupSessions = listGroupSessions;
            ScheduleGroupSession = scheduleGroupSession;
            RegisterForGroupSession = registerForGroupSession;
            CancelGroupSessionRegistration = cancelGroupSessionRegistration;
            UpdateGroupSessionSeats = updateGroupSessionSeats;
            CancelGroupSessionForAll = cancelGroupSessionForAll;
            DeleteGroupSession = deleteGroupSession;
            ListCalendarEvents = listCalendarEvents;
            UpdateCalendarEvent = updateCalendarEvent;
            CancelCalendarEvent = cancelCalendarEvent;
            RestoreCalendarEvent = restoreCalendarEvent;
            DeleteCalendarEvent = deleteCalendarEvent;
            ListCustomerFacingAgents = listCustomerFacingAgents;
            GetAgentConfig = getAgentConfig;
            ListAgentRules = listAgentRules;
            CreateAgentRule = createAgentRule;
            UpdateAgentRule = updateAgentRule;
            DeleteAgentRule = deleteAgentRule;
            ListTransferRules = listTransferRules;
            CreateTransferRule = createTransferRule;
            UpdateTransferRule = updateTransferRule;
            DeleteTransferRule = deleteTransferRule;
            ListAgentProcedures = listAgentProcedures;
            ListAgentReferences = listAgentReferences;
            GetConversationDetails = getConversationDetails;
            CreateAgentProcedure = createAgentProcedure;
            UpdateAgentProcedure = updateAgentProcedure;
            DeleteAgentProcedure = deleteAgentProcedure;
            ListHolidays = listHolidays;
            ListKnowledgeGaps = listKnowledgeGaps;
            AnswerKnowledgeGap = answerKnowledgeGap;
            ListNewActivity = listNewActivity;
            MarkActivityRead = markActivityRead;
            CreateHoliday = createHoliday;
            UpdateHoliday = updateHoliday;
            DeleteHoliday = deleteHoliday;
            GetSchedule = getSchedule;
            SubmitBusinessInfo = submitBusinessInfo;
            UpdateBusinessInfo = updateBusinessInfo;
            UpdateAgentConfig = updateAgentConfig;
            GetAnalyticsSummary = getAnalyticsSummary;
            GetWorkspacePlan = getWorkspacePlan;
            GetBookingPageSettings = getBookingPageSettings;
            UpdateBookingPageSettings = updateBookingPageSettings;
            UpdateBookingPageAppearance = updateBookingPageAppearance;
            GetBookingSlugStatus = getBookingSlugStatus;
            SmbConfirmChange = smbConfirmChange;
            SetBookingSlug = setBookingSlug;
            ListClientInteractions = listClientInteractions;
            CreateClientInteraction = createClientInteraction;
            DeleteClientInteraction = deleteClientInteraction;
            ListLocations = listLocations;
            CreateLocation = createLocation;
            UpdateLocation = updateLocation;
            DeleteLocation = deleteLocation;
            LeaveMessage = leaveMessage;
            CreateServiceQuoteRequest = createServiceQuoteRequest;
            CreateProductQuoteRequest = createProductQuoteRequest;
            ReportKnowledgeGap = reportKnowledgeGap;
            OptInSmsReminder = optInSmsReminder;
            OptOutSmsReminder = optOutSmsReminder;
            TriggerUserVerification = triggerUserVerification;
            ValidateUserVerificationCode = validateUserVerificationCode;
            OwnerListStaff = ownerListStaff;
            OwnerListAssets = ownerListAssets;
            OwnerListLocations = ownerListLocations;
            OwnerListServices = ownerListServices;
            OwnerListProducts = ownerListProducts;
            OwnerGetClientAppointments = ownerGetClientAppointments;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OwnerGetClientAppointments as object ??
            OwnerListProducts as object ??
            OwnerListServices as object ??
            OwnerListLocations as object ??
            OwnerListAssets as object ??
            OwnerListStaff as object ??
            ValidateUserVerificationCode as object ??
            TriggerUserVerification as object ??
            OptOutSmsReminder as object ??
            OptInSmsReminder as object ??
            ReportKnowledgeGap as object ??
            CreateProductQuoteRequest as object ??
            CreateServiceQuoteRequest as object ??
            LeaveMessage as object ??
            DeleteLocation as object ??
            UpdateLocation as object ??
            CreateLocation as object ??
            ListLocations as object ??
            DeleteClientInteraction as object ??
            CreateClientInteraction as object ??
            ListClientInteractions as object ??
            SetBookingSlug as object ??
            SmbConfirmChange as object ??
            GetBookingSlugStatus as object ??
            UpdateBookingPageAppearance as object ??
            UpdateBookingPageSettings as object ??
            GetBookingPageSettings as object ??
            GetWorkspacePlan as object ??
            GetAnalyticsSummary as object ??
            UpdateAgentConfig as object ??
            UpdateBusinessInfo as object ??
            SubmitBusinessInfo as object ??
            GetSchedule as object ??
            DeleteHoliday as object ??
            UpdateHoliday as object ??
            CreateHoliday as object ??
            MarkActivityRead as object ??
            ListNewActivity as object ??
            AnswerKnowledgeGap as object ??
            ListKnowledgeGaps as object ??
            ListHolidays as object ??
            DeleteAgentProcedure as object ??
            UpdateAgentProcedure as object ??
            CreateAgentProcedure as object ??
            GetConversationDetails as object ??
            ListAgentReferences as object ??
            ListAgentProcedures as object ??
            DeleteTransferRule as object ??
            UpdateTransferRule as object ??
            CreateTransferRule as object ??
            ListTransferRules as object ??
            DeleteAgentRule as object ??
            UpdateAgentRule as object ??
            CreateAgentRule as object ??
            ListAgentRules as object ??
            GetAgentConfig as object ??
            ListCustomerFacingAgents as object ??
            DeleteCalendarEvent as object ??
            RestoreCalendarEvent as object ??
            CancelCalendarEvent as object ??
            UpdateCalendarEvent as object ??
            ListCalendarEvents as object ??
            DeleteGroupSession as object ??
            CancelGroupSessionForAll as object ??
            UpdateGroupSessionSeats as object ??
            CancelGroupSessionRegistration as object ??
            RegisterForGroupSession as object ??
            ScheduleGroupSession as object ??
            ListGroupSessions as object ??
            CancelOrder as object ??
            UpdateOrder as object ??
            GetClientOrders as object ??
            GetOrderByConfirmationNumber as object ??
            CreateOrder as object ??
            GetAppointmentByConfirmationNumber as object ??
            GetClientAppointments as object ??
            CreateClientAppointment as object ??
            CheckServiceAvailability as object ??
            DeleteProduct as object ??
            UpdateProduct as object ??
            CreateProduct as object ??
            ListProducts as object ??
            DeleteService as object ??
            UpdateService as object ??
            CreateService as object ??
            ListServices as object ??
            DeleteAsset as object ??
            UpdateAsset as object ??
            CreateAsset as object ??
            ListAssets as object ??
            DeleteStaff as object ??
            UpdateStaff as object ??
            CreateStaff as object ??
            ListStaff as object ??
            DeleteClient as object ??
            UpdateClient as object ??
            CreateClient as object ??
            GetClientByPhone as object ??
            ListClients as object ??
            SendCustomEmail as object ??
            SearchClients as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SearchClients?.ToString() ??
            SendCustomEmail?.ToString() ??
            ListClients?.ToString() ??
            GetClientByPhone?.ToString() ??
            CreateClient?.ToString() ??
            UpdateClient?.ToString() ??
            DeleteClient?.ToString() ??
            ListStaff?.ToString() ??
            CreateStaff?.ToString() ??
            UpdateStaff?.ToString() ??
            DeleteStaff?.ToString() ??
            ListAssets?.ToString() ??
            CreateAsset?.ToString() ??
            UpdateAsset?.ToString() ??
            DeleteAsset?.ToString() ??
            ListServices?.ToString() ??
            CreateService?.ToString() ??
            UpdateService?.ToString() ??
            DeleteService?.ToString() ??
            ListProducts?.ToString() ??
            CreateProduct?.ToString() ??
            UpdateProduct?.ToString() ??
            DeleteProduct?.ToString() ??
            CheckServiceAvailability?.ToString() ??
            CreateClientAppointment?.ToString() ??
            GetClientAppointments?.ToString() ??
            GetAppointmentByConfirmationNumber?.ToString() ??
            CreateOrder?.ToString() ??
            GetOrderByConfirmationNumber?.ToString() ??
            GetClientOrders?.ToString() ??
            UpdateOrder?.ToString() ??
            CancelOrder?.ToString() ??
            ListGroupSessions?.ToString() ??
            ScheduleGroupSession?.ToString() ??
            RegisterForGroupSession?.ToString() ??
            CancelGroupSessionRegistration?.ToString() ??
            UpdateGroupSessionSeats?.ToString() ??
            CancelGroupSessionForAll?.ToString() ??
            DeleteGroupSession?.ToString() ??
            ListCalendarEvents?.ToString() ??
            UpdateCalendarEvent?.ToString() ??
            CancelCalendarEvent?.ToString() ??
            RestoreCalendarEvent?.ToString() ??
            DeleteCalendarEvent?.ToString() ??
            ListCustomerFacingAgents?.ToString() ??
            GetAgentConfig?.ToString() ??
            ListAgentRules?.ToString() ??
            CreateAgentRule?.ToString() ??
            UpdateAgentRule?.ToString() ??
            DeleteAgentRule?.ToString() ??
            ListTransferRules?.ToString() ??
            CreateTransferRule?.ToString() ??
            UpdateTransferRule?.ToString() ??
            DeleteTransferRule?.ToString() ??
            ListAgentProcedures?.ToString() ??
            ListAgentReferences?.ToString() ??
            GetConversationDetails?.ToString() ??
            CreateAgentProcedure?.ToString() ??
            UpdateAgentProcedure?.ToString() ??
            DeleteAgentProcedure?.ToString() ??
            ListHolidays?.ToString() ??
            ListKnowledgeGaps?.ToString() ??
            AnswerKnowledgeGap?.ToString() ??
            ListNewActivity?.ToString() ??
            MarkActivityRead?.ToString() ??
            CreateHoliday?.ToString() ??
            UpdateHoliday?.ToString() ??
            DeleteHoliday?.ToString() ??
            GetSchedule?.ToString() ??
            SubmitBusinessInfo?.ToString() ??
            UpdateBusinessInfo?.ToString() ??
            UpdateAgentConfig?.ToString() ??
            GetAnalyticsSummary?.ToString() ??
            GetWorkspacePlan?.ToString() ??
            GetBookingPageSettings?.ToString() ??
            UpdateBookingPageSettings?.ToString() ??
            UpdateBookingPageAppearance?.ToString() ??
            GetBookingSlugStatus?.ToString() ??
            SmbConfirmChange?.ToString() ??
            SetBookingSlug?.ToString() ??
            ListClientInteractions?.ToString() ??
            CreateClientInteraction?.ToString() ??
            DeleteClientInteraction?.ToString() ??
            ListLocations?.ToString() ??
            CreateLocation?.ToString() ??
            UpdateLocation?.ToString() ??
            DeleteLocation?.ToString() ??
            LeaveMessage?.ToString() ??
            CreateServiceQuoteRequest?.ToString() ??
            CreateProductQuoteRequest?.ToString() ??
            ReportKnowledgeGap?.ToString() ??
            OptInSmsReminder?.ToString() ??
            OptOutSmsReminder?.ToString() ??
            TriggerUserVerification?.ToString() ??
            ValidateUserVerificationCode?.ToString() ??
            OwnerListStaff?.ToString() ??
            OwnerListAssets?.ToString() ??
            OwnerListLocations?.ToString() ??
            OwnerListServices?.ToString() ??
            OwnerListProducts?.ToString() ??
            OwnerGetClientAppointments?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && IsOwnerListServices && !IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && IsOwnerListProducts && !IsOwnerGetClientAppointments || !IsSearchClients && !IsSendCustomEmail && !IsListClients && !IsGetClientByPhone && !IsCreateClient && !IsUpdateClient && !IsDeleteClient && !IsListStaff && !IsCreateStaff && !IsUpdateStaff && !IsDeleteStaff && !IsListAssets && !IsCreateAsset && !IsUpdateAsset && !IsDeleteAsset && !IsListServices && !IsCreateService && !IsUpdateService && !IsDeleteService && !IsListProducts && !IsCreateProduct && !IsUpdateProduct && !IsDeleteProduct && !IsCheckServiceAvailability && !IsCreateClientAppointment && !IsGetClientAppointments && !IsGetAppointmentByConfirmationNumber && !IsCreateOrder && !IsGetOrderByConfirmationNumber && !IsGetClientOrders && !IsUpdateOrder && !IsCancelOrder && !IsListGroupSessions && !IsScheduleGroupSession && !IsRegisterForGroupSession && !IsCancelGroupSessionRegistration && !IsUpdateGroupSessionSeats && !IsCancelGroupSessionForAll && !IsDeleteGroupSession && !IsListCalendarEvents && !IsUpdateCalendarEvent && !IsCancelCalendarEvent && !IsRestoreCalendarEvent && !IsDeleteCalendarEvent && !IsListCustomerFacingAgents && !IsGetAgentConfig && !IsListAgentRules && !IsCreateAgentRule && !IsUpdateAgentRule && !IsDeleteAgentRule && !IsListTransferRules && !IsCreateTransferRule && !IsUpdateTransferRule && !IsDeleteTransferRule && !IsListAgentProcedures && !IsListAgentReferences && !IsGetConversationDetails && !IsCreateAgentProcedure && !IsUpdateAgentProcedure && !IsDeleteAgentProcedure && !IsListHolidays && !IsListKnowledgeGaps && !IsAnswerKnowledgeGap && !IsListNewActivity && !IsMarkActivityRead && !IsCreateHoliday && !IsUpdateHoliday && !IsDeleteHoliday && !IsGetSchedule && !IsSubmitBusinessInfo && !IsUpdateBusinessInfo && !IsUpdateAgentConfig && !IsGetAnalyticsSummary && !IsGetWorkspacePlan && !IsGetBookingPageSettings && !IsUpdateBookingPageSettings && !IsUpdateBookingPageAppearance && !IsGetBookingSlugStatus && !IsSmbConfirmChange && !IsSetBookingSlug && !IsListClientInteractions && !IsCreateClientInteraction && !IsDeleteClientInteraction && !IsListLocations && !IsCreateLocation && !IsUpdateLocation && !IsDeleteLocation && !IsLeaveMessage && !IsCreateServiceQuoteRequest && !IsCreateProductQuoteRequest && !IsReportKnowledgeGap && !IsOptInSmsReminder && !IsOptOutSmsReminder && !IsTriggerUserVerification && !IsValidateUserVerificationCode && !IsOwnerListStaff && !IsOwnerListAssets && !IsOwnerListLocations && !IsOwnerListServices && !IsOwnerListProducts && IsOwnerGetClientAppointments;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.SearchClientsParams, TResult>? searchClients = null,
            global::System.Func<global::ElevenLabs.SendCustomEmailParams, TResult>? sendCustomEmail = null,
            global::System.Func<global::ElevenLabs.ListClientsParams, TResult>? listClients = null,
            global::System.Func<global::ElevenLabs.GetClientByPhoneParams, TResult>? getClientByPhone = null,
            global::System.Func<global::ElevenLabs.CreateClientParams, TResult>? createClient = null,
            global::System.Func<global::ElevenLabs.UpdateClientParams, TResult>? updateClient = null,
            global::System.Func<global::ElevenLabs.DeleteClientParams, TResult>? deleteClient = null,
            global::System.Func<global::ElevenLabs.ListStaffParams, TResult>? listStaff = null,
            global::System.Func<global::ElevenLabs.CreateStaffParams, TResult>? createStaff = null,
            global::System.Func<global::ElevenLabs.UpdateStaffParams, TResult>? updateStaff = null,
            global::System.Func<global::ElevenLabs.DeleteStaffParams, TResult>? deleteStaff = null,
            global::System.Func<global::ElevenLabs.ListAssetsParams, TResult>? listAssets = null,
            global::System.Func<global::ElevenLabs.CreateAssetParams, TResult>? createAsset = null,
            global::System.Func<global::ElevenLabs.UpdateAssetParams, TResult>? updateAsset = null,
            global::System.Func<global::ElevenLabs.DeleteAssetParams, TResult>? deleteAsset = null,
            global::System.Func<global::ElevenLabs.ListServicesParams, TResult>? listServices = null,
            global::System.Func<global::ElevenLabs.CreateServiceParams, TResult>? createService = null,
            global::System.Func<global::ElevenLabs.UpdateServiceParams, TResult>? updateService = null,
            global::System.Func<global::ElevenLabs.DeleteServiceParams, TResult>? deleteService = null,
            global::System.Func<global::ElevenLabs.ListProductsParams, TResult>? listProducts = null,
            global::System.Func<global::ElevenLabs.CreateProductParams, TResult>? createProduct = null,
            global::System.Func<global::ElevenLabs.UpdateProductParams, TResult>? updateProduct = null,
            global::System.Func<global::ElevenLabs.DeleteProductParams, TResult>? deleteProduct = null,
            global::System.Func<global::ElevenLabs.CheckServiceAvailabilityParams, TResult>? checkServiceAvailability = null,
            global::System.Func<global::ElevenLabs.CreateClientAppointmentParams, TResult>? createClientAppointment = null,
            global::System.Func<global::ElevenLabs.GetClientAppointmentsParams, TResult>? getClientAppointments = null,
            global::System.Func<global::ElevenLabs.GetAppointmentByConfirmationNumberParams, TResult>? getAppointmentByConfirmationNumber = null,
            global::System.Func<global::ElevenLabs.CreateOrderParams, TResult>? createOrder = null,
            global::System.Func<global::ElevenLabs.GetOrderByConfirmationNumberParams, TResult>? getOrderByConfirmationNumber = null,
            global::System.Func<global::ElevenLabs.GetClientOrdersParams, TResult>? getClientOrders = null,
            global::System.Func<global::ElevenLabs.UpdateOrderParams, TResult>? updateOrder = null,
            global::System.Func<global::ElevenLabs.CancelOrderParams, TResult>? cancelOrder = null,
            global::System.Func<global::ElevenLabs.ListGroupSessionsParams, TResult>? listGroupSessions = null,
            global::System.Func<global::ElevenLabs.ScheduleGroupSessionParams, TResult>? scheduleGroupSession = null,
            global::System.Func<global::ElevenLabs.RegisterForGroupSessionParams, TResult>? registerForGroupSession = null,
            global::System.Func<global::ElevenLabs.CancelGroupSessionRegistrationParams, TResult>? cancelGroupSessionRegistration = null,
            global::System.Func<global::ElevenLabs.UpdateGroupSessionSeatsParams, TResult>? updateGroupSessionSeats = null,
            global::System.Func<global::ElevenLabs.CancelGroupSessionForAllParams, TResult>? cancelGroupSessionForAll = null,
            global::System.Func<global::ElevenLabs.DeleteGroupSessionParams, TResult>? deleteGroupSession = null,
            global::System.Func<global::ElevenLabs.ListCalendarEventsParams, TResult>? listCalendarEvents = null,
            global::System.Func<global::ElevenLabs.UpdateCalendarEventParams, TResult>? updateCalendarEvent = null,
            global::System.Func<global::ElevenLabs.CancelCalendarEventParams, TResult>? cancelCalendarEvent = null,
            global::System.Func<global::ElevenLabs.RestoreCalendarEventParams, TResult>? restoreCalendarEvent = null,
            global::System.Func<global::ElevenLabs.DeleteCalendarEventParams, TResult>? deleteCalendarEvent = null,
            global::System.Func<global::ElevenLabs.ListCustomerFacingAgentsParams, TResult>? listCustomerFacingAgents = null,
            global::System.Func<global::ElevenLabs.GetAgentConfigParams, TResult>? getAgentConfig = null,
            global::System.Func<global::ElevenLabs.ListAgentRulesParams, TResult>? listAgentRules = null,
            global::System.Func<global::ElevenLabs.CreateAgentRuleParams, TResult>? createAgentRule = null,
            global::System.Func<global::ElevenLabs.UpdateAgentRuleParams, TResult>? updateAgentRule = null,
            global::System.Func<global::ElevenLabs.DeleteAgentRuleParams, TResult>? deleteAgentRule = null,
            global::System.Func<global::ElevenLabs.ListTransferRulesParams, TResult>? listTransferRules = null,
            global::System.Func<global::ElevenLabs.CreateTransferRuleParams, TResult>? createTransferRule = null,
            global::System.Func<global::ElevenLabs.UpdateTransferRuleParams, TResult>? updateTransferRule = null,
            global::System.Func<global::ElevenLabs.DeleteTransferRuleParams, TResult>? deleteTransferRule = null,
            global::System.Func<global::ElevenLabs.ListAgentProceduresParams, TResult>? listAgentProcedures = null,
            global::System.Func<global::ElevenLabs.ListAgentReferencesParams, TResult>? listAgentReferences = null,
            global::System.Func<global::ElevenLabs.GetConversationDetailsParams, TResult>? getConversationDetails = null,
            global::System.Func<global::ElevenLabs.CreateAgentProcedureParams, TResult>? createAgentProcedure = null,
            global::System.Func<global::ElevenLabs.UpdateAgentProcedureParams, TResult>? updateAgentProcedure = null,
            global::System.Func<global::ElevenLabs.DeleteAgentProcedureParams, TResult>? deleteAgentProcedure = null,
            global::System.Func<global::ElevenLabs.ListHolidaysParams, TResult>? listHolidays = null,
            global::System.Func<global::ElevenLabs.ListKnowledgeGapsParams, TResult>? listKnowledgeGaps = null,
            global::System.Func<global::ElevenLabs.AnswerKnowledgeGapParams, TResult>? answerKnowledgeGap = null,
            global::System.Func<global::ElevenLabs.ListNewActivityParams, TResult>? listNewActivity = null,
            global::System.Func<global::ElevenLabs.MarkActivityReadParams, TResult>? markActivityRead = null,
            global::System.Func<global::ElevenLabs.CreateHolidayParams, TResult>? createHoliday = null,
            global::System.Func<global::ElevenLabs.UpdateHolidayParams, TResult>? updateHoliday = null,
            global::System.Func<global::ElevenLabs.DeleteHolidayParams, TResult>? deleteHoliday = null,
            global::System.Func<global::ElevenLabs.GetScheduleParams, TResult>? getSchedule = null,
            global::System.Func<global::ElevenLabs.SubmitBusinessInfoParams, TResult>? submitBusinessInfo = null,
            global::System.Func<global::ElevenLabs.UpdateBusinessInfoParams, TResult>? updateBusinessInfo = null,
            global::System.Func<global::ElevenLabs.UpdateAgentConfigParams, TResult>? updateAgentConfig = null,
            global::System.Func<global::ElevenLabs.GetAnalyticsSummaryParams, TResult>? getAnalyticsSummary = null,
            global::System.Func<global::ElevenLabs.GetWorkspacePlanParams, TResult>? getWorkspacePlan = null,
            global::System.Func<global::ElevenLabs.GetBookingPageSettingsParams, TResult>? getBookingPageSettings = null,
            global::System.Func<global::ElevenLabs.UpdateBookingPageSettingsParams, TResult>? updateBookingPageSettings = null,
            global::System.Func<global::ElevenLabs.UpdateBookingPageAppearanceParams, TResult>? updateBookingPageAppearance = null,
            global::System.Func<global::ElevenLabs.GetBookingSlugStatusParams, TResult>? getBookingSlugStatus = null,
            global::System.Func<global::ElevenLabs.ConfirmChangeParams, TResult>? smbConfirmChange = null,
            global::System.Func<global::ElevenLabs.SetBookingSlugParams, TResult>? setBookingSlug = null,
            global::System.Func<global::ElevenLabs.ListClientInteractionsParams, TResult>? listClientInteractions = null,
            global::System.Func<global::ElevenLabs.CreateClientInteractionParams, TResult>? createClientInteraction = null,
            global::System.Func<global::ElevenLabs.DeleteClientInteractionParams, TResult>? deleteClientInteraction = null,
            global::System.Func<global::ElevenLabs.ListLocationsParams, TResult>? listLocations = null,
            global::System.Func<global::ElevenLabs.CreateLocationParams, TResult>? createLocation = null,
            global::System.Func<global::ElevenLabs.UpdateLocationParams, TResult>? updateLocation = null,
            global::System.Func<global::ElevenLabs.DeleteLocationParams, TResult>? deleteLocation = null,
            global::System.Func<global::ElevenLabs.LeaveMessageParams, TResult>? leaveMessage = null,
            global::System.Func<global::ElevenLabs.CreateServiceQuoteRequestParams, TResult>? createServiceQuoteRequest = null,
            global::System.Func<global::ElevenLabs.CreateProductQuoteRequestParams, TResult>? createProductQuoteRequest = null,
            global::System.Func<global::ElevenLabs.ReportKnowledgeGapParams, TResult>? reportKnowledgeGap = null,
            global::System.Func<global::ElevenLabs.OptInSmsReminderParams, TResult>? optInSmsReminder = null,
            global::System.Func<global::ElevenLabs.OptOutSmsReminderParams, TResult>? optOutSmsReminder = null,
            global::System.Func<global::ElevenLabs.TriggerUserVerificationParams, TResult>? triggerUserVerification = null,
            global::System.Func<global::ElevenLabs.ValidateUserVerificationCodeParams, TResult>? validateUserVerificationCode = null,
            global::System.Func<global::ElevenLabs.OwnerListStaffParams, TResult>? ownerListStaff = null,
            global::System.Func<global::ElevenLabs.OwnerListAssetsParams, TResult>? ownerListAssets = null,
            global::System.Func<global::ElevenLabs.OwnerListLocationsParams, TResult>? ownerListLocations = null,
            global::System.Func<global::ElevenLabs.OwnerListServicesParams, TResult>? ownerListServices = null,
            global::System.Func<global::ElevenLabs.OwnerListProductsParams, TResult>? ownerListProducts = null,
            global::System.Func<global::ElevenLabs.OwnerGetClientAppointmentsParams, TResult>? ownerGetClientAppointments = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SearchClients is { } __value0 && searchClients != null)
            {
                return searchClients(__value0);
            }
            else if (SendCustomEmail is { } __value1 && sendCustomEmail != null)
            {
                return sendCustomEmail(__value1);
            }
            else if (ListClients is { } __value2 && listClients != null)
            {
                return listClients(__value2);
            }
            else if (GetClientByPhone is { } __value3 && getClientByPhone != null)
            {
                return getClientByPhone(__value3);
            }
            else if (CreateClient is { } __value4 && createClient != null)
            {
                return createClient(__value4);
            }
            else if (UpdateClient is { } __value5 && updateClient != null)
            {
                return updateClient(__value5);
            }
            else if (DeleteClient is { } __value6 && deleteClient != null)
            {
                return deleteClient(__value6);
            }
            else if (ListStaff is { } __value7 && listStaff != null)
            {
                return listStaff(__value7);
            }
            else if (CreateStaff is { } __value8 && createStaff != null)
            {
                return createStaff(__value8);
            }
            else if (UpdateStaff is { } __value9 && updateStaff != null)
            {
                return updateStaff(__value9);
            }
            else if (DeleteStaff is { } __value10 && deleteStaff != null)
            {
                return deleteStaff(__value10);
            }
            else if (ListAssets is { } __value11 && listAssets != null)
            {
                return listAssets(__value11);
            }
            else if (CreateAsset is { } __value12 && createAsset != null)
            {
                return createAsset(__value12);
            }
            else if (UpdateAsset is { } __value13 && updateAsset != null)
            {
                return updateAsset(__value13);
            }
            else if (DeleteAsset is { } __value14 && deleteAsset != null)
            {
                return deleteAsset(__value14);
            }
            else if (ListServices is { } __value15 && listServices != null)
            {
                return listServices(__value15);
            }
            else if (CreateService is { } __value16 && createService != null)
            {
                return createService(__value16);
            }
            else if (UpdateService is { } __value17 && updateService != null)
            {
                return updateService(__value17);
            }
            else if (DeleteService is { } __value18 && deleteService != null)
            {
                return deleteService(__value18);
            }
            else if (ListProducts is { } __value19 && listProducts != null)
            {
                return listProducts(__value19);
            }
            else if (CreateProduct is { } __value20 && createProduct != null)
            {
                return createProduct(__value20);
            }
            else if (UpdateProduct is { } __value21 && updateProduct != null)
            {
                return updateProduct(__value21);
            }
            else if (DeleteProduct is { } __value22 && deleteProduct != null)
            {
                return deleteProduct(__value22);
            }
            else if (CheckServiceAvailability is { } __value23 && checkServiceAvailability != null)
            {
                return checkServiceAvailability(__value23);
            }
            else if (CreateClientAppointment is { } __value24 && createClientAppointment != null)
            {
                return createClientAppointment(__value24);
            }
            else if (GetClientAppointments is { } __value25 && getClientAppointments != null)
            {
                return getClientAppointments(__value25);
            }
            else if (GetAppointmentByConfirmationNumber is { } __value26 && getAppointmentByConfirmationNumber != null)
            {
                return getAppointmentByConfirmationNumber(__value26);
            }
            else if (CreateOrder is { } __value27 && createOrder != null)
            {
                return createOrder(__value27);
            }
            else if (GetOrderByConfirmationNumber is { } __value28 && getOrderByConfirmationNumber != null)
            {
                return getOrderByConfirmationNumber(__value28);
            }
            else if (GetClientOrders is { } __value29 && getClientOrders != null)
            {
                return getClientOrders(__value29);
            }
            else if (UpdateOrder is { } __value30 && updateOrder != null)
            {
                return updateOrder(__value30);
            }
            else if (CancelOrder is { } __value31 && cancelOrder != null)
            {
                return cancelOrder(__value31);
            }
            else if (ListGroupSessions is { } __value32 && listGroupSessions != null)
            {
                return listGroupSessions(__value32);
            }
            else if (ScheduleGroupSession is { } __value33 && scheduleGroupSession != null)
            {
                return scheduleGroupSession(__value33);
            }
            else if (RegisterForGroupSession is { } __value34 && registerForGroupSession != null)
            {
                return registerForGroupSession(__value34);
            }
            else if (CancelGroupSessionRegistration is { } __value35 && cancelGroupSessionRegistration != null)
            {
                return cancelGroupSessionRegistration(__value35);
            }
            else if (UpdateGroupSessionSeats is { } __value36 && updateGroupSessionSeats != null)
            {
                return updateGroupSessionSeats(__value36);
            }
            else if (CancelGroupSessionForAll is { } __value37 && cancelGroupSessionForAll != null)
            {
                return cancelGroupSessionForAll(__value37);
            }
            else if (DeleteGroupSession is { } __value38 && deleteGroupSession != null)
            {
                return deleteGroupSession(__value38);
            }
            else if (ListCalendarEvents is { } __value39 && listCalendarEvents != null)
            {
                return listCalendarEvents(__value39);
            }
            else if (UpdateCalendarEvent is { } __value40 && updateCalendarEvent != null)
            {
                return updateCalendarEvent(__value40);
            }
            else if (CancelCalendarEvent is { } __value41 && cancelCalendarEvent != null)
            {
                return cancelCalendarEvent(__value41);
            }
            else if (RestoreCalendarEvent is { } __value42 && restoreCalendarEvent != null)
            {
                return restoreCalendarEvent(__value42);
            }
            else if (DeleteCalendarEvent is { } __value43 && deleteCalendarEvent != null)
            {
                return deleteCalendarEvent(__value43);
            }
            else if (ListCustomerFacingAgents is { } __value44 && listCustomerFacingAgents != null)
            {
                return listCustomerFacingAgents(__value44);
            }
            else if (GetAgentConfig is { } __value45 && getAgentConfig != null)
            {
                return getAgentConfig(__value45);
            }
            else if (ListAgentRules is { } __value46 && listAgentRules != null)
            {
                return listAgentRules(__value46);
            }
            else if (CreateAgentRule is { } __value47 && createAgentRule != null)
            {
                return createAgentRule(__value47);
            }
            else if (UpdateAgentRule is { } __value48 && updateAgentRule != null)
            {
                return updateAgentRule(__value48);
            }
            else if (DeleteAgentRule is { } __value49 && deleteAgentRule != null)
            {
                return deleteAgentRule(__value49);
            }
            else if (ListTransferRules is { } __value50 && listTransferRules != null)
            {
                return listTransferRules(__value50);
            }
            else if (CreateTransferRule is { } __value51 && createTransferRule != null)
            {
                return createTransferRule(__value51);
            }
            else if (UpdateTransferRule is { } __value52 && updateTransferRule != null)
            {
                return updateTransferRule(__value52);
            }
            else if (DeleteTransferRule is { } __value53 && deleteTransferRule != null)
            {
                return deleteTransferRule(__value53);
            }
            else if (ListAgentProcedures is { } __value54 && listAgentProcedures != null)
            {
                return listAgentProcedures(__value54);
            }
            else if (ListAgentReferences is { } __value55 && listAgentReferences != null)
            {
                return listAgentReferences(__value55);
            }
            else if (GetConversationDetails is { } __value56 && getConversationDetails != null)
            {
                return getConversationDetails(__value56);
            }
            else if (CreateAgentProcedure is { } __value57 && createAgentProcedure != null)
            {
                return createAgentProcedure(__value57);
            }
            else if (UpdateAgentProcedure is { } __value58 && updateAgentProcedure != null)
            {
                return updateAgentProcedure(__value58);
            }
            else if (DeleteAgentProcedure is { } __value59 && deleteAgentProcedure != null)
            {
                return deleteAgentProcedure(__value59);
            }
            else if (ListHolidays is { } __value60 && listHolidays != null)
            {
                return listHolidays(__value60);
            }
            else if (ListKnowledgeGaps is { } __value61 && listKnowledgeGaps != null)
            {
                return listKnowledgeGaps(__value61);
            }
            else if (AnswerKnowledgeGap is { } __value62 && answerKnowledgeGap != null)
            {
                return answerKnowledgeGap(__value62);
            }
            else if (ListNewActivity is { } __value63 && listNewActivity != null)
            {
                return listNewActivity(__value63);
            }
            else if (MarkActivityRead is { } __value64 && markActivityRead != null)
            {
                return markActivityRead(__value64);
            }
            else if (CreateHoliday is { } __value65 && createHoliday != null)
            {
                return createHoliday(__value65);
            }
            else if (UpdateHoliday is { } __value66 && updateHoliday != null)
            {
                return updateHoliday(__value66);
            }
            else if (DeleteHoliday is { } __value67 && deleteHoliday != null)
            {
                return deleteHoliday(__value67);
            }
            else if (GetSchedule is { } __value68 && getSchedule != null)
            {
                return getSchedule(__value68);
            }
            else if (SubmitBusinessInfo is { } __value69 && submitBusinessInfo != null)
            {
                return submitBusinessInfo(__value69);
            }
            else if (UpdateBusinessInfo is { } __value70 && updateBusinessInfo != null)
            {
                return updateBusinessInfo(__value70);
            }
            else if (UpdateAgentConfig is { } __value71 && updateAgentConfig != null)
            {
                return updateAgentConfig(__value71);
            }
            else if (GetAnalyticsSummary is { } __value72 && getAnalyticsSummary != null)
            {
                return getAnalyticsSummary(__value72);
            }
            else if (GetWorkspacePlan is { } __value73 && getWorkspacePlan != null)
            {
                return getWorkspacePlan(__value73);
            }
            else if (GetBookingPageSettings is { } __value74 && getBookingPageSettings != null)
            {
                return getBookingPageSettings(__value74);
            }
            else if (UpdateBookingPageSettings is { } __value75 && updateBookingPageSettings != null)
            {
                return updateBookingPageSettings(__value75);
            }
            else if (UpdateBookingPageAppearance is { } __value76 && updateBookingPageAppearance != null)
            {
                return updateBookingPageAppearance(__value76);
            }
            else if (GetBookingSlugStatus is { } __value77 && getBookingSlugStatus != null)
            {
                return getBookingSlugStatus(__value77);
            }
            else if (SmbConfirmChange is { } __value78 && smbConfirmChange != null)
            {
                return smbConfirmChange(__value78);
            }
            else if (SetBookingSlug is { } __value79 && setBookingSlug != null)
            {
                return setBookingSlug(__value79);
            }
            else if (ListClientInteractions is { } __value80 && listClientInteractions != null)
            {
                return listClientInteractions(__value80);
            }
            else if (CreateClientInteraction is { } __value81 && createClientInteraction != null)
            {
                return createClientInteraction(__value81);
            }
            else if (DeleteClientInteraction is { } __value82 && deleteClientInteraction != null)
            {
                return deleteClientInteraction(__value82);
            }
            else if (ListLocations is { } __value83 && listLocations != null)
            {
                return listLocations(__value83);
            }
            else if (CreateLocation is { } __value84 && createLocation != null)
            {
                return createLocation(__value84);
            }
            else if (UpdateLocation is { } __value85 && updateLocation != null)
            {
                return updateLocation(__value85);
            }
            else if (DeleteLocation is { } __value86 && deleteLocation != null)
            {
                return deleteLocation(__value86);
            }
            else if (LeaveMessage is { } __value87 && leaveMessage != null)
            {
                return leaveMessage(__value87);
            }
            else if (CreateServiceQuoteRequest is { } __value88 && createServiceQuoteRequest != null)
            {
                return createServiceQuoteRequest(__value88);
            }
            else if (CreateProductQuoteRequest is { } __value89 && createProductQuoteRequest != null)
            {
                return createProductQuoteRequest(__value89);
            }
            else if (ReportKnowledgeGap is { } __value90 && reportKnowledgeGap != null)
            {
                return reportKnowledgeGap(__value90);
            }
            else if (OptInSmsReminder is { } __value91 && optInSmsReminder != null)
            {
                return optInSmsReminder(__value91);
            }
            else if (OptOutSmsReminder is { } __value92 && optOutSmsReminder != null)
            {
                return optOutSmsReminder(__value92);
            }
            else if (TriggerUserVerification is { } __value93 && triggerUserVerification != null)
            {
                return triggerUserVerification(__value93);
            }
            else if (ValidateUserVerificationCode is { } __value94 && validateUserVerificationCode != null)
            {
                return validateUserVerificationCode(__value94);
            }
            else if (OwnerListStaff is { } __value95 && ownerListStaff != null)
            {
                return ownerListStaff(__value95);
            }
            else if (OwnerListAssets is { } __value96 && ownerListAssets != null)
            {
                return ownerListAssets(__value96);
            }
            else if (OwnerListLocations is { } __value97 && ownerListLocations != null)
            {
                return ownerListLocations(__value97);
            }
            else if (OwnerListServices is { } __value98 && ownerListServices != null)
            {
                return ownerListServices(__value98);
            }
            else if (OwnerListProducts is { } __value99 && ownerListProducts != null)
            {
                return ownerListProducts(__value99);
            }
            else if (OwnerGetClientAppointments is { } __value100 && ownerGetClientAppointments != null)
            {
                return ownerGetClientAppointments(__value100);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.SearchClientsParams>? searchClients = null,

            global::System.Action<global::ElevenLabs.SendCustomEmailParams>? sendCustomEmail = null,

            global::System.Action<global::ElevenLabs.ListClientsParams>? listClients = null,

            global::System.Action<global::ElevenLabs.GetClientByPhoneParams>? getClientByPhone = null,

            global::System.Action<global::ElevenLabs.CreateClientParams>? createClient = null,

            global::System.Action<global::ElevenLabs.UpdateClientParams>? updateClient = null,

            global::System.Action<global::ElevenLabs.DeleteClientParams>? deleteClient = null,

            global::System.Action<global::ElevenLabs.ListStaffParams>? listStaff = null,

            global::System.Action<global::ElevenLabs.CreateStaffParams>? createStaff = null,

            global::System.Action<global::ElevenLabs.UpdateStaffParams>? updateStaff = null,

            global::System.Action<global::ElevenLabs.DeleteStaffParams>? deleteStaff = null,

            global::System.Action<global::ElevenLabs.ListAssetsParams>? listAssets = null,

            global::System.Action<global::ElevenLabs.CreateAssetParams>? createAsset = null,

            global::System.Action<global::ElevenLabs.UpdateAssetParams>? updateAsset = null,

            global::System.Action<global::ElevenLabs.DeleteAssetParams>? deleteAsset = null,

            global::System.Action<global::ElevenLabs.ListServicesParams>? listServices = null,

            global::System.Action<global::ElevenLabs.CreateServiceParams>? createService = null,

            global::System.Action<global::ElevenLabs.UpdateServiceParams>? updateService = null,

            global::System.Action<global::ElevenLabs.DeleteServiceParams>? deleteService = null,

            global::System.Action<global::ElevenLabs.ListProductsParams>? listProducts = null,

            global::System.Action<global::ElevenLabs.CreateProductParams>? createProduct = null,

            global::System.Action<global::ElevenLabs.UpdateProductParams>? updateProduct = null,

            global::System.Action<global::ElevenLabs.DeleteProductParams>? deleteProduct = null,

            global::System.Action<global::ElevenLabs.CheckServiceAvailabilityParams>? checkServiceAvailability = null,

            global::System.Action<global::ElevenLabs.CreateClientAppointmentParams>? createClientAppointment = null,

            global::System.Action<global::ElevenLabs.GetClientAppointmentsParams>? getClientAppointments = null,

            global::System.Action<global::ElevenLabs.GetAppointmentByConfirmationNumberParams>? getAppointmentByConfirmationNumber = null,

            global::System.Action<global::ElevenLabs.CreateOrderParams>? createOrder = null,

            global::System.Action<global::ElevenLabs.GetOrderByConfirmationNumberParams>? getOrderByConfirmationNumber = null,

            global::System.Action<global::ElevenLabs.GetClientOrdersParams>? getClientOrders = null,

            global::System.Action<global::ElevenLabs.UpdateOrderParams>? updateOrder = null,

            global::System.Action<global::ElevenLabs.CancelOrderParams>? cancelOrder = null,

            global::System.Action<global::ElevenLabs.ListGroupSessionsParams>? listGroupSessions = null,

            global::System.Action<global::ElevenLabs.ScheduleGroupSessionParams>? scheduleGroupSession = null,

            global::System.Action<global::ElevenLabs.RegisterForGroupSessionParams>? registerForGroupSession = null,

            global::System.Action<global::ElevenLabs.CancelGroupSessionRegistrationParams>? cancelGroupSessionRegistration = null,

            global::System.Action<global::ElevenLabs.UpdateGroupSessionSeatsParams>? updateGroupSessionSeats = null,

            global::System.Action<global::ElevenLabs.CancelGroupSessionForAllParams>? cancelGroupSessionForAll = null,

            global::System.Action<global::ElevenLabs.DeleteGroupSessionParams>? deleteGroupSession = null,

            global::System.Action<global::ElevenLabs.ListCalendarEventsParams>? listCalendarEvents = null,

            global::System.Action<global::ElevenLabs.UpdateCalendarEventParams>? updateCalendarEvent = null,

            global::System.Action<global::ElevenLabs.CancelCalendarEventParams>? cancelCalendarEvent = null,

            global::System.Action<global::ElevenLabs.RestoreCalendarEventParams>? restoreCalendarEvent = null,

            global::System.Action<global::ElevenLabs.DeleteCalendarEventParams>? deleteCalendarEvent = null,

            global::System.Action<global::ElevenLabs.ListCustomerFacingAgentsParams>? listCustomerFacingAgents = null,

            global::System.Action<global::ElevenLabs.GetAgentConfigParams>? getAgentConfig = null,

            global::System.Action<global::ElevenLabs.ListAgentRulesParams>? listAgentRules = null,

            global::System.Action<global::ElevenLabs.CreateAgentRuleParams>? createAgentRule = null,

            global::System.Action<global::ElevenLabs.UpdateAgentRuleParams>? updateAgentRule = null,

            global::System.Action<global::ElevenLabs.DeleteAgentRuleParams>? deleteAgentRule = null,

            global::System.Action<global::ElevenLabs.ListTransferRulesParams>? listTransferRules = null,

            global::System.Action<global::ElevenLabs.CreateTransferRuleParams>? createTransferRule = null,

            global::System.Action<global::ElevenLabs.UpdateTransferRuleParams>? updateTransferRule = null,

            global::System.Action<global::ElevenLabs.DeleteTransferRuleParams>? deleteTransferRule = null,

            global::System.Action<global::ElevenLabs.ListAgentProceduresParams>? listAgentProcedures = null,

            global::System.Action<global::ElevenLabs.ListAgentReferencesParams>? listAgentReferences = null,

            global::System.Action<global::ElevenLabs.GetConversationDetailsParams>? getConversationDetails = null,

            global::System.Action<global::ElevenLabs.CreateAgentProcedureParams>? createAgentProcedure = null,

            global::System.Action<global::ElevenLabs.UpdateAgentProcedureParams>? updateAgentProcedure = null,

            global::System.Action<global::ElevenLabs.DeleteAgentProcedureParams>? deleteAgentProcedure = null,

            global::System.Action<global::ElevenLabs.ListHolidaysParams>? listHolidays = null,

            global::System.Action<global::ElevenLabs.ListKnowledgeGapsParams>? listKnowledgeGaps = null,

            global::System.Action<global::ElevenLabs.AnswerKnowledgeGapParams>? answerKnowledgeGap = null,

            global::System.Action<global::ElevenLabs.ListNewActivityParams>? listNewActivity = null,

            global::System.Action<global::ElevenLabs.MarkActivityReadParams>? markActivityRead = null,

            global::System.Action<global::ElevenLabs.CreateHolidayParams>? createHoliday = null,

            global::System.Action<global::ElevenLabs.UpdateHolidayParams>? updateHoliday = null,

            global::System.Action<global::ElevenLabs.DeleteHolidayParams>? deleteHoliday = null,

            global::System.Action<global::ElevenLabs.GetScheduleParams>? getSchedule = null,

            global::System.Action<global::ElevenLabs.SubmitBusinessInfoParams>? submitBusinessInfo = null,

            global::System.Action<global::ElevenLabs.UpdateBusinessInfoParams>? updateBusinessInfo = null,

            global::System.Action<global::ElevenLabs.UpdateAgentConfigParams>? updateAgentConfig = null,

            global::System.Action<global::ElevenLabs.GetAnalyticsSummaryParams>? getAnalyticsSummary = null,

            global::System.Action<global::ElevenLabs.GetWorkspacePlanParams>? getWorkspacePlan = null,

            global::System.Action<global::ElevenLabs.GetBookingPageSettingsParams>? getBookingPageSettings = null,

            global::System.Action<global::ElevenLabs.UpdateBookingPageSettingsParams>? updateBookingPageSettings = null,

            global::System.Action<global::ElevenLabs.UpdateBookingPageAppearanceParams>? updateBookingPageAppearance = null,

            global::System.Action<global::ElevenLabs.GetBookingSlugStatusParams>? getBookingSlugStatus = null,

            global::System.Action<global::ElevenLabs.ConfirmChangeParams>? smbConfirmChange = null,

            global::System.Action<global::ElevenLabs.SetBookingSlugParams>? setBookingSlug = null,

            global::System.Action<global::ElevenLabs.ListClientInteractionsParams>? listClientInteractions = null,

            global::System.Action<global::ElevenLabs.CreateClientInteractionParams>? createClientInteraction = null,

            global::System.Action<global::ElevenLabs.DeleteClientInteractionParams>? deleteClientInteraction = null,

            global::System.Action<global::ElevenLabs.ListLocationsParams>? listLocations = null,

            global::System.Action<global::ElevenLabs.CreateLocationParams>? createLocation = null,

            global::System.Action<global::ElevenLabs.UpdateLocationParams>? updateLocation = null,

            global::System.Action<global::ElevenLabs.DeleteLocationParams>? deleteLocation = null,

            global::System.Action<global::ElevenLabs.LeaveMessageParams>? leaveMessage = null,

            global::System.Action<global::ElevenLabs.CreateServiceQuoteRequestParams>? createServiceQuoteRequest = null,

            global::System.Action<global::ElevenLabs.CreateProductQuoteRequestParams>? createProductQuoteRequest = null,

            global::System.Action<global::ElevenLabs.ReportKnowledgeGapParams>? reportKnowledgeGap = null,

            global::System.Action<global::ElevenLabs.OptInSmsReminderParams>? optInSmsReminder = null,

            global::System.Action<global::ElevenLabs.OptOutSmsReminderParams>? optOutSmsReminder = null,

            global::System.Action<global::ElevenLabs.TriggerUserVerificationParams>? triggerUserVerification = null,

            global::System.Action<global::ElevenLabs.ValidateUserVerificationCodeParams>? validateUserVerificationCode = null,

            global::System.Action<global::ElevenLabs.OwnerListStaffParams>? ownerListStaff = null,

            global::System.Action<global::ElevenLabs.OwnerListAssetsParams>? ownerListAssets = null,

            global::System.Action<global::ElevenLabs.OwnerListLocationsParams>? ownerListLocations = null,

            global::System.Action<global::ElevenLabs.OwnerListServicesParams>? ownerListServices = null,

            global::System.Action<global::ElevenLabs.OwnerListProductsParams>? ownerListProducts = null,

            global::System.Action<global::ElevenLabs.OwnerGetClientAppointmentsParams>? ownerGetClientAppointments = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SearchClients is { } __value0)
            {
                searchClients?.Invoke(__value0);
            }
            else if (SendCustomEmail is { } __value1)
            {
                sendCustomEmail?.Invoke(__value1);
            }
            else if (ListClients is { } __value2)
            {
                listClients?.Invoke(__value2);
            }
            else if (GetClientByPhone is { } __value3)
            {
                getClientByPhone?.Invoke(__value3);
            }
            else if (CreateClient is { } __value4)
            {
                createClient?.Invoke(__value4);
            }
            else if (UpdateClient is { } __value5)
            {
                updateClient?.Invoke(__value5);
            }
            else if (DeleteClient is { } __value6)
            {
                deleteClient?.Invoke(__value6);
            }
            else if (ListStaff is { } __value7)
            {
                listStaff?.Invoke(__value7);
            }
            else if (CreateStaff is { } __value8)
            {
                createStaff?.Invoke(__value8);
            }
            else if (UpdateStaff is { } __value9)
            {
                updateStaff?.Invoke(__value9);
            }
            else if (DeleteStaff is { } __value10)
            {
                deleteStaff?.Invoke(__value10);
            }
            else if (ListAssets is { } __value11)
            {
                listAssets?.Invoke(__value11);
            }
            else if (CreateAsset is { } __value12)
            {
                createAsset?.Invoke(__value12);
            }
            else if (UpdateAsset is { } __value13)
            {
                updateAsset?.Invoke(__value13);
            }
            else if (DeleteAsset is { } __value14)
            {
                deleteAsset?.Invoke(__value14);
            }
            else if (ListServices is { } __value15)
            {
                listServices?.Invoke(__value15);
            }
            else if (CreateService is { } __value16)
            {
                createService?.Invoke(__value16);
            }
            else if (UpdateService is { } __value17)
            {
                updateService?.Invoke(__value17);
            }
            else if (DeleteService is { } __value18)
            {
                deleteService?.Invoke(__value18);
            }
            else if (ListProducts is { } __value19)
            {
                listProducts?.Invoke(__value19);
            }
            else if (CreateProduct is { } __value20)
            {
                createProduct?.Invoke(__value20);
            }
            else if (UpdateProduct is { } __value21)
            {
                updateProduct?.Invoke(__value21);
            }
            else if (DeleteProduct is { } __value22)
            {
                deleteProduct?.Invoke(__value22);
            }
            else if (CheckServiceAvailability is { } __value23)
            {
                checkServiceAvailability?.Invoke(__value23);
            }
            else if (CreateClientAppointment is { } __value24)
            {
                createClientAppointment?.Invoke(__value24);
            }
            else if (GetClientAppointments is { } __value25)
            {
                getClientAppointments?.Invoke(__value25);
            }
            else if (GetAppointmentByConfirmationNumber is { } __value26)
            {
                getAppointmentByConfirmationNumber?.Invoke(__value26);
            }
            else if (CreateOrder is { } __value27)
            {
                createOrder?.Invoke(__value27);
            }
            else if (GetOrderByConfirmationNumber is { } __value28)
            {
                getOrderByConfirmationNumber?.Invoke(__value28);
            }
            else if (GetClientOrders is { } __value29)
            {
                getClientOrders?.Invoke(__value29);
            }
            else if (UpdateOrder is { } __value30)
            {
                updateOrder?.Invoke(__value30);
            }
            else if (CancelOrder is { } __value31)
            {
                cancelOrder?.Invoke(__value31);
            }
            else if (ListGroupSessions is { } __value32)
            {
                listGroupSessions?.Invoke(__value32);
            }
            else if (ScheduleGroupSession is { } __value33)
            {
                scheduleGroupSession?.Invoke(__value33);
            }
            else if (RegisterForGroupSession is { } __value34)
            {
                registerForGroupSession?.Invoke(__value34);
            }
            else if (CancelGroupSessionRegistration is { } __value35)
            {
                cancelGroupSessionRegistration?.Invoke(__value35);
            }
            else if (UpdateGroupSessionSeats is { } __value36)
            {
                updateGroupSessionSeats?.Invoke(__value36);
            }
            else if (CancelGroupSessionForAll is { } __value37)
            {
                cancelGroupSessionForAll?.Invoke(__value37);
            }
            else if (DeleteGroupSession is { } __value38)
            {
                deleteGroupSession?.Invoke(__value38);
            }
            else if (ListCalendarEvents is { } __value39)
            {
                listCalendarEvents?.Invoke(__value39);
            }
            else if (UpdateCalendarEvent is { } __value40)
            {
                updateCalendarEvent?.Invoke(__value40);
            }
            else if (CancelCalendarEvent is { } __value41)
            {
                cancelCalendarEvent?.Invoke(__value41);
            }
            else if (RestoreCalendarEvent is { } __value42)
            {
                restoreCalendarEvent?.Invoke(__value42);
            }
            else if (DeleteCalendarEvent is { } __value43)
            {
                deleteCalendarEvent?.Invoke(__value43);
            }
            else if (ListCustomerFacingAgents is { } __value44)
            {
                listCustomerFacingAgents?.Invoke(__value44);
            }
            else if (GetAgentConfig is { } __value45)
            {
                getAgentConfig?.Invoke(__value45);
            }
            else if (ListAgentRules is { } __value46)
            {
                listAgentRules?.Invoke(__value46);
            }
            else if (CreateAgentRule is { } __value47)
            {
                createAgentRule?.Invoke(__value47);
            }
            else if (UpdateAgentRule is { } __value48)
            {
                updateAgentRule?.Invoke(__value48);
            }
            else if (DeleteAgentRule is { } __value49)
            {
                deleteAgentRule?.Invoke(__value49);
            }
            else if (ListTransferRules is { } __value50)
            {
                listTransferRules?.Invoke(__value50);
            }
            else if (CreateTransferRule is { } __value51)
            {
                createTransferRule?.Invoke(__value51);
            }
            else if (UpdateTransferRule is { } __value52)
            {
                updateTransferRule?.Invoke(__value52);
            }
            else if (DeleteTransferRule is { } __value53)
            {
                deleteTransferRule?.Invoke(__value53);
            }
            else if (ListAgentProcedures is { } __value54)
            {
                listAgentProcedures?.Invoke(__value54);
            }
            else if (ListAgentReferences is { } __value55)
            {
                listAgentReferences?.Invoke(__value55);
            }
            else if (GetConversationDetails is { } __value56)
            {
                getConversationDetails?.Invoke(__value56);
            }
            else if (CreateAgentProcedure is { } __value57)
            {
                createAgentProcedure?.Invoke(__value57);
            }
            else if (UpdateAgentProcedure is { } __value58)
            {
                updateAgentProcedure?.Invoke(__value58);
            }
            else if (DeleteAgentProcedure is { } __value59)
            {
                deleteAgentProcedure?.Invoke(__value59);
            }
            else if (ListHolidays is { } __value60)
            {
                listHolidays?.Invoke(__value60);
            }
            else if (ListKnowledgeGaps is { } __value61)
            {
                listKnowledgeGaps?.Invoke(__value61);
            }
            else if (AnswerKnowledgeGap is { } __value62)
            {
                answerKnowledgeGap?.Invoke(__value62);
            }
            else if (ListNewActivity is { } __value63)
            {
                listNewActivity?.Invoke(__value63);
            }
            else if (MarkActivityRead is { } __value64)
            {
                markActivityRead?.Invoke(__value64);
            }
            else if (CreateHoliday is { } __value65)
            {
                createHoliday?.Invoke(__value65);
            }
            else if (UpdateHoliday is { } __value66)
            {
                updateHoliday?.Invoke(__value66);
            }
            else if (DeleteHoliday is { } __value67)
            {
                deleteHoliday?.Invoke(__value67);
            }
            else if (GetSchedule is { } __value68)
            {
                getSchedule?.Invoke(__value68);
            }
            else if (SubmitBusinessInfo is { } __value69)
            {
                submitBusinessInfo?.Invoke(__value69);
            }
            else if (UpdateBusinessInfo is { } __value70)
            {
                updateBusinessInfo?.Invoke(__value70);
            }
            else if (UpdateAgentConfig is { } __value71)
            {
                updateAgentConfig?.Invoke(__value71);
            }
            else if (GetAnalyticsSummary is { } __value72)
            {
                getAnalyticsSummary?.Invoke(__value72);
            }
            else if (GetWorkspacePlan is { } __value73)
            {
                getWorkspacePlan?.Invoke(__value73);
            }
            else if (GetBookingPageSettings is { } __value74)
            {
                getBookingPageSettings?.Invoke(__value74);
            }
            else if (UpdateBookingPageSettings is { } __value75)
            {
                updateBookingPageSettings?.Invoke(__value75);
            }
            else if (UpdateBookingPageAppearance is { } __value76)
            {
                updateBookingPageAppearance?.Invoke(__value76);
            }
            else if (GetBookingSlugStatus is { } __value77)
            {
                getBookingSlugStatus?.Invoke(__value77);
            }
            else if (SmbConfirmChange is { } __value78)
            {
                smbConfirmChange?.Invoke(__value78);
            }
            else if (SetBookingSlug is { } __value79)
            {
                setBookingSlug?.Invoke(__value79);
            }
            else if (ListClientInteractions is { } __value80)
            {
                listClientInteractions?.Invoke(__value80);
            }
            else if (CreateClientInteraction is { } __value81)
            {
                createClientInteraction?.Invoke(__value81);
            }
            else if (DeleteClientInteraction is { } __value82)
            {
                deleteClientInteraction?.Invoke(__value82);
            }
            else if (ListLocations is { } __value83)
            {
                listLocations?.Invoke(__value83);
            }
            else if (CreateLocation is { } __value84)
            {
                createLocation?.Invoke(__value84);
            }
            else if (UpdateLocation is { } __value85)
            {
                updateLocation?.Invoke(__value85);
            }
            else if (DeleteLocation is { } __value86)
            {
                deleteLocation?.Invoke(__value86);
            }
            else if (LeaveMessage is { } __value87)
            {
                leaveMessage?.Invoke(__value87);
            }
            else if (CreateServiceQuoteRequest is { } __value88)
            {
                createServiceQuoteRequest?.Invoke(__value88);
            }
            else if (CreateProductQuoteRequest is { } __value89)
            {
                createProductQuoteRequest?.Invoke(__value89);
            }
            else if (ReportKnowledgeGap is { } __value90)
            {
                reportKnowledgeGap?.Invoke(__value90);
            }
            else if (OptInSmsReminder is { } __value91)
            {
                optInSmsReminder?.Invoke(__value91);
            }
            else if (OptOutSmsReminder is { } __value92)
            {
                optOutSmsReminder?.Invoke(__value92);
            }
            else if (TriggerUserVerification is { } __value93)
            {
                triggerUserVerification?.Invoke(__value93);
            }
            else if (ValidateUserVerificationCode is { } __value94)
            {
                validateUserVerificationCode?.Invoke(__value94);
            }
            else if (OwnerListStaff is { } __value95)
            {
                ownerListStaff?.Invoke(__value95);
            }
            else if (OwnerListAssets is { } __value96)
            {
                ownerListAssets?.Invoke(__value96);
            }
            else if (OwnerListLocations is { } __value97)
            {
                ownerListLocations?.Invoke(__value97);
            }
            else if (OwnerListServices is { } __value98)
            {
                ownerListServices?.Invoke(__value98);
            }
            else if (OwnerListProducts is { } __value99)
            {
                ownerListProducts?.Invoke(__value99);
            }
            else if (OwnerGetClientAppointments is { } __value100)
            {
                ownerGetClientAppointments?.Invoke(__value100);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.SearchClientsParams>? searchClients = null,
            global::System.Action<global::ElevenLabs.SendCustomEmailParams>? sendCustomEmail = null,
            global::System.Action<global::ElevenLabs.ListClientsParams>? listClients = null,
            global::System.Action<global::ElevenLabs.GetClientByPhoneParams>? getClientByPhone = null,
            global::System.Action<global::ElevenLabs.CreateClientParams>? createClient = null,
            global::System.Action<global::ElevenLabs.UpdateClientParams>? updateClient = null,
            global::System.Action<global::ElevenLabs.DeleteClientParams>? deleteClient = null,
            global::System.Action<global::ElevenLabs.ListStaffParams>? listStaff = null,
            global::System.Action<global::ElevenLabs.CreateStaffParams>? createStaff = null,
            global::System.Action<global::ElevenLabs.UpdateStaffParams>? updateStaff = null,
            global::System.Action<global::ElevenLabs.DeleteStaffParams>? deleteStaff = null,
            global::System.Action<global::ElevenLabs.ListAssetsParams>? listAssets = null,
            global::System.Action<global::ElevenLabs.CreateAssetParams>? createAsset = null,
            global::System.Action<global::ElevenLabs.UpdateAssetParams>? updateAsset = null,
            global::System.Action<global::ElevenLabs.DeleteAssetParams>? deleteAsset = null,
            global::System.Action<global::ElevenLabs.ListServicesParams>? listServices = null,
            global::System.Action<global::ElevenLabs.CreateServiceParams>? createService = null,
            global::System.Action<global::ElevenLabs.UpdateServiceParams>? updateService = null,
            global::System.Action<global::ElevenLabs.DeleteServiceParams>? deleteService = null,
            global::System.Action<global::ElevenLabs.ListProductsParams>? listProducts = null,
            global::System.Action<global::ElevenLabs.CreateProductParams>? createProduct = null,
            global::System.Action<global::ElevenLabs.UpdateProductParams>? updateProduct = null,
            global::System.Action<global::ElevenLabs.DeleteProductParams>? deleteProduct = null,
            global::System.Action<global::ElevenLabs.CheckServiceAvailabilityParams>? checkServiceAvailability = null,
            global::System.Action<global::ElevenLabs.CreateClientAppointmentParams>? createClientAppointment = null,
            global::System.Action<global::ElevenLabs.GetClientAppointmentsParams>? getClientAppointments = null,
            global::System.Action<global::ElevenLabs.GetAppointmentByConfirmationNumberParams>? getAppointmentByConfirmationNumber = null,
            global::System.Action<global::ElevenLabs.CreateOrderParams>? createOrder = null,
            global::System.Action<global::ElevenLabs.GetOrderByConfirmationNumberParams>? getOrderByConfirmationNumber = null,
            global::System.Action<global::ElevenLabs.GetClientOrdersParams>? getClientOrders = null,
            global::System.Action<global::ElevenLabs.UpdateOrderParams>? updateOrder = null,
            global::System.Action<global::ElevenLabs.CancelOrderParams>? cancelOrder = null,
            global::System.Action<global::ElevenLabs.ListGroupSessionsParams>? listGroupSessions = null,
            global::System.Action<global::ElevenLabs.ScheduleGroupSessionParams>? scheduleGroupSession = null,
            global::System.Action<global::ElevenLabs.RegisterForGroupSessionParams>? registerForGroupSession = null,
            global::System.Action<global::ElevenLabs.CancelGroupSessionRegistrationParams>? cancelGroupSessionRegistration = null,
            global::System.Action<global::ElevenLabs.UpdateGroupSessionSeatsParams>? updateGroupSessionSeats = null,
            global::System.Action<global::ElevenLabs.CancelGroupSessionForAllParams>? cancelGroupSessionForAll = null,
            global::System.Action<global::ElevenLabs.DeleteGroupSessionParams>? deleteGroupSession = null,
            global::System.Action<global::ElevenLabs.ListCalendarEventsParams>? listCalendarEvents = null,
            global::System.Action<global::ElevenLabs.UpdateCalendarEventParams>? updateCalendarEvent = null,
            global::System.Action<global::ElevenLabs.CancelCalendarEventParams>? cancelCalendarEvent = null,
            global::System.Action<global::ElevenLabs.RestoreCalendarEventParams>? restoreCalendarEvent = null,
            global::System.Action<global::ElevenLabs.DeleteCalendarEventParams>? deleteCalendarEvent = null,
            global::System.Action<global::ElevenLabs.ListCustomerFacingAgentsParams>? listCustomerFacingAgents = null,
            global::System.Action<global::ElevenLabs.GetAgentConfigParams>? getAgentConfig = null,
            global::System.Action<global::ElevenLabs.ListAgentRulesParams>? listAgentRules = null,
            global::System.Action<global::ElevenLabs.CreateAgentRuleParams>? createAgentRule = null,
            global::System.Action<global::ElevenLabs.UpdateAgentRuleParams>? updateAgentRule = null,
            global::System.Action<global::ElevenLabs.DeleteAgentRuleParams>? deleteAgentRule = null,
            global::System.Action<global::ElevenLabs.ListTransferRulesParams>? listTransferRules = null,
            global::System.Action<global::ElevenLabs.CreateTransferRuleParams>? createTransferRule = null,
            global::System.Action<global::ElevenLabs.UpdateTransferRuleParams>? updateTransferRule = null,
            global::System.Action<global::ElevenLabs.DeleteTransferRuleParams>? deleteTransferRule = null,
            global::System.Action<global::ElevenLabs.ListAgentProceduresParams>? listAgentProcedures = null,
            global::System.Action<global::ElevenLabs.ListAgentReferencesParams>? listAgentReferences = null,
            global::System.Action<global::ElevenLabs.GetConversationDetailsParams>? getConversationDetails = null,
            global::System.Action<global::ElevenLabs.CreateAgentProcedureParams>? createAgentProcedure = null,
            global::System.Action<global::ElevenLabs.UpdateAgentProcedureParams>? updateAgentProcedure = null,
            global::System.Action<global::ElevenLabs.DeleteAgentProcedureParams>? deleteAgentProcedure = null,
            global::System.Action<global::ElevenLabs.ListHolidaysParams>? listHolidays = null,
            global::System.Action<global::ElevenLabs.ListKnowledgeGapsParams>? listKnowledgeGaps = null,
            global::System.Action<global::ElevenLabs.AnswerKnowledgeGapParams>? answerKnowledgeGap = null,
            global::System.Action<global::ElevenLabs.ListNewActivityParams>? listNewActivity = null,
            global::System.Action<global::ElevenLabs.MarkActivityReadParams>? markActivityRead = null,
            global::System.Action<global::ElevenLabs.CreateHolidayParams>? createHoliday = null,
            global::System.Action<global::ElevenLabs.UpdateHolidayParams>? updateHoliday = null,
            global::System.Action<global::ElevenLabs.DeleteHolidayParams>? deleteHoliday = null,
            global::System.Action<global::ElevenLabs.GetScheduleParams>? getSchedule = null,
            global::System.Action<global::ElevenLabs.SubmitBusinessInfoParams>? submitBusinessInfo = null,
            global::System.Action<global::ElevenLabs.UpdateBusinessInfoParams>? updateBusinessInfo = null,
            global::System.Action<global::ElevenLabs.UpdateAgentConfigParams>? updateAgentConfig = null,
            global::System.Action<global::ElevenLabs.GetAnalyticsSummaryParams>? getAnalyticsSummary = null,
            global::System.Action<global::ElevenLabs.GetWorkspacePlanParams>? getWorkspacePlan = null,
            global::System.Action<global::ElevenLabs.GetBookingPageSettingsParams>? getBookingPageSettings = null,
            global::System.Action<global::ElevenLabs.UpdateBookingPageSettingsParams>? updateBookingPageSettings = null,
            global::System.Action<global::ElevenLabs.UpdateBookingPageAppearanceParams>? updateBookingPageAppearance = null,
            global::System.Action<global::ElevenLabs.GetBookingSlugStatusParams>? getBookingSlugStatus = null,
            global::System.Action<global::ElevenLabs.ConfirmChangeParams>? smbConfirmChange = null,
            global::System.Action<global::ElevenLabs.SetBookingSlugParams>? setBookingSlug = null,
            global::System.Action<global::ElevenLabs.ListClientInteractionsParams>? listClientInteractions = null,
            global::System.Action<global::ElevenLabs.CreateClientInteractionParams>? createClientInteraction = null,
            global::System.Action<global::ElevenLabs.DeleteClientInteractionParams>? deleteClientInteraction = null,
            global::System.Action<global::ElevenLabs.ListLocationsParams>? listLocations = null,
            global::System.Action<global::ElevenLabs.CreateLocationParams>? createLocation = null,
            global::System.Action<global::ElevenLabs.UpdateLocationParams>? updateLocation = null,
            global::System.Action<global::ElevenLabs.DeleteLocationParams>? deleteLocation = null,
            global::System.Action<global::ElevenLabs.LeaveMessageParams>? leaveMessage = null,
            global::System.Action<global::ElevenLabs.CreateServiceQuoteRequestParams>? createServiceQuoteRequest = null,
            global::System.Action<global::ElevenLabs.CreateProductQuoteRequestParams>? createProductQuoteRequest = null,
            global::System.Action<global::ElevenLabs.ReportKnowledgeGapParams>? reportKnowledgeGap = null,
            global::System.Action<global::ElevenLabs.OptInSmsReminderParams>? optInSmsReminder = null,
            global::System.Action<global::ElevenLabs.OptOutSmsReminderParams>? optOutSmsReminder = null,
            global::System.Action<global::ElevenLabs.TriggerUserVerificationParams>? triggerUserVerification = null,
            global::System.Action<global::ElevenLabs.ValidateUserVerificationCodeParams>? validateUserVerificationCode = null,
            global::System.Action<global::ElevenLabs.OwnerListStaffParams>? ownerListStaff = null,
            global::System.Action<global::ElevenLabs.OwnerListAssetsParams>? ownerListAssets = null,
            global::System.Action<global::ElevenLabs.OwnerListLocationsParams>? ownerListLocations = null,
            global::System.Action<global::ElevenLabs.OwnerListServicesParams>? ownerListServices = null,
            global::System.Action<global::ElevenLabs.OwnerListProductsParams>? ownerListProducts = null,
            global::System.Action<global::ElevenLabs.OwnerGetClientAppointmentsParams>? ownerGetClientAppointments = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SearchClients is { } __value0)
            {
                searchClients?.Invoke(__value0);
            }
            else if (SendCustomEmail is { } __value1)
            {
                sendCustomEmail?.Invoke(__value1);
            }
            else if (ListClients is { } __value2)
            {
                listClients?.Invoke(__value2);
            }
            else if (GetClientByPhone is { } __value3)
            {
                getClientByPhone?.Invoke(__value3);
            }
            else if (CreateClient is { } __value4)
            {
                createClient?.Invoke(__value4);
            }
            else if (UpdateClient is { } __value5)
            {
                updateClient?.Invoke(__value5);
            }
            else if (DeleteClient is { } __value6)
            {
                deleteClient?.Invoke(__value6);
            }
            else if (ListStaff is { } __value7)
            {
                listStaff?.Invoke(__value7);
            }
            else if (CreateStaff is { } __value8)
            {
                createStaff?.Invoke(__value8);
            }
            else if (UpdateStaff is { } __value9)
            {
                updateStaff?.Invoke(__value9);
            }
            else if (DeleteStaff is { } __value10)
            {
                deleteStaff?.Invoke(__value10);
            }
            else if (ListAssets is { } __value11)
            {
                listAssets?.Invoke(__value11);
            }
            else if (CreateAsset is { } __value12)
            {
                createAsset?.Invoke(__value12);
            }
            else if (UpdateAsset is { } __value13)
            {
                updateAsset?.Invoke(__value13);
            }
            else if (DeleteAsset is { } __value14)
            {
                deleteAsset?.Invoke(__value14);
            }
            else if (ListServices is { } __value15)
            {
                listServices?.Invoke(__value15);
            }
            else if (CreateService is { } __value16)
            {
                createService?.Invoke(__value16);
            }
            else if (UpdateService is { } __value17)
            {
                updateService?.Invoke(__value17);
            }
            else if (DeleteService is { } __value18)
            {
                deleteService?.Invoke(__value18);
            }
            else if (ListProducts is { } __value19)
            {
                listProducts?.Invoke(__value19);
            }
            else if (CreateProduct is { } __value20)
            {
                createProduct?.Invoke(__value20);
            }
            else if (UpdateProduct is { } __value21)
            {
                updateProduct?.Invoke(__value21);
            }
            else if (DeleteProduct is { } __value22)
            {
                deleteProduct?.Invoke(__value22);
            }
            else if (CheckServiceAvailability is { } __value23)
            {
                checkServiceAvailability?.Invoke(__value23);
            }
            else if (CreateClientAppointment is { } __value24)
            {
                createClientAppointment?.Invoke(__value24);
            }
            else if (GetClientAppointments is { } __value25)
            {
                getClientAppointments?.Invoke(__value25);
            }
            else if (GetAppointmentByConfirmationNumber is { } __value26)
            {
                getAppointmentByConfirmationNumber?.Invoke(__value26);
            }
            else if (CreateOrder is { } __value27)
            {
                createOrder?.Invoke(__value27);
            }
            else if (GetOrderByConfirmationNumber is { } __value28)
            {
                getOrderByConfirmationNumber?.Invoke(__value28);
            }
            else if (GetClientOrders is { } __value29)
            {
                getClientOrders?.Invoke(__value29);
            }
            else if (UpdateOrder is { } __value30)
            {
                updateOrder?.Invoke(__value30);
            }
            else if (CancelOrder is { } __value31)
            {
                cancelOrder?.Invoke(__value31);
            }
            else if (ListGroupSessions is { } __value32)
            {
                listGroupSessions?.Invoke(__value32);
            }
            else if (ScheduleGroupSession is { } __value33)
            {
                scheduleGroupSession?.Invoke(__value33);
            }
            else if (RegisterForGroupSession is { } __value34)
            {
                registerForGroupSession?.Invoke(__value34);
            }
            else if (CancelGroupSessionRegistration is { } __value35)
            {
                cancelGroupSessionRegistration?.Invoke(__value35);
            }
            else if (UpdateGroupSessionSeats is { } __value36)
            {
                updateGroupSessionSeats?.Invoke(__value36);
            }
            else if (CancelGroupSessionForAll is { } __value37)
            {
                cancelGroupSessionForAll?.Invoke(__value37);
            }
            else if (DeleteGroupSession is { } __value38)
            {
                deleteGroupSession?.Invoke(__value38);
            }
            else if (ListCalendarEvents is { } __value39)
            {
                listCalendarEvents?.Invoke(__value39);
            }
            else if (UpdateCalendarEvent is { } __value40)
            {
                updateCalendarEvent?.Invoke(__value40);
            }
            else if (CancelCalendarEvent is { } __value41)
            {
                cancelCalendarEvent?.Invoke(__value41);
            }
            else if (RestoreCalendarEvent is { } __value42)
            {
                restoreCalendarEvent?.Invoke(__value42);
            }
            else if (DeleteCalendarEvent is { } __value43)
            {
                deleteCalendarEvent?.Invoke(__value43);
            }
            else if (ListCustomerFacingAgents is { } __value44)
            {
                listCustomerFacingAgents?.Invoke(__value44);
            }
            else if (GetAgentConfig is { } __value45)
            {
                getAgentConfig?.Invoke(__value45);
            }
            else if (ListAgentRules is { } __value46)
            {
                listAgentRules?.Invoke(__value46);
            }
            else if (CreateAgentRule is { } __value47)
            {
                createAgentRule?.Invoke(__value47);
            }
            else if (UpdateAgentRule is { } __value48)
            {
                updateAgentRule?.Invoke(__value48);
            }
            else if (DeleteAgentRule is { } __value49)
            {
                deleteAgentRule?.Invoke(__value49);
            }
            else if (ListTransferRules is { } __value50)
            {
                listTransferRules?.Invoke(__value50);
            }
            else if (CreateTransferRule is { } __value51)
            {
                createTransferRule?.Invoke(__value51);
            }
            else if (UpdateTransferRule is { } __value52)
            {
                updateTransferRule?.Invoke(__value52);
            }
            else if (DeleteTransferRule is { } __value53)
            {
                deleteTransferRule?.Invoke(__value53);
            }
            else if (ListAgentProcedures is { } __value54)
            {
                listAgentProcedures?.Invoke(__value54);
            }
            else if (ListAgentReferences is { } __value55)
            {
                listAgentReferences?.Invoke(__value55);
            }
            else if (GetConversationDetails is { } __value56)
            {
                getConversationDetails?.Invoke(__value56);
            }
            else if (CreateAgentProcedure is { } __value57)
            {
                createAgentProcedure?.Invoke(__value57);
            }
            else if (UpdateAgentProcedure is { } __value58)
            {
                updateAgentProcedure?.Invoke(__value58);
            }
            else if (DeleteAgentProcedure is { } __value59)
            {
                deleteAgentProcedure?.Invoke(__value59);
            }
            else if (ListHolidays is { } __value60)
            {
                listHolidays?.Invoke(__value60);
            }
            else if (ListKnowledgeGaps is { } __value61)
            {
                listKnowledgeGaps?.Invoke(__value61);
            }
            else if (AnswerKnowledgeGap is { } __value62)
            {
                answerKnowledgeGap?.Invoke(__value62);
            }
            else if (ListNewActivity is { } __value63)
            {
                listNewActivity?.Invoke(__value63);
            }
            else if (MarkActivityRead is { } __value64)
            {
                markActivityRead?.Invoke(__value64);
            }
            else if (CreateHoliday is { } __value65)
            {
                createHoliday?.Invoke(__value65);
            }
            else if (UpdateHoliday is { } __value66)
            {
                updateHoliday?.Invoke(__value66);
            }
            else if (DeleteHoliday is { } __value67)
            {
                deleteHoliday?.Invoke(__value67);
            }
            else if (GetSchedule is { } __value68)
            {
                getSchedule?.Invoke(__value68);
            }
            else if (SubmitBusinessInfo is { } __value69)
            {
                submitBusinessInfo?.Invoke(__value69);
            }
            else if (UpdateBusinessInfo is { } __value70)
            {
                updateBusinessInfo?.Invoke(__value70);
            }
            else if (UpdateAgentConfig is { } __value71)
            {
                updateAgentConfig?.Invoke(__value71);
            }
            else if (GetAnalyticsSummary is { } __value72)
            {
                getAnalyticsSummary?.Invoke(__value72);
            }
            else if (GetWorkspacePlan is { } __value73)
            {
                getWorkspacePlan?.Invoke(__value73);
            }
            else if (GetBookingPageSettings is { } __value74)
            {
                getBookingPageSettings?.Invoke(__value74);
            }
            else if (UpdateBookingPageSettings is { } __value75)
            {
                updateBookingPageSettings?.Invoke(__value75);
            }
            else if (UpdateBookingPageAppearance is { } __value76)
            {
                updateBookingPageAppearance?.Invoke(__value76);
            }
            else if (GetBookingSlugStatus is { } __value77)
            {
                getBookingSlugStatus?.Invoke(__value77);
            }
            else if (SmbConfirmChange is { } __value78)
            {
                smbConfirmChange?.Invoke(__value78);
            }
            else if (SetBookingSlug is { } __value79)
            {
                setBookingSlug?.Invoke(__value79);
            }
            else if (ListClientInteractions is { } __value80)
            {
                listClientInteractions?.Invoke(__value80);
            }
            else if (CreateClientInteraction is { } __value81)
            {
                createClientInteraction?.Invoke(__value81);
            }
            else if (DeleteClientInteraction is { } __value82)
            {
                deleteClientInteraction?.Invoke(__value82);
            }
            else if (ListLocations is { } __value83)
            {
                listLocations?.Invoke(__value83);
            }
            else if (CreateLocation is { } __value84)
            {
                createLocation?.Invoke(__value84);
            }
            else if (UpdateLocation is { } __value85)
            {
                updateLocation?.Invoke(__value85);
            }
            else if (DeleteLocation is { } __value86)
            {
                deleteLocation?.Invoke(__value86);
            }
            else if (LeaveMessage is { } __value87)
            {
                leaveMessage?.Invoke(__value87);
            }
            else if (CreateServiceQuoteRequest is { } __value88)
            {
                createServiceQuoteRequest?.Invoke(__value88);
            }
            else if (CreateProductQuoteRequest is { } __value89)
            {
                createProductQuoteRequest?.Invoke(__value89);
            }
            else if (ReportKnowledgeGap is { } __value90)
            {
                reportKnowledgeGap?.Invoke(__value90);
            }
            else if (OptInSmsReminder is { } __value91)
            {
                optInSmsReminder?.Invoke(__value91);
            }
            else if (OptOutSmsReminder is { } __value92)
            {
                optOutSmsReminder?.Invoke(__value92);
            }
            else if (TriggerUserVerification is { } __value93)
            {
                triggerUserVerification?.Invoke(__value93);
            }
            else if (ValidateUserVerificationCode is { } __value94)
            {
                validateUserVerificationCode?.Invoke(__value94);
            }
            else if (OwnerListStaff is { } __value95)
            {
                ownerListStaff?.Invoke(__value95);
            }
            else if (OwnerListAssets is { } __value96)
            {
                ownerListAssets?.Invoke(__value96);
            }
            else if (OwnerListLocations is { } __value97)
            {
                ownerListLocations?.Invoke(__value97);
            }
            else if (OwnerListServices is { } __value98)
            {
                ownerListServices?.Invoke(__value98);
            }
            else if (OwnerListProducts is { } __value99)
            {
                ownerListProducts?.Invoke(__value99);
            }
            else if (OwnerGetClientAppointments is { } __value100)
            {
                ownerGetClientAppointments?.Invoke(__value100);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SearchClients,
                typeof(global::ElevenLabs.SearchClientsParams),
                SendCustomEmail,
                typeof(global::ElevenLabs.SendCustomEmailParams),
                ListClients,
                typeof(global::ElevenLabs.ListClientsParams),
                GetClientByPhone,
                typeof(global::ElevenLabs.GetClientByPhoneParams),
                CreateClient,
                typeof(global::ElevenLabs.CreateClientParams),
                UpdateClient,
                typeof(global::ElevenLabs.UpdateClientParams),
                DeleteClient,
                typeof(global::ElevenLabs.DeleteClientParams),
                ListStaff,
                typeof(global::ElevenLabs.ListStaffParams),
                CreateStaff,
                typeof(global::ElevenLabs.CreateStaffParams),
                UpdateStaff,
                typeof(global::ElevenLabs.UpdateStaffParams),
                DeleteStaff,
                typeof(global::ElevenLabs.DeleteStaffParams),
                ListAssets,
                typeof(global::ElevenLabs.ListAssetsParams),
                CreateAsset,
                typeof(global::ElevenLabs.CreateAssetParams),
                UpdateAsset,
                typeof(global::ElevenLabs.UpdateAssetParams),
                DeleteAsset,
                typeof(global::ElevenLabs.DeleteAssetParams),
                ListServices,
                typeof(global::ElevenLabs.ListServicesParams),
                CreateService,
                typeof(global::ElevenLabs.CreateServiceParams),
                UpdateService,
                typeof(global::ElevenLabs.UpdateServiceParams),
                DeleteService,
                typeof(global::ElevenLabs.DeleteServiceParams),
                ListProducts,
                typeof(global::ElevenLabs.ListProductsParams),
                CreateProduct,
                typeof(global::ElevenLabs.CreateProductParams),
                UpdateProduct,
                typeof(global::ElevenLabs.UpdateProductParams),
                DeleteProduct,
                typeof(global::ElevenLabs.DeleteProductParams),
                CheckServiceAvailability,
                typeof(global::ElevenLabs.CheckServiceAvailabilityParams),
                CreateClientAppointment,
                typeof(global::ElevenLabs.CreateClientAppointmentParams),
                GetClientAppointments,
                typeof(global::ElevenLabs.GetClientAppointmentsParams),
                GetAppointmentByConfirmationNumber,
                typeof(global::ElevenLabs.GetAppointmentByConfirmationNumberParams),
                CreateOrder,
                typeof(global::ElevenLabs.CreateOrderParams),
                GetOrderByConfirmationNumber,
                typeof(global::ElevenLabs.GetOrderByConfirmationNumberParams),
                GetClientOrders,
                typeof(global::ElevenLabs.GetClientOrdersParams),
                UpdateOrder,
                typeof(global::ElevenLabs.UpdateOrderParams),
                CancelOrder,
                typeof(global::ElevenLabs.CancelOrderParams),
                ListGroupSessions,
                typeof(global::ElevenLabs.ListGroupSessionsParams),
                ScheduleGroupSession,
                typeof(global::ElevenLabs.ScheduleGroupSessionParams),
                RegisterForGroupSession,
                typeof(global::ElevenLabs.RegisterForGroupSessionParams),
                CancelGroupSessionRegistration,
                typeof(global::ElevenLabs.CancelGroupSessionRegistrationParams),
                UpdateGroupSessionSeats,
                typeof(global::ElevenLabs.UpdateGroupSessionSeatsParams),
                CancelGroupSessionForAll,
                typeof(global::ElevenLabs.CancelGroupSessionForAllParams),
                DeleteGroupSession,
                typeof(global::ElevenLabs.DeleteGroupSessionParams),
                ListCalendarEvents,
                typeof(global::ElevenLabs.ListCalendarEventsParams),
                UpdateCalendarEvent,
                typeof(global::ElevenLabs.UpdateCalendarEventParams),
                CancelCalendarEvent,
                typeof(global::ElevenLabs.CancelCalendarEventParams),
                RestoreCalendarEvent,
                typeof(global::ElevenLabs.RestoreCalendarEventParams),
                DeleteCalendarEvent,
                typeof(global::ElevenLabs.DeleteCalendarEventParams),
                ListCustomerFacingAgents,
                typeof(global::ElevenLabs.ListCustomerFacingAgentsParams),
                GetAgentConfig,
                typeof(global::ElevenLabs.GetAgentConfigParams),
                ListAgentRules,
                typeof(global::ElevenLabs.ListAgentRulesParams),
                CreateAgentRule,
                typeof(global::ElevenLabs.CreateAgentRuleParams),
                UpdateAgentRule,
                typeof(global::ElevenLabs.UpdateAgentRuleParams),
                DeleteAgentRule,
                typeof(global::ElevenLabs.DeleteAgentRuleParams),
                ListTransferRules,
                typeof(global::ElevenLabs.ListTransferRulesParams),
                CreateTransferRule,
                typeof(global::ElevenLabs.CreateTransferRuleParams),
                UpdateTransferRule,
                typeof(global::ElevenLabs.UpdateTransferRuleParams),
                DeleteTransferRule,
                typeof(global::ElevenLabs.DeleteTransferRuleParams),
                ListAgentProcedures,
                typeof(global::ElevenLabs.ListAgentProceduresParams),
                ListAgentReferences,
                typeof(global::ElevenLabs.ListAgentReferencesParams),
                GetConversationDetails,
                typeof(global::ElevenLabs.GetConversationDetailsParams),
                CreateAgentProcedure,
                typeof(global::ElevenLabs.CreateAgentProcedureParams),
                UpdateAgentProcedure,
                typeof(global::ElevenLabs.UpdateAgentProcedureParams),
                DeleteAgentProcedure,
                typeof(global::ElevenLabs.DeleteAgentProcedureParams),
                ListHolidays,
                typeof(global::ElevenLabs.ListHolidaysParams),
                ListKnowledgeGaps,
                typeof(global::ElevenLabs.ListKnowledgeGapsParams),
                AnswerKnowledgeGap,
                typeof(global::ElevenLabs.AnswerKnowledgeGapParams),
                ListNewActivity,
                typeof(global::ElevenLabs.ListNewActivityParams),
                MarkActivityRead,
                typeof(global::ElevenLabs.MarkActivityReadParams),
                CreateHoliday,
                typeof(global::ElevenLabs.CreateHolidayParams),
                UpdateHoliday,
                typeof(global::ElevenLabs.UpdateHolidayParams),
                DeleteHoliday,
                typeof(global::ElevenLabs.DeleteHolidayParams),
                GetSchedule,
                typeof(global::ElevenLabs.GetScheduleParams),
                SubmitBusinessInfo,
                typeof(global::ElevenLabs.SubmitBusinessInfoParams),
                UpdateBusinessInfo,
                typeof(global::ElevenLabs.UpdateBusinessInfoParams),
                UpdateAgentConfig,
                typeof(global::ElevenLabs.UpdateAgentConfigParams),
                GetAnalyticsSummary,
                typeof(global::ElevenLabs.GetAnalyticsSummaryParams),
                GetWorkspacePlan,
                typeof(global::ElevenLabs.GetWorkspacePlanParams),
                GetBookingPageSettings,
                typeof(global::ElevenLabs.GetBookingPageSettingsParams),
                UpdateBookingPageSettings,
                typeof(global::ElevenLabs.UpdateBookingPageSettingsParams),
                UpdateBookingPageAppearance,
                typeof(global::ElevenLabs.UpdateBookingPageAppearanceParams),
                GetBookingSlugStatus,
                typeof(global::ElevenLabs.GetBookingSlugStatusParams),
                SmbConfirmChange,
                typeof(global::ElevenLabs.ConfirmChangeParams),
                SetBookingSlug,
                typeof(global::ElevenLabs.SetBookingSlugParams),
                ListClientInteractions,
                typeof(global::ElevenLabs.ListClientInteractionsParams),
                CreateClientInteraction,
                typeof(global::ElevenLabs.CreateClientInteractionParams),
                DeleteClientInteraction,
                typeof(global::ElevenLabs.DeleteClientInteractionParams),
                ListLocations,
                typeof(global::ElevenLabs.ListLocationsParams),
                CreateLocation,
                typeof(global::ElevenLabs.CreateLocationParams),
                UpdateLocation,
                typeof(global::ElevenLabs.UpdateLocationParams),
                DeleteLocation,
                typeof(global::ElevenLabs.DeleteLocationParams),
                LeaveMessage,
                typeof(global::ElevenLabs.LeaveMessageParams),
                CreateServiceQuoteRequest,
                typeof(global::ElevenLabs.CreateServiceQuoteRequestParams),
                CreateProductQuoteRequest,
                typeof(global::ElevenLabs.CreateProductQuoteRequestParams),
                ReportKnowledgeGap,
                typeof(global::ElevenLabs.ReportKnowledgeGapParams),
                OptInSmsReminder,
                typeof(global::ElevenLabs.OptInSmsReminderParams),
                OptOutSmsReminder,
                typeof(global::ElevenLabs.OptOutSmsReminderParams),
                TriggerUserVerification,
                typeof(global::ElevenLabs.TriggerUserVerificationParams),
                ValidateUserVerificationCode,
                typeof(global::ElevenLabs.ValidateUserVerificationCodeParams),
                OwnerListStaff,
                typeof(global::ElevenLabs.OwnerListStaffParams),
                OwnerListAssets,
                typeof(global::ElevenLabs.OwnerListAssetsParams),
                OwnerListLocations,
                typeof(global::ElevenLabs.OwnerListLocationsParams),
                OwnerListServices,
                typeof(global::ElevenLabs.OwnerListServicesParams),
                OwnerListProducts,
                typeof(global::ElevenLabs.OwnerListProductsParams),
                OwnerGetClientAppointments,
                typeof(global::ElevenLabs.OwnerGetClientAppointmentsParams),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Params other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SearchClientsParams?>.Default.Equals(SearchClients, other.SearchClients) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SendCustomEmailParams?>.Default.Equals(SendCustomEmail, other.SendCustomEmail) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListClientsParams?>.Default.Equals(ListClients, other.ListClients) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetClientByPhoneParams?>.Default.Equals(GetClientByPhone, other.GetClientByPhone) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateClientParams?>.Default.Equals(CreateClient, other.CreateClient) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateClientParams?>.Default.Equals(UpdateClient, other.UpdateClient) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteClientParams?>.Default.Equals(DeleteClient, other.DeleteClient) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListStaffParams?>.Default.Equals(ListStaff, other.ListStaff) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateStaffParams?>.Default.Equals(CreateStaff, other.CreateStaff) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateStaffParams?>.Default.Equals(UpdateStaff, other.UpdateStaff) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteStaffParams?>.Default.Equals(DeleteStaff, other.DeleteStaff) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListAssetsParams?>.Default.Equals(ListAssets, other.ListAssets) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateAssetParams?>.Default.Equals(CreateAsset, other.CreateAsset) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateAssetParams?>.Default.Equals(UpdateAsset, other.UpdateAsset) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteAssetParams?>.Default.Equals(DeleteAsset, other.DeleteAsset) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListServicesParams?>.Default.Equals(ListServices, other.ListServices) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateServiceParams?>.Default.Equals(CreateService, other.CreateService) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateServiceParams?>.Default.Equals(UpdateService, other.UpdateService) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteServiceParams?>.Default.Equals(DeleteService, other.DeleteService) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListProductsParams?>.Default.Equals(ListProducts, other.ListProducts) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateProductParams?>.Default.Equals(CreateProduct, other.CreateProduct) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateProductParams?>.Default.Equals(UpdateProduct, other.UpdateProduct) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteProductParams?>.Default.Equals(DeleteProduct, other.DeleteProduct) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CheckServiceAvailabilityParams?>.Default.Equals(CheckServiceAvailability, other.CheckServiceAvailability) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateClientAppointmentParams?>.Default.Equals(CreateClientAppointment, other.CreateClientAppointment) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetClientAppointmentsParams?>.Default.Equals(GetClientAppointments, other.GetClientAppointments) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetAppointmentByConfirmationNumberParams?>.Default.Equals(GetAppointmentByConfirmationNumber, other.GetAppointmentByConfirmationNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateOrderParams?>.Default.Equals(CreateOrder, other.CreateOrder) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetOrderByConfirmationNumberParams?>.Default.Equals(GetOrderByConfirmationNumber, other.GetOrderByConfirmationNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetClientOrdersParams?>.Default.Equals(GetClientOrders, other.GetClientOrders) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateOrderParams?>.Default.Equals(UpdateOrder, other.UpdateOrder) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CancelOrderParams?>.Default.Equals(CancelOrder, other.CancelOrder) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListGroupSessionsParams?>.Default.Equals(ListGroupSessions, other.ListGroupSessions) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ScheduleGroupSessionParams?>.Default.Equals(ScheduleGroupSession, other.ScheduleGroupSession) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.RegisterForGroupSessionParams?>.Default.Equals(RegisterForGroupSession, other.RegisterForGroupSession) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CancelGroupSessionRegistrationParams?>.Default.Equals(CancelGroupSessionRegistration, other.CancelGroupSessionRegistration) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateGroupSessionSeatsParams?>.Default.Equals(UpdateGroupSessionSeats, other.UpdateGroupSessionSeats) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CancelGroupSessionForAllParams?>.Default.Equals(CancelGroupSessionForAll, other.CancelGroupSessionForAll) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteGroupSessionParams?>.Default.Equals(DeleteGroupSession, other.DeleteGroupSession) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListCalendarEventsParams?>.Default.Equals(ListCalendarEvents, other.ListCalendarEvents) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateCalendarEventParams?>.Default.Equals(UpdateCalendarEvent, other.UpdateCalendarEvent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CancelCalendarEventParams?>.Default.Equals(CancelCalendarEvent, other.CancelCalendarEvent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.RestoreCalendarEventParams?>.Default.Equals(RestoreCalendarEvent, other.RestoreCalendarEvent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteCalendarEventParams?>.Default.Equals(DeleteCalendarEvent, other.DeleteCalendarEvent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListCustomerFacingAgentsParams?>.Default.Equals(ListCustomerFacingAgents, other.ListCustomerFacingAgents) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetAgentConfigParams?>.Default.Equals(GetAgentConfig, other.GetAgentConfig) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListAgentRulesParams?>.Default.Equals(ListAgentRules, other.ListAgentRules) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateAgentRuleParams?>.Default.Equals(CreateAgentRule, other.CreateAgentRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateAgentRuleParams?>.Default.Equals(UpdateAgentRule, other.UpdateAgentRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteAgentRuleParams?>.Default.Equals(DeleteAgentRule, other.DeleteAgentRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListTransferRulesParams?>.Default.Equals(ListTransferRules, other.ListTransferRules) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateTransferRuleParams?>.Default.Equals(CreateTransferRule, other.CreateTransferRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateTransferRuleParams?>.Default.Equals(UpdateTransferRule, other.UpdateTransferRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteTransferRuleParams?>.Default.Equals(DeleteTransferRule, other.DeleteTransferRule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListAgentProceduresParams?>.Default.Equals(ListAgentProcedures, other.ListAgentProcedures) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListAgentReferencesParams?>.Default.Equals(ListAgentReferences, other.ListAgentReferences) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetConversationDetailsParams?>.Default.Equals(GetConversationDetails, other.GetConversationDetails) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateAgentProcedureParams?>.Default.Equals(CreateAgentProcedure, other.CreateAgentProcedure) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateAgentProcedureParams?>.Default.Equals(UpdateAgentProcedure, other.UpdateAgentProcedure) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteAgentProcedureParams?>.Default.Equals(DeleteAgentProcedure, other.DeleteAgentProcedure) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListHolidaysParams?>.Default.Equals(ListHolidays, other.ListHolidays) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListKnowledgeGapsParams?>.Default.Equals(ListKnowledgeGaps, other.ListKnowledgeGaps) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.AnswerKnowledgeGapParams?>.Default.Equals(AnswerKnowledgeGap, other.AnswerKnowledgeGap) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListNewActivityParams?>.Default.Equals(ListNewActivity, other.ListNewActivity) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.MarkActivityReadParams?>.Default.Equals(MarkActivityRead, other.MarkActivityRead) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateHolidayParams?>.Default.Equals(CreateHoliday, other.CreateHoliday) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateHolidayParams?>.Default.Equals(UpdateHoliday, other.UpdateHoliday) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteHolidayParams?>.Default.Equals(DeleteHoliday, other.DeleteHoliday) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetScheduleParams?>.Default.Equals(GetSchedule, other.GetSchedule) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SubmitBusinessInfoParams?>.Default.Equals(SubmitBusinessInfo, other.SubmitBusinessInfo) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateBusinessInfoParams?>.Default.Equals(UpdateBusinessInfo, other.UpdateBusinessInfo) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateAgentConfigParams?>.Default.Equals(UpdateAgentConfig, other.UpdateAgentConfig) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetAnalyticsSummaryParams?>.Default.Equals(GetAnalyticsSummary, other.GetAnalyticsSummary) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetWorkspacePlanParams?>.Default.Equals(GetWorkspacePlan, other.GetWorkspacePlan) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetBookingPageSettingsParams?>.Default.Equals(GetBookingPageSettings, other.GetBookingPageSettings) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateBookingPageSettingsParams?>.Default.Equals(UpdateBookingPageSettings, other.UpdateBookingPageSettings) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateBookingPageAppearanceParams?>.Default.Equals(UpdateBookingPageAppearance, other.UpdateBookingPageAppearance) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GetBookingSlugStatusParams?>.Default.Equals(GetBookingSlugStatus, other.GetBookingSlugStatus) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ConfirmChangeParams?>.Default.Equals(SmbConfirmChange, other.SmbConfirmChange) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SetBookingSlugParams?>.Default.Equals(SetBookingSlug, other.SetBookingSlug) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListClientInteractionsParams?>.Default.Equals(ListClientInteractions, other.ListClientInteractions) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateClientInteractionParams?>.Default.Equals(CreateClientInteraction, other.CreateClientInteraction) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteClientInteractionParams?>.Default.Equals(DeleteClientInteraction, other.DeleteClientInteraction) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ListLocationsParams?>.Default.Equals(ListLocations, other.ListLocations) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateLocationParams?>.Default.Equals(CreateLocation, other.CreateLocation) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateLocationParams?>.Default.Equals(UpdateLocation, other.UpdateLocation) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DeleteLocationParams?>.Default.Equals(DeleteLocation, other.DeleteLocation) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.LeaveMessageParams?>.Default.Equals(LeaveMessage, other.LeaveMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateServiceQuoteRequestParams?>.Default.Equals(CreateServiceQuoteRequest, other.CreateServiceQuoteRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CreateProductQuoteRequestParams?>.Default.Equals(CreateProductQuoteRequest, other.CreateProductQuoteRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ReportKnowledgeGapParams?>.Default.Equals(ReportKnowledgeGap, other.ReportKnowledgeGap) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OptInSmsReminderParams?>.Default.Equals(OptInSmsReminder, other.OptInSmsReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OptOutSmsReminderParams?>.Default.Equals(OptOutSmsReminder, other.OptOutSmsReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TriggerUserVerificationParams?>.Default.Equals(TriggerUserVerification, other.TriggerUserVerification) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ValidateUserVerificationCodeParams?>.Default.Equals(ValidateUserVerificationCode, other.ValidateUserVerificationCode) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerListStaffParams?>.Default.Equals(OwnerListStaff, other.OwnerListStaff) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerListAssetsParams?>.Default.Equals(OwnerListAssets, other.OwnerListAssets) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerListLocationsParams?>.Default.Equals(OwnerListLocations, other.OwnerListLocations) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerListServicesParams?>.Default.Equals(OwnerListServices, other.OwnerListServices) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerListProductsParams?>.Default.Equals(OwnerListProducts, other.OwnerListProducts) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OwnerGetClientAppointmentsParams?>.Default.Equals(OwnerGetClientAppointments, other.OwnerGetClientAppointments)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Params obj1, Params obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Params>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Params obj1, Params obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Params o && Equals(o);
        }
    }
}
