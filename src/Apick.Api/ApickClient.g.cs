using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Apick.Api;

// 자동 생성 파일입니다. 수정하지 마세요. / Generated file; do not edit.
public sealed partial class ApickClient
{
    /// <summary>POST /rest/biz_detail</summary>
    public Task<ApickResult> BusinessDetailsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("businessDetails", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/venture_biz_info</summary>
    public Task<ApickResult> VentureBusinessAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ventureBusiness", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ecommerce_registration</summary>
    public Task<ApickResult> EcommerceRegistrationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ecommerceRegistration", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/parcel_tracking</summary>
    public Task<ApickResult> TrackParcelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("trackParcel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/parcel_tracking_auto</summary>
    public Task<ApickResult> TrackParcelAutoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("trackParcelAuto", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/check_email_valid</summary>
    public Task<ApickResult> ValidateEmailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("validateEmail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/check_phone_valid</summary>
    public Task<ApickResult> ValidatePhoneAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("validatePhone", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/holiday_info</summary>
    public Task<ApickResult> HolidaysAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("holidays", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/search_juso</summary>
    public Task<ApickResult> SearchAddressAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("searchAddress", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_model_info</summary>
    public Task<ApickResult> VehicleModelInfoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleModelInfo", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_catalog</summary>
    public Task<ApickResult> VehicleCatalogAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleCatalog", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr</summary>
    public Task<ApickResult> OcrAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocr", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/business_doc_ocr</summary>
    public Task<ApickResult> ReadBusinessDocumentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("readBusinessDocument", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/face_similarity</summary>
    public Task<ApickResult> FaceSimilarityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("faceSimilarity", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/hide_rrn (binary)</summary>
    public Task<ApickResult> MaskResidentNumberAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("maskResidentNumber", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identity_document_residence_card</summary>
    public Task<ApickResult> MaskResidenceCardAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("maskResidenceCard", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identity_document_passport</summary>
    public Task<ApickResult> MaskPassportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("maskPassport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identity_document_id_card</summary>
    public Task<ApickResult> MaskIdCardAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("maskIdCard", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identity_document_driver_license</summary>
    public Task<ApickResult> MaskDriverLicenseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("maskDriverLicense", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/nslookup</summary>
    public Task<ApickResult> DnsLookupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dnsLookup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/location</summary>
    public Task<ApickResult> GeolocateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geolocate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/whois</summary>
    public Task<ApickResult> WhoisAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("whois", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_search</summary>
    public Task<ApickResult> GoogleSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_image_search</summary>
    public Task<ApickResult> GoogleImageSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleImageSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_news_search</summary>
    public Task<ApickResult> GoogleNewsSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleNewsSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_shopping_search</summary>
    public Task<ApickResult> GoogleShoppingSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleShoppingSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_maps_search</summary>
    public Task<ApickResult> GoogleMapsSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleMapsSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_rank_check</summary>
    public Task<ApickResult> GoogleRankCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleRankCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/instagram_profile</summary>
    public Task<ApickResult> InstagramProfileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("instagramProfile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/instagram_post</summary>
    public Task<ApickResult> InstagramPostAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("instagramPost", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/tiktok_profile</summary>
    public Task<ApickResult> TiktokProfileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("tiktokProfile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/amazon_product</summary>
    public Task<ApickResult> AmazonProductAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("amazonProduct", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/x_profile</summary>
    public Task<ApickResult> XProfileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("xProfile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/x_post</summary>
    public Task<ApickResult> XPostAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("xPost", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/coupang_product</summary>
    public Task<ApickResult> CoupangProductAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("coupangProduct", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/naver_shopping_product</summary>
    public Task<ApickResult> NaverShoppingProductAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("naverShoppingProduct", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/linkedin_profile</summary>
    public Task<ApickResult> LinkedinProfileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("linkedinProfile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/linkedin_company</summary>
    public Task<ApickResult> LinkedinCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("linkedinCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/linkedin_job</summary>
    public Task<ApickResult> LinkedinJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("linkedinJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction</summary>
    public Task<ApickResult> CourtAuctionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuction", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_search</summary>
    public Task<ApickResult> CourtAuctionSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_changes</summary>
    public Task<ApickResult> CourtAuctionChangesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionChanges", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_photos</summary>
    public Task<ApickResult> CourtAuctionPhotosAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionPhotos", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_docs</summary>
    public Task<ApickResult> CourtAuctionDocsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionDocs", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_docs/status</summary>
    public Task<ApickResult> CourtAuctionDocsStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionDocsStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_appraisal</summary>
    public Task<ApickResult> CourtAuctionAppraisalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionAppraisal", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_appraisal/status</summary>
    public Task<ApickResult> CourtAuctionAppraisalStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionAppraisalStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/court_auction_jobs/{jobId}</summary>
    public Task<ApickResult> CourtAuctionJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/court_auction_jobs/{jobId}/file (binary)</summary>
    public Task<ApickResult> CourtAuctionJobFileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionJobFile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/bid_notice</summary>
    public Task<ApickResult> BidNoticeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bidNotice", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/bid_award</summary>
    public Task<ApickResult> BidAwardAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bidAward", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_disclosure</summary>
    public Task<ApickResult> DartDisclosureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartDisclosure", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_company</summary>
    public Task<ApickResult> DartCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_financials</summary>
    public Task<ApickResult> DartFinancialsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartFinancials", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/rtms_trade</summary>
    public Task<ApickResult> RtmsTradeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("rtmsTrade", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/rtms_rent</summary>
    public Task<ApickResult> RtmsRentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("rtmsRent", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_doc_verify</summary>
    public Task<ApickResult> RegistryDocVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryDocVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_pdf_parse</summary>
    public Task<ApickResult> RegistryPdfParseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryPdfParse", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/corp_finance</summary>
    public Task<ApickResult> CorpFinanceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("corpFinance", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/bldrgst</summary>
    public Task<ApickResult> BuildingRegisterAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingRegister", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/app_reviews</summary>
    public Task<ApickResult> AppReviewsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("appReviews", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_emission</summary>
    public Task<ApickResult> VehicleEmissionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleEmission", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/exchange_rate</summary>
    public Task<ApickResult> ExchangeRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("exchangeRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_recall</summary>
    public Task<ApickResult> VehicleRecallAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleRecall", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/hipass_unpaid</summary>
    public Task<ApickResult> HipassUnpaidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("hipassUnpaid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_use_check</summary>
    public Task<ApickResult> BuildingUseCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingUseCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_owner_match</summary>
    public Task<ApickResult> RegistryOwnerMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryOwnerMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_secured_rights</summary>
    public Task<ApickResult> RegistrySecuredRightsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registrySecuredRights", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_restrictions</summary>
    public Task<ApickResult> RegistryRestrictionsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryRestrictions", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_jeonse_registry_check</summary>
    public Task<ApickResult> JeonseRegistryCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jeonseRegistryCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/debarred_check</summary>
    public Task<ApickResult> DebarredCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("debarredCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_flood_check</summary>
    public Task<ApickResult> VehicleFloodCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleFloodCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_recall_check</summary>
    public Task<ApickResult> VehicleRecallCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleRecallCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_used_car_check</summary>
    public Task<ApickResult> UsedCarCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("usedCarCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_trust_check</summary>
    public Task<ApickResult> RegistryTrustCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryTrustCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_shared_ownership</summary>
    public Task<ApickResult> RegistrySharedOwnershipAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registrySharedOwnership", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_age_check</summary>
    public Task<ApickResult> BuildingAgeCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingAgeCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_active_check</summary>
    public Task<ApickResult> BizActiveCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizActiveCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_ceo_match</summary>
    public Task<ApickResult> BizCeoMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizCeoMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_partner_onboarding</summary>
    public Task<ApickResult> PartnerOnboardingCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("partnerOnboardingCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_sale_registry_check</summary>
    public Task<ApickResult> SaleRegistryCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("saleRegistryCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_tax_calc</summary>
    public Task<ApickResult> VehicleTaxCalcAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleTaxCalc", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_standardize</summary>
    public Task<ApickResult> GeoStandardizeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoStandardize", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_batch_geocode</summary>
    public Task<ApickResult> GeoBatchGeocodeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoBatchGeocode", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_reverse</summary>
    public Task<ApickResult> GeoReverseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoReverse", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_address_search</summary>
    public Task<ApickResult> GeoAddressSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAddressSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_place_search</summary>
    public Task<ApickResult> GeoPlaceSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoPlaceSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_admin_code</summary>
    public Task<ApickResult> GeoAdminCodeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAdminCode", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_compare_address</summary>
    public Task<ApickResult> GeoCompareAddressAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoCompareAddress", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_measure</summary>
    public Task<ApickResult> GeoMeasureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoMeasure", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_geojson_analyze</summary>
    public Task<ApickResult> GeoGeojsonAnalyzeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoGeojsonAnalyze", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_address_quality</summary>
    public Task<ApickResult> GeoAddressQualityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAddressQuality", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_address_autocomplete</summary>
    public Task<ApickResult> GeoAddressAutocompleteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAddressAutocomplete", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_district_boundary</summary>
    public Task<ApickResult> GeoDistrictBoundaryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoDistrictBoundary", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_neighborhood</summary>
    public Task<ApickResult> GeoNeighborhoodAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoNeighborhood", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_realestate_search</summary>
    public Task<ApickResult> RegistryRealestateSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryRealestateSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_corporate_search</summary>
    public Task<ApickResult> RegistryCorporateSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryCorporateSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_realestate_jobs (binary)</summary>
    public Task<ApickResult> CreateRegistryRealestateJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("createRegistryRealestateJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_corporate_jobs (binary)</summary>
    public Task<ApickResult> CreateRegistryCorporateJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("createRegistryCorporateJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/url_screenshot (binary)</summary>
    public Task<ApickResult> ScreenshotAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("screenshot", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_metadata</summary>
    public Task<ApickResult> YoutubeMetadataAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeMetadata", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_thumbnail (binary)</summary>
    public Task<ApickResult> YoutubeThumbnailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeThumbnail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_subtitle_list</summary>
    public Task<ApickResult> YoutubeSubtitleListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeSubtitleList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_subtitle (binary)</summary>
    public Task<ApickResult> YoutubeSubtitleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeSubtitle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_search</summary>
    public Task<ApickResult> YoutubeSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_channel</summary>
    public Task<ApickResult> YoutubeChannelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeChannel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_playlist</summary>
    public Task<ApickResult> YoutubePlaylistAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubePlaylist", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_hashtag</summary>
    public Task<ApickResult> YoutubeHashtagAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeHashtag", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/youtube_comments</summary>
    public Task<ApickResult> YoutubeCommentsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("youtubeComments", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/tts/jobs</summary>
    public Task<ApickResult> CreateTtsJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("createTtsJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seedance/jobs</summary>
    public Task<ApickResult> CreateVideoJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("createVideoJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/html_to_pdf (binary)</summary>
    public Task<ApickResult> HtmlToPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("htmlToPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_create</summary>
    public Task<ApickResult> DocumentCreateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentCreate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_list</summary>
    public Task<ApickResult> DocumentListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_get</summary>
    public Task<ApickResult> DocumentGetAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentGet", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_update</summary>
    public Task<ApickResult> DocumentUpdateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentUpdate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_delete</summary>
    public Task<ApickResult> DocumentDeleteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentDelete", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_ai_write</summary>
    public Task<ApickResult> DocumentAiWriteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentAiWrite", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_quote</summary>
    public Task<ApickResult> DocumentQuoteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentQuote", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_download (binary)</summary>
    public Task<ApickResult> DocumentDownloadAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentDownload", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_quota</summary>
    public Task<ApickResult> DocumentQuotaAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentQuota", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_template</summary>
    public Task<ApickResult> DocumentTemplateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentTemplate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_templates</summary>
    public Task<ApickResult> DocumentTemplatesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentTemplates", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_assist</summary>
    public Task<ApickResult> DocumentAssistAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentAssist", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_review</summary>
    public Task<ApickResult> DocumentReviewAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentReview", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_attachment_list</summary>
    public Task<ApickResult> DocumentAttachmentListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentAttachmentList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_attachment_add</summary>
    public Task<ApickResult> DocumentAttachmentAddAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentAttachmentAdd", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_attachment_remove</summary>
    public Task<ApickResult> DocumentAttachmentRemoveAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentAttachmentRemove", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_download_bundle (binary)</summary>
    public Task<ApickResult> DocumentDownloadBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentDownloadBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_download_pdf (binary)</summary>
    public Task<ApickResult> DocumentDownloadPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentDownloadPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_quote</summary>
    public Task<ApickResult> DocumentWorkflowQuoteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowQuote", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_start</summary>
    public Task<ApickResult> DocumentWorkflowStartAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowStart", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_get</summary>
    public Task<ApickResult> DocumentWorkflowGetAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowGet", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_answer</summary>
    public Task<ApickResult> DocumentWorkflowAnswerAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowAnswer", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_apply</summary>
    public Task<ApickResult> DocumentWorkflowApplyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowApply", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_workflow_cancel</summary>
    public Task<ApickResult> DocumentWorkflowCancelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentWorkflowCancel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_verify</summary>
    public Task<ApickResult> DocumentVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/document_finalize</summary>
    public Task<ApickResult> DocumentFinalizeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("documentFinalize", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_document (binary)</summary>
    public Task<ApickResult> FormDocumentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formDocument", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_document_batch (binary)</summary>
    public Task<ApickResult> FormBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_list</summary>
    public Task<ApickResult> FormListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_fields</summary>
    public Task<ApickResult> FormFieldsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formFields", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_preview</summary>
    public Task<ApickResult> FormPreviewAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formPreview", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/form_ai_fill</summary>
    public Task<ApickResult> FormAiFillAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("formAiFill", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/json_to_excel (binary)</summary>
    public Task<ApickResult> JsonToExcelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jsonToExcel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/text_summary</summary>
    public Task<ApickResult> SummarizeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("summarize", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/text_polish</summary>
    public Task<ApickResult> PolishAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("polish", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/image-generation/generate</summary>
    public Task<ApickResult> GenerateImagesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("generateImages", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_employment</summary>
    public Task<ApickResult> RequestEmploymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEmployment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_personal_income</summary>
    public Task<ApickResult> RequestPersonalIncomeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPersonalIncome", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_join_history</summary>
    public Task<ApickResult> RequestNpsJoinHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsJoinHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_deduction_cert</summary>
    public Task<ApickResult> RequestNpsDeductionCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsDeductionCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_career_history</summary>
    public Task<ApickResult> RequestNpsCareerHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsCareerHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_join_cert</summary>
    public Task<ApickResult> RequestNpsJoinCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsJoinCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_career_cert</summary>
    public Task<ApickResult> RequestNpsCareerCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsCareerCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_lump_sum_cert</summary>
    public Task<ApickResult> RequestNpsLumpSumCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsLumpSumCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_rehabilitation_cert</summary>
    public Task<ApickResult> RequestNpsRehabilitationCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsRehabilitationCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_pension_tax_cert</summary>
    public Task<ApickResult> RequestNpsPensionTaxCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsPensionTaxCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_pension_payment_cert</summary>
    public Task<ApickResult> RequestNpsPensionPaymentCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsPensionPaymentCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_member_cert</summary>
    public Task<ApickResult> RequestNpsMemberCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsMemberCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_paid_cert</summary>
    public Task<ApickResult> RequestNpsPaidCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsPaidCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_contribution_unpaid_cert</summary>
    public Task<ApickResult> RequestNpsContributionUnpaidCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsContributionUnpaidCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_driving_license</summary>
    public Task<ApickResult> RequestDrivingLicenseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestDrivingLicense", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_driving_license_valid</summary>
    public Task<ApickResult> RequestDrivingLicenseValidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestDrivingLicenseValid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_health_checkup</summary>
    public Task<ApickResult> RequestHealthCheckupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHealthCheckup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cash_receipt_deduction</summary>
    public Task<ApickResult> RequestCashReceiptDeductionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCashReceiptDeduction", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tax_return_history</summary>
    public Task<ApickResult> RequestTaxReturnHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTaxReturnHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_income_amount_cert</summary>
    public Task<ApickResult> RequestIncomeAmountCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIncomeAmountCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pension_credit_cert</summary>
    public Task<ApickResult> RequestPensionCreditCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPensionCreditCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_fact_cert</summary>
    public Task<ApickResult> RequestFactCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFactCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tax_clearance_cert</summary>
    public Task<ApickResult> RequestTaxClearanceCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTaxClearanceCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_income_cert_bundle</summary>
    public Task<ApickResult> RequestIncomeCertBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIncomeCertBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_business_cert_bundle</summary>
    public Task<ApickResult> RequestBusinessCertBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBusinessCertBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_business_registration_cert</summary>
    public Task<ApickResult> RequestBusinessRegistrationCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBusinessRegistrationCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vat_tax_base_cert</summary>
    public Task<ApickResult> RequestVatTaxBaseCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVatTaxBaseCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_financial_statement_cert</summary>
    public Task<ApickResult> RequestFinancialStatementCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFinancialStatementCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_closure_cert</summary>
    public Task<ApickResult> RequestClosureCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestClosureCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_resident_registration</summary>
    public Task<ApickResult> RequestResidentRegistrationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestResidentRegistration", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_resident_registration_cho</summary>
    public Task<ApickResult> RequestResidentRegistrationChoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestResidentRegistrationCho", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_gov24_bundle</summary>
    public Task<ApickResult> RequestGov24BundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestGov24Bundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_register_doc</summary>
    public Task<ApickResult> RequestVehicleRegisterDocAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleRegisterDoc", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_bundle</summary>
    public Task<ApickResult> RequestNpsBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hometax_bundle</summary>
    public Task<ApickResult> RequestHometaxBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHometaxBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hometax_biz_bundle</summary>
    public Task<ApickResult> RequestHometaxBizBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHometaxBizBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_license_info</summary>
    public Task<ApickResult> RequestEfineLicenseInfoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineLicenseInfo", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_penalty_points</summary>
    public Task<ApickResult> RequestEfinePenaltyPointsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfinePenaltyPoints", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_license_suspension</summary>
    public Task<ApickResult> RequestEfineLicenseSuspensionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineLicenseSuspension", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_license_incapacity</summary>
    public Task<ApickResult> RequestEfineLicenseIncapacityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineLicenseIncapacity", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_international_license</summary>
    public Task<ApickResult> RequestEfineInternationalLicenseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineInternationalLicense", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_muin_list</summary>
    public Task<ApickResult> RequestEfineMuinListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineMuinList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_fine_unpaid</summary>
    public Task<ApickResult> RequestEfineFineUnpaidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineFineUnpaid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_fine_paid</summary>
    public Task<ApickResult> RequestEfineFinePaidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineFinePaid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_penalty_unpaid</summary>
    public Task<ApickResult> RequestEfinePenaltyUnpaidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfinePenaltyUnpaid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_penalty_paid</summary>
    public Task<ApickResult> RequestEfinePenaltyPaidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfinePenaltyPaid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_violation_check</summary>
    public Task<ApickResult> RequestEfineViolationCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineViolationCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_accident_confirm</summary>
    public Task<ApickResult> RequestEfineAccidentConfirmAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineAccidentConfirm", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_efine_bundle</summary>
    public Task<ApickResult> RequestEfineBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEfineBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_employment_insurance_burden</summary>
    public Task<ApickResult> RequestEmploymentInsuranceBurdenAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEmploymentInsuranceBurden", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_gwangju_water_bill</summary>
    public Task<ApickResult> RequestGwangjuWaterBillAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestGwangjuWaterBill", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tech_cert_verify</summary>
    public Task<ApickResult> RequestTechCertVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTechCertVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_social_insurance_workplace</summary>
    public Task<ApickResult> RequestSocialInsuranceWorkplaceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestSocialInsuranceWorkplace", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhis_premium_status</summary>
    public Task<ApickResult> RequestNhisPremiumStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhisPremiumStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_accident_free_7y</summary>
    public Task<ApickResult> RequestAccidentFree7yAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestAccidentFree7y", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_franchise_sales_total</summary>
    public Task<ApickResult> RequestFranchiseSalesTotalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFranchiseSalesTotal", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_biz_purchase_total</summary>
    public Task<ApickResult> RequestBizPurchaseTotalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBizPurchaseTotal", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_consumer_usage_total</summary>
    public Task<ApickResult> RequestConsumerUsageTotalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestConsumerUsageTotal", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_standard_pay_history</summary>
    public Task<ApickResult> RequestStandardPayHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestStandardPayHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_passport_status</summary>
    public Task<ApickResult> RequestPassportStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPassportStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_passport_history</summary>
    public Task<ApickResult> RequestPassportHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPassportHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_scrape</summary>
    public Task<ApickResult> WebScrapeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webScrape", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_reader</summary>
    public Task<ApickResult> WebReaderAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webReader", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_map</summary>
    public Task<ApickResult> WebMapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webMap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_links</summary>
    public Task<ApickResult> WebLinksAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webLinks", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_metadata</summary>
    public Task<ApickResult> WebMetadataAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webMetadata", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_sitemap</summary>
    public Task<ApickResult> WebSitemapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webSitemap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_parse_pdf</summary>
    public Task<ApickResult> WebParsePdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webParsePdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_diff</summary>
    public Task<ApickResult> WebDiffAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webDiff", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_extract</summary>
    public Task<ApickResult> WebExtractAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webExtract", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_site_search</summary>
    public Task<ApickResult> WebSiteSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webSiteSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_search</summary>
    public Task<ApickResult> WebSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_crawl</summary>
    public Task<ApickResult> WebCrawlAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webCrawl", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_batch_scrape</summary>
    public Task<ApickResult> WebBatchScrapeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webBatchScrape", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/price_watch</summary>
    public Task<ApickResult> PriceWatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("priceWatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/subsidy_program</summary>
    public Task<ApickResult> SubsidyProgramAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("subsidyProgram", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/company_news</summary>
    public Task<ApickResult> CompanyNewsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("companyNews", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/realestate_news</summary>
    public Task<ApickResult> RealestateNewsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("realestateNews", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/web_jobs/status</summary>
    public Task<ApickResult> GetWebJobAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("getWebJob", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_llmstxt</summary>
    public Task<ApickResult> WebLlmstxtAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webLlmstxt", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_research</summary>
    public Task<ApickResult> WebResearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webResearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/scrape</summary>
    public Task<ApickResult> FirecrawlScrapeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlScrape", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/map</summary>
    public Task<ApickResult> FirecrawlMapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlMap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/crawl</summary>
    public Task<ApickResult> FirecrawlCrawlAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlCrawl", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/search</summary>
    public Task<ApickResult> FirecrawlSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/batch/scrape</summary>
    public Task<ApickResult> FirecrawlBatchScrapeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlBatchScrape", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v1/extract</summary>
    public Task<ApickResult> FirecrawlExtractAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlExtract", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/jina/search</summary>
    public Task<ApickResult> JinaSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jinaSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v2/llmstxt</summary>
    public Task<ApickResult> FirecrawlLlmstxtAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlLlmstxt", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/v2/deep-research</summary>
    public Task<ApickResult> FirecrawlDeepResearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("firecrawlDeepResearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/r</summary>
    public Task<ApickResult> JinaReaderPostAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jinaReaderPost", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/deepsearch/v1/chat/completions</summary>
    public Task<ApickResult> JinaDeepSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jinaDeepSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/public_price</summary>
    public Task<ApickResult> PublicPriceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("publicPrice", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_address</summary>
    public Task<ApickResult> CourtAuctionAddressAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionAddress", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_estimate</summary>
    public Task<ApickResult> CourtAuctionEstimateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionEstimate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_stats</summary>
    public Task<ApickResult> CourtAuctionStatsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionStats", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_market</summary>
    public Task<ApickResult> CourtAuctionMarketAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionMarket", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_rights</summary>
    public Task<ApickResult> CourtAuctionRightsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionRights", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_report</summary>
    public Task<ApickResult> CourtAuctionReportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionReport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_ai</summary>
    public Task<ApickResult> CourtAuctionAiAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionAi", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_bid_calc</summary>
    public Task<ApickResult> CourtAuctionBidCalcAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionBidCalc", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_batch</summary>
    public Task<ApickResult> CourtAuctionBatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionBatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_brief</summary>
    public Task<ApickResult> CourtAuctionBriefAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionBrief", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_recommend</summary>
    public Task<ApickResult> CourtAuctionRecommendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionRecommend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_compare</summary>
    public Task<ApickResult> CourtAuctionCompareAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionCompare", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_investment</summary>
    public Task<ApickResult> CourtAuctionInvestmentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionInvestment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_market_report</summary>
    public Task<ApickResult> CourtAuctionMarketReportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionMarketReport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geocode</summary>
    public Task<ApickResult> GeocodeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geocode", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_pro</summary>
    public Task<ApickResult> BizSearchProAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchPro", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_marketing</summary>
    public Task<ApickResult> BizSearchMarketingAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchMarketing", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_mobile</summary>
    public Task<ApickResult> BizSearchMobileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchMobile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_email</summary>
    public Task<ApickResult> BizSearchEmailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchEmail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_seller</summary>
    public Task<ApickResult> BizSearchSellerAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchSeller", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_fresh</summary>
    public Task<ApickResult> BizSearchFreshAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchFresh", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_closed</summary>
    public Task<ApickResult> BizSearchClosedAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchClosed", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_food</summary>
    public Task<ApickResult> BizSearchFoodAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchFood", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_cafe</summary>
    public Task<ApickResult> BizSearchCafeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchCafe", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_medical</summary>
    public Task<ApickResult> BizSearchMedicalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchMedical", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_beauty</summary>
    public Task<ApickResult> BizSearchBeautyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchBeauty", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_academy</summary>
    public Task<ApickResult> BizSearchAcademyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchAcademy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_factory</summary>
    public Task<ApickResult> BizSearchFactoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchFactory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_it</summary>
    public Task<ApickResult> BizSearchItAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchIt", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_construction</summary>
    public Task<ApickResult> BizSearchConstructionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchConstruction", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_realty</summary>
    public Task<ApickResult> BizSearchRealtyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchRealty", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_region</summary>
    public Task<ApickResult> BizSearchRegionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchRegion", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_nearby</summary>
    public Task<ApickResult> BizSearchNearbyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchNearby", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_scale</summary>
    public Task<ApickResult> BizSearchScaleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchScale", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_finance</summary>
    public Task<ApickResult> BizSearchFinanceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchFinance", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_venture</summary>
    public Task<ApickResult> BizSearchVentureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchVenture", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_procurement</summary>
    public Task<ApickResult> BizSearchProcurementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchProcurement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search_stats</summary>
    public Task<ApickResult> BizSearchStatsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearchStats", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_package_lead</summary>
    public Task<ApickResult> BizPackageLeadAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizPackageLead", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_package_company</summary>
    public Task<ApickResult> BizPackageCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizPackageCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_package_region</summary>
    public Task<ApickResult> BizPackageRegionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizPackageRegion", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_bulk_match</summary>
    public Task<ApickResult> BizBulkMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizBulkMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_address_history</summary>
    public Task<ApickResult> BizAddressHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizAddressHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_workforce</summary>
    public Task<ApickResult> BizWorkforceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizWorkforce", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_bid_profile</summary>
    public Task<ApickResult> BizBidProfileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizBidProfile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_change_feed</summary>
    public Task<ApickResult> BizChangeFeedAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizChangeFeed", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_data_file</summary>
    public Task<ApickResult> BizDataFileAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizDataFile", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_vin</summary>
    public Task<ApickResult> VehicleVinAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleVin", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_maintenance_kit</summary>
    public Task<ApickResult> VehicleMaintenanceKitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleMaintenanceKit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_intel</summary>
    public Task<ApickResult> IpIntelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipIntel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_basic</summary>
    public Task<ApickResult> RequestFamilyCertBasicAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertBasic", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_family</summary>
    public Task<ApickResult> RequestFamilyCertFamilyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertFamily", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_marriage</summary>
    public Task<ApickResult> RequestFamilyCertMarriageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertMarriage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_basic_detail</summary>
    public Task<ApickResult> RequestFamilyCertBasicDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertBasicDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_family_detail</summary>
    public Task<ApickResult> RequestFamilyCertFamilyDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertFamilyDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_marriage_detail</summary>
    public Task<ApickResult> RequestFamilyCertMarriageDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertMarriageDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_adoption</summary>
    public Task<ApickResult> RequestFamilyCertAdoptionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertAdoption", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_adoption_detail</summary>
    public Task<ApickResult> RequestFamilyCertAdoptionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertAdoptionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_full_adoption</summary>
    public Task<ApickResult> RequestFamilyCertFullAdoptionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertFullAdoption", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_full_adoption_detail</summary>
    public Task<ApickResult> RequestFamilyCertFullAdoptionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertFullAdoptionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhis_payment_certificate</summary>
    public Task<ApickResult> RequestNhisPaymentCertificateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhisPaymentCertificate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_withholding_submit_history</summary>
    public Task<ApickResult> RequestWithholdingSubmitHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWithholdingSubmitHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wage_income_statement</summary>
    public Task<ApickResult> RequestWageIncomeStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWageIncomeStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_owner_verify</summary>
    public Task<ApickResult> RequestVehicleOwnerVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleOwnerVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_immigration_fact_cert</summary>
    public Task<ApickResult> RequestImmigrationFactCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestImmigrationFactCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhis_bundle</summary>
    public Task<ApickResult> RequestNhisBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhisBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_family_cert_bundle</summary>
    public Task<ApickResult> RequestFamilyCertBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestFamilyCertBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_cert_bundle</summary>
    public Task<ApickResult> RequestNpsCertBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsCertBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nps_insolvency_bundle</summary>
    public Task<ApickResult> RequestNpsInsolvencyBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNpsInsolvencyBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_driver_hiring_check</summary>
    public Task<ApickResult> RequestPkgDriverHiringCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgDriverHiringCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_career_verification</summary>
    public Task<ApickResult> RequestPkgCareerVerificationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgCareerVerification", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_year_end_tax_check</summary>
    public Task<ApickResult> RequestPkgYearEndTaxCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgYearEndTaxCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_personal_rehabilitation_check</summary>
    public Task<ApickResult> RequestPkgPersonalRehabilitationCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgPersonalRehabilitationCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_business_loan_check</summary>
    public Task<ApickResult> RequestPkgBusinessLoanCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgBusinessLoanCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_business_closure_check</summary>
    public Task<ApickResult> RequestPkgBusinessClosureCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgBusinessClosureCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_rental_eligibility_check</summary>
    public Task<ApickResult> RequestPkgRentalEligibilityCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgRentalEligibilityCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_traffic_accident_check</summary>
    public Task<ApickResult> RequestPkgTrafficAccidentCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgTrafficAccidentCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_healthcare_check</summary>
    public Task<ApickResult> RequestPkgHealthcareCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgHealthcareCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_vat_filing_check</summary>
    public Task<ApickResult> RequestPkgVatFilingCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgVatFilingCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_franchise_sales_check</summary>
    public Task<ApickResult> RequestPkgFranchiseSalesCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgFranchiseSalesCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_counterparty_docs_check</summary>
    public Task<ApickResult> RequestPkgCounterpartyDocsCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgCounterpartyDocsCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_vehicle_total_check</summary>
    public Task<ApickResult> VehicleTotalCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleTotalCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pkg_realestate_total_check</summary>
    public Task<ApickResult> RealestateTotalCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("realestateTotalCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/threat_ip_check</summary>
    public Task<ApickResult> ThreatIpCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("threatIpCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/threat_wallet_check</summary>
    public Task<ApickResult> ThreatWalletCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("threatWalletCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/threat_phone_check</summary>
    public Task<ApickResult> ThreatPhoneCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("threatPhoneCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/threat_ip_list</summary>
    public Task<ApickResult> ThreatIpListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("threatIpList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_threat</summary>
    public Task<ApickResult> IpThreatAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipThreat", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_threat/bulk</summary>
    public Task<ApickResult> IpThreatBulkAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipThreatBulk", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_threat/feed</summary>
    public Task<ApickResult> IpThreatFeedAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipThreatFeed", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_ai_analysis (auto)</summary>
    public Task<ApickResult> RegistryAiAnalysisAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryAiAnalysis", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_realestate_ai (auto)</summary>
    public Task<ApickResult> RegistryRealestateAiAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryRealestateAi", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_rights_ai/request</summary>
    public Task<ApickResult> CourtAuctionRightsAiRequestAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionRightsAiRequest", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_rights_ai/result (auto)</summary>
    public Task<ApickResult> CourtAuctionRightsAiResultAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionRightsAiResult", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_rights_ai (auto)</summary>
    public Task<ApickResult> CourtAuctionRightsAiAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionRightsAi", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_total_ai/request</summary>
    public Task<ApickResult> CourtAuctionTotalAiRequestAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionTotalAiRequest", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_total_ai/result (auto)</summary>
    public Task<ApickResult> CourtAuctionTotalAiResultAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionTotalAiResult", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/court_auction_total_ai (auto)</summary>
    public Task<ApickResult> CourtAuctionTotalAiAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("courtAuctionTotalAi", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_financial_trend</summary>
    public Task<ApickResult> DartFinancialTrendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartFinancialTrend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_ownership</summary>
    public Task<ApickResult> DartOwnershipAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartOwnership", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/dart_company_report</summary>
    public Task<ApickResult> DartCompanyReportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("dartCompanyReport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_risk</summary>
    public Task<ApickResult> RegistryRiskAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryRisk", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/lease_safety_check</summary>
    public Task<ApickResult> LeaseSafetyCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("leaseSafetyCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/counterparty_compliance_report</summary>
    public Task<ApickResult> CounterpartyComplianceReportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("counterpartyComplianceReport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/naver_rank</summary>
    public Task<ApickResult> NaverRankAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("naverRank", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/job_postings</summary>
    public Task<ApickResult> JobPostingsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jobPostings", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/hiring_signal</summary>
    public Task<ApickResult> HiringSignalAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("hiringSignal", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/used_car_price</summary>
    public Task<ApickResult> UsedCarPriceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("usedCarPrice", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/car_market_trend</summary>
    public Task<ApickResult> CarMarketTrendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("carMarketTrend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/apt_school</summary>
    public Task<ApickResult> AptSchoolAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("aptSchool", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/commercial_zone</summary>
    public Task<ApickResult> CommercialZoneAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("commercialZone", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/auction_insight</summary>
    public Task<ApickResult> AuctionInsightAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("auctionInsight", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ (auto)</summary>
    public Task<ApickResult> CallApiAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("callApi", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhis_premium_arrears_check</summary>
    public Task<ApickResult> RequestNhisPremiumArrearsCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhisPremiumArrearsCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_status_check</summary>
    public Task<ApickResult> RequestVehicleStatusCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleStatusCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_commercial_check</summary>
    public Task<ApickResult> RequestVehicleCommercialCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleCommercialCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_vin_match</summary>
    public Task<ApickResult> RequestVehicleVinMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleVinMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_inspection_due</summary>
    public Task<ApickResult> RequestVehicleInspectionDueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleInspectionDue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_lien_check</summary>
    public Task<ApickResult> RequestVehicleLienCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleLienCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_tax_check</summary>
    public Task<ApickResult> RequestVehicleTaxCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleTaxCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_insurance_check</summary>
    public Task<ApickResult> RequestVehicleInsuranceCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleInsuranceCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_tuning_check</summary>
    public Task<ApickResult> RequestVehicleTuningCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleTuningCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_total_loss_check</summary>
    public Task<ApickResult> RequestVehicleTotalLossCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleTotalLossCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_local_tax_arrears_check</summary>
    public Task<ApickResult> RequestLocalTaxArrearsCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLocalTaxArrearsCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_landlord_tax_arrears_check</summary>
    public Task<ApickResult> RequestLandlordTaxArrearsCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLandlordTaxArrearsCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_building_owner_match</summary>
    public Task<ApickResult> RequestBuildingOwnerMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBuildingOwnerMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/registry_case_status</summary>
    public Task<ApickResult> RegistryCaseStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("registryCaseStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/sanctions_screening</summary>
    public Task<ApickResult> SanctionsScreeningAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("sanctionsScreening", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_population</summary>
    public Task<ApickResult> GeoIntelPopulationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelPopulation", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_household</summary>
    public Task<ApickResult> GeoIntelHouseholdAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelHousehold", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_company</summary>
    public Task<ApickResult> GeoIntelCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_boundary</summary>
    public Task<ApickResult> GeoIntelBoundaryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelBoundary", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_transcoord</summary>
    public Task<ApickResult> GeoIntelTranscoordAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelTranscoord", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_reverse</summary>
    public Task<ApickResult> GeoIntelReverseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelReverse", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_living_pop</summary>
    public Task<ApickResult> GeoIntelLivingPopAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelLivingPop", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_living_pop_district</summary>
    public Task<ApickResult> GeoIntelLivingPopDistrictAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelLivingPopDistrict", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_est_sales</summary>
    public Task<ApickResult> GeoIntelEstSalesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelEstSales", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_intel_subway_flow</summary>
    public Task<ApickResult> GeoIntelSubwayFlowAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoIntelSubwayFlow", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_density</summary>
    public Task<ApickResult> BizDensityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizDensity", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_industry_mix</summary>
    public Task<ApickResult> BizIndustryMixAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizIndustryMix", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_open_close</summary>
    public Task<ApickResult> BizOpenCloseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizOpenClose", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_competitors</summary>
    public Task<ApickResult> BizCompetitorsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizCompetitors", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_vacancy_scan</summary>
    public Task<ApickResult> BizVacancyScanAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizVacancyScan", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_status_lookup</summary>
    public Task<ApickResult> BizStatusLookupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizStatusLookup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_survival_stats</summary>
    public Task<ApickResult> BizSurvivalStatsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSurvivalStats", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_compare</summary>
    public Task<ApickResult> BizCompareAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizCompare", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_heat_grid</summary>
    public Task<ApickResult> BizHeatGridAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizHeatGrid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_new_stores</summary>
    public Task<ApickResult> BizNewStoresAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizNewStores", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/auction_location_brief</summary>
    public Task<ApickResult> AuctionLocationBriefAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("auctionLocationBrief", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_area_check</summary>
    public Task<ApickResult> BuildingAreaCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingAreaCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/land_zoning_check</summary>
    public Task<ApickResult> LandZoningCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("landZoningCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_seismic_check</summary>
    public Task<ApickResult> BuildingSeismicCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingSeismicCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_parking_elevator_check</summary>
    public Task<ApickResult> BuildingParkingElevatorCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingParkingElevatorCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/account_holder_match</summary>
    public Task<ApickResult> AccountHolderMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("accountHolderMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_profile_autofill</summary>
    public Task<ApickResult> BuildingProfileAutofillAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingProfileAutofill", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_invoice_ready</summary>
    public Task<ApickResult> BizInvoiceReadyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizInvoiceReady", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_registry_summary</summary>
    public Task<ApickResult> BizRegistrySummaryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizRegistrySummary", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_monthly_sales_estimate</summary>
    public Task<ApickResult> BizMonthlySalesEstimateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizMonthlySalesEstimate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_page_diff_check</summary>
    public Task<ApickResult> WebPageDiffCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webPageDiffCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/jeonse_ratio_check</summary>
    public Task<ApickResult> JeonseRatioCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("jeonseRatioCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_density_check</summary>
    public Task<ApickResult> BizDensityCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizDensityCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vin_decode_check</summary>
    public Task<ApickResult> VinDecodeCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vinDecodeCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/tire_size_match</summary>
    public Task<ApickResult> TireSizeMatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("tireSizeMatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/webhook_signature_verify</summary>
    public Task<ApickResult> WebhookSignatureVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webhookSignatureVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/business_doc_valid</summary>
    public Task<ApickResult> BusinessDocValidAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("businessDocValid", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/doc_struct_ready</summary>
    public Task<ApickResult> DocStructReadyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("docStructReady", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/doc_schema_extract</summary>
    public Task<ApickResult> DocSchemaExtractAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("docSchemaExtract", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/contract_clause_extract</summary>
    public Task<ApickResult> ContractClauseExtractAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("contractClauseExtract", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/text_translate</summary>
    public Task<ApickResult> TextTranslateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("textTranslate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/text_embedding</summary>
    public Task<ApickResult> TextEmbeddingAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("textEmbedding", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/apt_price_trend</summary>
    public Task<ApickResult> AptPriceTrendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("aptPriceTrend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seoul_poptime_report</summary>
    public Task<ApickResult> SeoulPoptimeReportAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seoulPoptimeReport", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seoul_pop_compare</summary>
    public Task<ApickResult> SeoulPopCompareAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seoulPopCompare", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seoul_pop_trend</summary>
    public Task<ApickResult> SeoulPopTrendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seoulPopTrend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_age_structure</summary>
    public Task<ApickResult> GeoAgeStructureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAgeStructure", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_extinction_index</summary>
    public Task<ApickResult> GeoExtinctionIndexAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoExtinctionIndex", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seoul_subway_crowd_check</summary>
    public Task<ApickResult> SeoulSubwayCrowdCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seoulSubwayCrowdCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seoul_pop_evening_check</summary>
    public Task<ApickResult> SeoulPopEveningCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seoulPopEveningCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_open_close_check</summary>
    public Task<ApickResult> BizOpenCloseCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizOpenCloseCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_survival_check</summary>
    public Task<ApickResult> BizSurvivalCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSurvivalCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_vacancy_check</summary>
    public Task<ApickResult> BizVacancyCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizVacancyCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_status_check</summary>
    public Task<ApickResult> BizStatusCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizStatusCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_area_compare</summary>
    public Task<ApickResult> BizAreaCompareAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizAreaCompare", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_new_stores_check</summary>
    public Task<ApickResult> BizNewStoresCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizNewStoresCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/toll_fare</summary>
    public Task<ApickResult> TollFareAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("tollFare", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/charging_station</summary>
    public Task<ApickResult> ChargingStationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("chargingStation", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/corp_outline_lookup</summary>
    public Task<ApickResult> CorpOutlineLookupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("corpOutlineLookup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_license_lookup</summary>
    public Task<ApickResult> BizLicenseLookupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizLicenseLookup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/bid_contract_lookup</summary>
    public Task<ApickResult> BidContractLookupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bidContractLookup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_geo_basic</summary>
    public Task<ApickResult> IpGeoBasicAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipGeoBasic", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_geo_detail</summary>
    public Task<ApickResult> IpGeoDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipGeoDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_asn</summary>
    public Task<ApickResult> IpAsnAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipAsn", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_isp</summary>
    public Task<ApickResult> IpIspAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipIsp", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_domain</summary>
    public Task<ApickResult> IpDomainAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipDomain", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_connection_type</summary>
    public Task<ApickResult> IpConnectionTypeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipConnectionType", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_network</summary>
    public Task<ApickResult> IpNetworkAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipNetwork", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_geo_confidence</summary>
    public Task<ApickResult> IpGeoConfidenceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipGeoConfidence", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_eu_check</summary>
    public Task<ApickResult> IpEuCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipEuCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_company</summary>
    public Task<ApickResult> IpCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_vpn_check</summary>
    public Task<ApickResult> IpVpnCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipVpnCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_proxy_check</summary>
    public Task<ApickResult> IpProxyCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipProxyCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_hosting_check</summary>
    public Task<ApickResult> IpHostingCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipHostingCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_tor_check</summary>
    public Task<ApickResult> IpTorCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipTorCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_anonymous</summary>
    public Task<ApickResult> IpAnonymousAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipAnonymous", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_risk_score</summary>
    public Task<ApickResult> IpRiskScoreAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipRiskScore", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_region_policy</summary>
    public Task<ApickResult> IpRegionPolicyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipRegionPolicy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_bot_likelihood</summary>
    public Task<ApickResult> IpBotLikelihoodAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipBotLikelihood", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_geo_batch</summary>
    public Task<ApickResult> IpGeoBatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipGeoBatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/image-generation/quote</summary>
    public Task<ApickResult> ImageQuoteAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("imageQuote", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/doc_struct</summary>
    public Task<ApickResult> DocStructAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("docStruct", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/transfer_1won</summary>
    public Task<ApickResult> Transfer1wonAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("transfer1won", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/account_realname</summary>
    public Task<ApickResult> AccountRealnameAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("accountRealname", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/bank_code</summary>
    public Task<ApickResult> BankCodeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bankCode", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/seomin_loan_products</summary>
    public Task<ApickResult> SeominLoanProductsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("seominLoanProducts", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/fund_products</summary>
    public Task<ApickResult> FundProductsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("fundProducts", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/disclosure_info</summary>
    public Task<ApickResult> DisclosureInfoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("disclosureInfo", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/stock_issuance</summary>
    public Task<ApickResult> StockIssuanceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("stockIssuance", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/governance_disclosure</summary>
    public Task<ApickResult> GovernanceDisclosureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("governanceDisclosure", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/market_other_disclosure</summary>
    public Task<ApickResult> MarketOtherDisclosureAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("marketOtherDisclosure", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/retirement_pension_products</summary>
    public Task<ApickResult> RetirementPensionProductsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("retirementPensionProducts", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/variable_insurance_products</summary>
    public Task<ApickResult> VariableInsuranceProductsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("variableInsuranceProducts", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/market_statistics</summary>
    public Task<ApickResult> MarketStatisticsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("marketStatistics", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/derivative_statistics</summary>
    public Task<ApickResult> DerivativeStatisticsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("derivativeStatistics", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/trade_fx_rate</summary>
    public Task<ApickResult> TradeFxRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("tradeFxRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/rent_loan_rate</summary>
    public Task<ApickResult> RentLoanRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("rentLoanRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/rent_loan_rate_by_segment</summary>
    public Task<ApickResult> RentLoanRateBySegmentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("rentLoanRateBySegment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/u_loan_rate</summary>
    public Task<ApickResult> ULoanRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("uLoanRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/mortgage_sales_by_region</summary>
    public Task<ApickResult> MortgageSalesByRegionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("mortgageSalesByRegion", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/corp_financial_statements</summary>
    public Task<ApickResult> CorpFinancialStatementsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("corpFinancialStatements", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/loan_interest_rate</summary>
    public Task<ApickResult> LoanInterestRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("loanInterestRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/intl_interest_rate</summary>
    public Task<ApickResult> IntlInterestRateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("intlInterestRate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card/1</summary>
    public Task<ApickResult> IdentiCard1Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCard1", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card/2</summary>
    public Task<ApickResult> IdentiCard2Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCard2", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card/3</summary>
    public Task<ApickResult> IdentiCard3Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCard3", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card/4</summary>
    public Task<ApickResult> IdentiCard4Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCard4", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card/5</summary>
    public Task<ApickResult> IdentiCard5Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCard5", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card_image/1</summary>
    public Task<ApickResult> IdentiCardImage1Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCardImage1", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card_image/2</summary>
    public Task<ApickResult> IdentiCardImage2Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCardImage2", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card_image/3</summary>
    public Task<ApickResult> IdentiCardImage3Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCardImage3", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card_image/4</summary>
    public Task<ApickResult> IdentiCardImage4Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCardImage4", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/identi_card_image/5</summary>
    public Task<ApickResult> IdentiCardImage5Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("identiCardImage5", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/name_rrn_auth</summary>
    public Task<ApickResult> NameRrnAuthAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("nameRrnAuth", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/payment_card_ocr</summary>
    public Task<ApickResult> PaymentCardOcrAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("paymentCardOcr", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr_identi1</summary>
    public Task<ApickResult> OcrIdenti1Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocrIdenti1", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr_identi2</summary>
    public Task<ApickResult> OcrIdenti2Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocrIdenti2", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr_identi3</summary>
    public Task<ApickResult> OcrIdenti3Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocrIdenti3", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr_identi4</summary>
    public Task<ApickResult> OcrIdenti4Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocrIdenti4", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ocr_identi5</summary>
    public Task<ApickResult> OcrIdenti5Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ocrIdenti5", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/land_rt_price</summary>
    public Task<ApickResult> LandRtPriceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("landRtPrice", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pccc</summary>
    public Task<ApickResult> RequestPcccAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPccc", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/get_car_flooding</summary>
    public Task<ApickResult> GetCarFloodingAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("getCarFlooding", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/get_car_scrap</summary>
    public Task<ApickResult> GetCarScrapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("getCarScrap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_parts</summary>
    public Task<ApickResult> VehiclePartsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehicleParts", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_part</summary>
    public Task<ApickResult> VehiclePartAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehiclePart", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/vehicle_part_fit</summary>
    public Task<ApickResult> VehiclePartFitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("vehiclePartFit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/email_risk_batch</summary>
    public Task<ApickResult> EmailRiskBatchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("emailRiskBatch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/check_spam_number</summary>
    public Task<ApickResult> CheckSpamNumberAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("checkSpamNumber", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/info</summary>
    public Task<ApickResult> InfoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("info", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/debarred_company</summary>
    public Task<ApickResult> DebarredCompanyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("debarredCompany", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/land_info</summary>
    public Task<ApickResult> LandInfoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("landInfo", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/tax_cert_verify</summary>
    public Task<ApickResult> TaxCertVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("taxCertVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/tax_invoice_third_party_check</summary>
    public Task<ApickResult> TaxInvoiceThirdPartyCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("taxInvoiceThirdPartyCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/std_price_commercial</summary>
    public Task<ApickResult> StdPriceCommercialAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("stdPriceCommercial", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/building_std_value</summary>
    public Task<ApickResult> BuildingStdValueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("buildingStdValue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/house_market_value</summary>
    public Task<ApickResult> HouseMarketValueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("houseMarketValue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/property_trade_cases</summary>
    public Task<ApickResult> PropertyTradeCasesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("propertyTradeCases", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_site_score</summary>
    public Task<ApickResult> GeoSiteScoreAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoSiteScore", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/geo_address_cleanup</summary>
    public Task<ApickResult> GeoAddressCleanupAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("geoAddressCleanup", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_building_register</summary>
    public Task<ApickResult> RequestBuildingRegisterAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBuildingRegister", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cash_receipt_issue</summary>
    public Task<ApickResult> RequestCashReceiptIssueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCashReceiptIssue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cash_receipt_cancel</summary>
    public Task<ApickResult> RequestCashReceiptCancelAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCashReceiptCancel", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cash_receipt_amend</summary>
    public Task<ApickResult> RequestCashReceiptAmendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCashReceiptAmend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cash_receipt_list</summary>
    public Task<ApickResult> RequestCashReceiptListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCashReceiptList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_income_by_payer</summary>
    public Task<ApickResult> RequestIncomeByPayerAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIncomeByPayer", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_income_data_check</summary>
    public Task<ApickResult> RequestIncomeDataCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIncomeDataCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tax_payment_history</summary>
    public Task<ApickResult> RequestTaxPaymentHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTaxPaymentHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_account_list</summary>
    public Task<ApickResult> RequestKbAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_transaction_history</summary>
    public Task<ApickResult> RequestKbTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_account_list</summary>
    public Task<ApickResult> RequestKbBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_transaction_history</summary>
    public Task<ApickResult> RequestKbBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_account_list</summary>
    public Task<ApickResult> RequestIbkAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_transaction_history</summary>
    public Task<ApickResult> RequestIbkTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_account_list</summary>
    public Task<ApickResult> RequestIbkBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_transaction_history</summary>
    public Task<ApickResult> RequestIbkBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_account_list</summary>
    public Task<ApickResult> RequestHanaAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_transaction_history</summary>
    public Task<ApickResult> RequestHanaTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_account_list</summary>
    public Task<ApickResult> RequestHanaBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_transaction_history</summary>
    public Task<ApickResult> RequestHanaBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_account_list</summary>
    public Task<ApickResult> RequestNhAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_transaction_history</summary>
    public Task<ApickResult> RequestNhTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_account_detail</summary>
    public Task<ApickResult> RequestKbAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_account_detail</summary>
    public Task<ApickResult> RequestKbBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_account_detail</summary>
    public Task<ApickResult> RequestIbkAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_account_detail</summary>
    public Task<ApickResult> RequestIbkBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_account_detail</summary>
    public Task<ApickResult> RequestHanaAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_account_detail</summary>
    public Task<ApickResult> RequestHanaBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_account_detail</summary>
    public Task<ApickResult> RequestNhAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_transfer_limit</summary>
    public Task<ApickResult> RequestKbTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_transfer_limit</summary>
    public Task<ApickResult> RequestKbBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_transfer_limit</summary>
    public Task<ApickResult> RequestIbkTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_transfer_limit</summary>
    public Task<ApickResult> RequestIbkBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_transfer_limit</summary>
    public Task<ApickResult> RequestHanaTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_transfer_limit</summary>
    public Task<ApickResult> RequestHanaBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_transfer_limit</summary>
    public Task<ApickResult> RequestNhTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_passbook_copy</summary>
    public Task<ApickResult> RequestKbPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_passbook_copy</summary>
    public Task<ApickResult> RequestKbBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_passbook_copy</summary>
    public Task<ApickResult> RequestIbkPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_passbook_copy</summary>
    public Task<ApickResult> RequestIbkBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_passbook_copy</summary>
    public Task<ApickResult> RequestHanaPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_passbook_copy</summary>
    public Task<ApickResult> RequestHanaBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_passbook_copy</summary>
    public Task<ApickResult> RequestNhPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_bank_bundle</summary>
    public Task<ApickResult> RequestKbBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kb_biz_bank_bundle</summary>
    public Task<ApickResult> RequestKbBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_bank_bundle</summary>
    public Task<ApickResult> RequestIbkBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_bank_bundle</summary>
    public Task<ApickResult> RequestIbkBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_bank_bundle</summary>
    public Task<ApickResult> RequestHanaBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_bank_bundle</summary>
    public Task<ApickResult> RequestHanaBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_account_list</summary>
    public Task<ApickResult> RequestShinhanBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_transaction_history</summary>
    public Task<ApickResult> RequestShinhanBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_account_detail</summary>
    public Task<ApickResult> RequestShinhanBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_passbook_copy</summary>
    public Task<ApickResult> RequestShinhanBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_bank_bundle</summary>
    public Task<ApickResult> RequestShinhanBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_bank_bundle</summary>
    public Task<ApickResult> RequestNhBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_transfer_limit</summary>
    public Task<ApickResult> RequestShinhanBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_transfer_limit</summary>
    public Task<ApickResult> RequestWooriBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_transfer_limit</summary>
    public Task<ApickResult> RequestNhBizTransferLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizTransferLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_bccard_biz_card_limit</summary>
    public Task<ApickResult> RequestBccardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBccardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_card_limit</summary>
    public Task<ApickResult> RequestShinhancardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_card_limit</summary>
    public Task<ApickResult> RequestHanacardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_card_limit</summary>
    public Task<ApickResult> RequestHanaBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_card_limit</summary>
    public Task<ApickResult> RequestWooriBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_card_limit</summary>
    public Task<ApickResult> RequestShinhanBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_card_list</summary>
    public Task<ApickResult> RequestLottecardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_transaction_history</summary>
    public Task<ApickResult> RequestLottecardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_card_limit</summary>
    public Task<ApickResult> RequestLottecardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_samsungcard_biz_card_list</summary>
    public Task<ApickResult> RequestSamsungcardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestSamsungcardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_samsungcard_biz_transaction_history</summary>
    public Task<ApickResult> RequestSamsungcardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestSamsungcardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_samsungcard_biz_card_limit</summary>
    public Task<ApickResult> RequestSamsungcardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestSamsungcardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_card_list</summary>
    public Task<ApickResult> RequestWooricardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_transaction_history</summary>
    public Task<ApickResult> RequestWooricardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_card_limit</summary>
    public Task<ApickResult> RequestWooricardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_card_list</summary>
    public Task<ApickResult> RequestNhcardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_transaction_history</summary>
    public Task<ApickResult> RequestNhcardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_card_limit</summary>
    public Task<ApickResult> RequestNhcardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hyundaicard_biz_card_list</summary>
    public Task<ApickResult> RequestHyundaicardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHyundaicardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hyundaicard_biz_transaction_history</summary>
    public Task<ApickResult> RequestHyundaicardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHyundaicardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hyundaicard_biz_card_limit</summary>
    public Task<ApickResult> RequestHyundaicardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHyundaicardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_account_list</summary>
    public Task<ApickResult> RequestWooriBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_transaction_history</summary>
    public Task<ApickResult> RequestWooriBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_account_detail</summary>
    public Task<ApickResult> RequestWooriBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_account_list</summary>
    public Task<ApickResult> RequestNhBizAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_transaction_history</summary>
    public Task<ApickResult> RequestNhBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_card_list</summary>
    public Task<ApickResult> RequestKbcardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_card_limit</summary>
    public Task<ApickResult> RequestKbcardBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_card_detail</summary>
    public Task<ApickResult> RequestKbcardBizCardDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizCardDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_transaction_history</summary>
    public Task<ApickResult> RequestKbcardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestKbcardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_statement</summary>
    public Task<ApickResult> RequestKbcardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_next_payment</summary>
    public Task<ApickResult> RequestKbcardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_overdue</summary>
    public Task<ApickResult> RequestKbcardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestKbcardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_kbcard_biz_slip_history</summary>
    public Task<ApickResult> RequestKbcardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestKbcardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_statement</summary>
    public Task<ApickResult> RequestHanacardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_next_payment</summary>
    public Task<ApickResult> RequestHanacardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_overdue</summary>
    public Task<ApickResult> RequestHanacardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestHanacardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_slip_history</summary>
    public Task<ApickResult> RequestHanacardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_statement</summary>
    public Task<ApickResult> RequestShinhancardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_next_payment</summary>
    public Task<ApickResult> RequestShinhancardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_overdue</summary>
    public Task<ApickResult> RequestShinhancardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestShinhancardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_slip_history</summary>
    public Task<ApickResult> RequestShinhancardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_statement</summary>
    public Task<ApickResult> RequestLottecardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_next_payment</summary>
    public Task<ApickResult> RequestLottecardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_overdue</summary>
    public Task<ApickResult> RequestLottecardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestLottecardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_slip_history</summary>
    public Task<ApickResult> RequestLottecardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_statement</summary>
    public Task<ApickResult> RequestWooricardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_next_payment</summary>
    public Task<ApickResult> RequestWooricardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_overdue</summary>
    public Task<ApickResult> RequestWooricardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestWooricardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_slip_history</summary>
    public Task<ApickResult> RequestWooricardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_statement</summary>
    public Task<ApickResult> RequestNhcardBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_next_payment</summary>
    public Task<ApickResult> RequestNhcardBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_overdue</summary>
    public Task<ApickResult> RequestNhcardBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_monthly_usage</summary>
    public Task<ApickResult> RequestNhcardBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_slip_history</summary>
    public Task<ApickResult> RequestNhcardBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestHanacardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestShinhancardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_lottecard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestLottecardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLottecardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wooricard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestWooricardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooricardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nhcard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestNhcardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhcardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_bccard_biz_transaction_detail</summary>
    public Task<ApickResult> RequestBccardBizTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBccardBizTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_wetax_history</summary>
    public Task<ApickResult> RequestWetaxHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWetaxHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_account_detail</summary>
    public Task<ApickResult> RequestNhBizAccountDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizAccountDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_passbook_copy</summary>
    public Task<ApickResult> RequestNhBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_passbook_copy</summary>
    public Task<ApickResult> RequestWooriBizPassbookCopyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizPassbookCopy", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_foreign_account_list</summary>
    public Task<ApickResult> RequestNhBizForeignAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizForeignAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_loan_account_list</summary>
    public Task<ApickResult> RequestNhBizLoanAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizLoanAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_foreign_account_list</summary>
    public Task<ApickResult> RequestWooriBizForeignAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizForeignAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_loan_account_list</summary>
    public Task<ApickResult> RequestWooriBizLoanAccountListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizLoanAccountList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_nh_biz_bank_bundle</summary>
    public Task<ApickResult> RequestNhBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestNhBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_bank_bundle</summary>
    public Task<ApickResult> RequestWooriBizBankBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizBankBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_bccard_biz_card_list</summary>
    public Task<ApickResult> RequestBccardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBccardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_bccard_biz_transaction_history</summary>
    public Task<ApickResult> RequestBccardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBccardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_card_list</summary>
    public Task<ApickResult> RequestShinhancardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhancard_biz_transaction_history</summary>
    public Task<ApickResult> RequestShinhancardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhancardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_corporate_loan_check</summary>
    public Task<ApickResult> RequestPkgCorporateLoanCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgCorporateLoanCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_phone_sale_check</summary>
    public Task<ApickResult> RequestPkgPhoneSaleCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgPhoneSaleCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_phone_recycle_check</summary>
    public Task<ApickResult> RequestPkgPhoneRecycleCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgPhoneRecycleCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_rental_customer_check</summary>
    public Task<ApickResult> RequestPkgRentalCustomerCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgRentalCustomerCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_rental_install_check</summary>
    public Task<ApickResult> RequestPkgRentalInstallCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgRentalInstallCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_seller_onboarding_check</summary>
    public Task<ApickResult> RequestPkgSellerOnboardingCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgSellerOnboardingCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_pkg_rental_biz_check</summary>
    public Task<ApickResult> RequestPkgRentalBizCheckAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPkgRentalBizCheck", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/scourt_case</summary>
    public Task<ApickResult> ScourtCaseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("scourtCase", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_card_list</summary>
    public Task<ApickResult> RequestHanaBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hana_biz_card_transaction_history</summary>
    public Task<ApickResult> RequestHanaBizCardTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanaBizCardTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_card_list</summary>
    public Task<ApickResult> RequestHanacardBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_hanacard_biz_transaction_history</summary>
    public Task<ApickResult> RequestHanacardBizTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHanacardBizTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_card_list</summary>
    public Task<ApickResult> RequestShinhanBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_shinhan_biz_card_transaction_history</summary>
    public Task<ApickResult> RequestShinhanBizCardTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestShinhanBizCardTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_woori_biz_card_list</summary>
    public Task<ApickResult> RequestWooriBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestWooriBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_card_list</summary>
    public Task<ApickResult> RequestIbkBizCardListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizCardList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_card_limit</summary>
    public Task<ApickResult> RequestIbkBizCardLimitAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizCardLimit", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_card_transaction_history</summary>
    public Task<ApickResult> RequestIbkBizCardTransactionHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizCardTransactionHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_card_transaction_detail</summary>
    public Task<ApickResult> RequestIbkBizCardTransactionDetailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizCardTransactionDetail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_monthly_usage</summary>
    public Task<ApickResult> RequestIbkBizMonthlyUsageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizMonthlyUsage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_next_payment</summary>
    public Task<ApickResult> RequestIbkBizNextPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizNextPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_statement</summary>
    public Task<ApickResult> RequestIbkBizStatementAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizStatement", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_overdue</summary>
    public Task<ApickResult> RequestIbkBizOverdueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizOverdue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_slip_history</summary>
    public Task<ApickResult> RequestIbkBizSlipHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizSlipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_ibk_biz_transit_history</summary>
    public Task<ApickResult> RequestIbkBizTransitHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIbkBizTransitHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_local_tax_payment</summary>
    public Task<ApickResult> RequestLocalTaxPaymentAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLocalTaxPayment", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_police_penalty</summary>
    public Task<ApickResult> RequestPolicePenaltyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPolicePenalty", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_mortgage_loan</summary>
    public Task<ApickResult> RequestMortgageLoanAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestMortgageLoan", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_housing_refund_balance</summary>
    public Task<ApickResult> RequestHousingRefundBalanceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHousingRefundBalance", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_housing_pension_balance</summary>
    public Task<ApickResult> RequestHousingPensionBalanceAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHousingPensionBalance", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_housing_loan_stage</summary>
    public Task<ApickResult> RequestHousingLoanStageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHousingLoanStage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_mortgage_application</summary>
    public Task<ApickResult> RequestMortgageApplicationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestMortgageApplication", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_parking_fine_target</summary>
    public Task<ApickResult> RequestParkingFineTargetAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestParkingFineTarget", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_confirm_verify</summary>
    public Task<ApickResult> RequestConfirmVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestConfirmVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_power_bill</summary>
    public Task<ApickResult> RequestPowerBillAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestPowerBill", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_military_service_cert</summary>
    public Task<ApickResult> RequestMilitaryServiceCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestMilitaryServiceCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_driver_career_cert</summary>
    public Task<ApickResult> RequestDriverCareerCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestDriverCareerCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_local_tax_clearance_cert</summary>
    public Task<ApickResult> RequestLocalTaxClearanceCertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLocalTaxClearanceCert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_building_register_cho</summary>
    public Task<ApickResult> RequestBuildingRegisterChoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBuildingRegisterCho", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_land_register</summary>
    public Task<ApickResult> RequestLandRegisterAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLandRegister", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_cadastral_map</summary>
    public Task<ApickResult> RequestCadastralMapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestCadastralMap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_forest_map</summary>
    public Task<ApickResult> RequestForestMapAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestForestMap", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tax_return_pdf</summary>
    public Task<ApickResult> RequestTaxReturnPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTaxReturnPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_business_sales</summary>
    public Task<ApickResult> RequestBusinessSalesAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBusinessSales", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_business_purchase</summary>
    public Task<ApickResult> RequestBusinessPurchaseAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestBusinessPurchase", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_sales_list</summary>
    public Task<ApickResult> RequestEtaxSalesListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxSalesList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_purchase_list</summary>
    public Task<ApickResult> RequestEtaxPurchaseListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxPurchaseList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_sales_summary</summary>
    public Task<ApickResult> RequestEtaxSalesSummaryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxSalesSummary", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_purchase_summary</summary>
    public Task<ApickResult> RequestEtaxPurchaseSummaryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxPurchaseSummary", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_stats</summary>
    public Task<ApickResult> RequestEtaxStatsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxStats", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_client_list</summary>
    public Task<ApickResult> RequestEtaxClientListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxClientList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_item_list</summary>
    public Task<ApickResult> RequestEtaxItemListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxItemList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_issue</summary>
    public Task<ApickResult> RequestEtaxIssueAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxIssue", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_amend</summary>
    public Task<ApickResult> RequestEtaxAmendAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxAmend", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_etax_status</summary>
    public Task<ApickResult> RequestEtaxStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestEtaxStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_vehicle_history</summary>
    public Task<ApickResult> RequestVehicleHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestVehicleHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_income_bundle</summary>
    public Task<ApickResult> RequestIncomeBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestIncomeBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_tax_bundle</summary>
    public Task<ApickResult> RequestTaxBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestTaxBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_housing_bundle</summary>
    public Task<ApickResult> RequestHousingBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestHousingBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/req_license_bundle</summary>
    public Task<ApickResult> RequestLicenseBundleAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("requestLicenseBundle", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/kras_report_jobs</summary>
    public Task<ApickResult> KrasReportJobsCreateAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("krasReportJobsCreate", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/kras_report_jobs/status</summary>
    public Task<ApickResult> KrasReportJobsStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("krasReportJobsStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/kras_report_jobs/pdf (auto)</summary>
    public Task<ApickResult> KrasReportJobsPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("krasReportJobsPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/iros_monitor</summary>
    public Task<ApickResult> IrosMonitorRegisterAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("irosMonitorRegister", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/iros_monitor/status</summary>
    public Task<ApickResult> IrosMonitorStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("irosMonitorStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/iros_monitor/changed</summary>
    public Task<ApickResult> IrosMonitorChangedAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("irosMonitorChanged", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/iros_monitor/list</summary>
    public Task<ApickResult> IrosMonitorListAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("irosMonitorList", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/biz_search</summary>
    public Task<ApickResult> BizSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("bizSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/reverse_ip</summary>
    public Task<ApickResult> ReverseIpAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("reverseIp", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/ip_history</summary>
    public Task<ApickResult> IpHistoryAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("ipHistory", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/url_html</summary>
    public Task<ApickResult> UrlHtmlAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("urlHtml", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/url_similarity</summary>
    public Task<ApickResult> UrlSimilarityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("urlSimilarity", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/google_lens_search</summary>
    public Task<ApickResult> GoogleLensSearchAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("googleLensSearch", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/crawl_youtube</summary>
    public Task<ApickResult> CrawlYoutubeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("crawlYoutube", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/url_to_markdown</summary>
    public Task<ApickResult> UrlToMarkdownAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("urlToMarkdown", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/web_capture_extract</summary>
    public Task<ApickResult> WebCaptureExtractAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("webCaptureExtract", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/stt</summary>
    public Task<ApickResult> SttAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("stt", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/voice_change (auto)</summary>
    public Task<ApickResult> VoiceChangeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("voiceChange", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/face_blur (auto)</summary>
    public Task<ApickResult> FaceBlurAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("faceBlur", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pdf_to_docx (auto)</summary>
    public Task<ApickResult> PdfToDocxAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("pdfToDocx", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pdf_to_image (auto)</summary>
    public Task<ApickResult> PdfToImageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("pdfToImage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/pdf_merge (auto)</summary>
    public Task<ApickResult> PdfMergeAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("pdfMerge", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/docx_to_pdf (auto)</summary>
    public Task<ApickResult> DocxToPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("docxToPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/file_convert (auto)</summary>
    public Task<ApickResult> FileConvertAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("fileConvert", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/hwp_to_pdf (auto)</summary>
    public Task<ApickResult> HwpToPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("hwpToPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/file_to_markdown</summary>
    public Task<ApickResult> FileToMarkdownAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("fileToMarkdown", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/file_convert/formats</summary>
    public Task<ApickResult> FileConvertFormatsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("fileConvertFormats", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/base64_to_image (auto)</summary>
    public Task<ApickResult> Base64ToImageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("base64ToImage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/set_watermark (auto)</summary>
    public Task<ApickResult> SetWatermarkAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("setWatermark", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/get_watermark</summary>
    public Task<ApickResult> GetWatermarkAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("getWatermark", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/draw_watermark_pdf (auto)</summary>
    public Task<ApickResult> DrawWatermarkPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("drawWatermarkPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/draw_watermark_image (auto)</summary>
    public Task<ApickResult> DrawWatermarkImageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("drawWatermarkImage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/remove_watermark_image (auto)</summary>
    public Task<ApickResult> RemoveWatermarkImageAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("removeWatermarkImage", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/remove_watermark_pdf (auto)</summary>
    public Task<ApickResult> RemoveWatermarkPdfAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("removeWatermarkPdf", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/remove_watermark_video (auto)</summary>
    public Task<ApickResult> RemoveWatermarkVideoAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("removeWatermarkVideo", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/nsfw_detection</summary>
    public Task<ApickResult> NsfwDetectionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("nsfwDetection", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/image_similarity</summary>
    public Task<ApickResult> ImageSimilarityAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("imageSimilarity", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/video_to_mp3 (auto)</summary>
    public Task<ApickResult> VideoToMp3Async(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("videoToMp3", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/extract_video_thumbnail (auto)</summary>
    public Task<ApickResult> ExtractVideoThumbnailAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("extractVideoThumbnail", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/word_cloud (auto)</summary>
    public Task<ApickResult> WordCloudAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("wordCloud", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/face_detection</summary>
    public Task<ApickResult> FaceDetectionAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("faceDetection", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/kyc_verify</summary>
    public Task<ApickResult> KycVerifyAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("kycVerify", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/models</summary>
    public Task<ApickResult> LlmModelsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("llmModels", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/chat</summary>
    public Task<ApickResult> LlmChatAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("llmChat", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/image-generation/jobs/{job_id}</summary>
    public Task<ApickResult> ImageBatchStatusAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("imageBatchStatus", parameters, idempotencyKey, cancellationToken);

    /// <summary>GET /rest/image-generation/jobs/{job_id}/images/{index} (auto)</summary>
    public Task<ApickResult> ImageBatchResultAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("imageBatchResult", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/sessions/create</summary>
    public Task<ApickResult> LlmSessionsAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("llmSessions", parameters, idempotencyKey, cancellationToken);

    /// <summary>POST /rest/llm/text_pronunciation</summary>
    public Task<ApickResult> TextPronunciationAsync(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => CallAsync("textPronunciation", parameters, idempotencyKey, cancellationToken);
}
