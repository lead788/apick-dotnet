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
}
