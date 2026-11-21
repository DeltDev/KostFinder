import { defineMessages, type MessageDescriptor } from "react-intl";

export const publicKostMessages = defineMessages({
  // Shared labels
  commonAll: {
    id: "publicKosts.common.all",
    defaultMessage: "Semua",
  },
  commonRetry: {
    id: "publicKosts.common.retry",
    defaultMessage: "Coba Lagi",
  },
  commonReset: {
    id: "publicKosts.common.reset",
    defaultMessage: "Reset",
  },
  commonResetAllFilters: {
    id: "publicKosts.common.resetAllFilters",
    defaultMessage: "Reset Semua Filter",
  },
  commonStartingFrom: {
    id: "publicKosts.common.startingFrom",
    defaultMessage: "Mulai dari",
  },
  commonPerMonthShort: {
    id: "publicKosts.common.perMonthShort",
    defaultMessage: "/ bln",
  },
  commonPerMonth: {
    id: "publicKosts.common.perMonth",
    defaultMessage: "/ bulan",
  },
  commonRoomsFull: {
    id: "publicKosts.common.roomsFull",
    defaultMessage: "Kamar Penuh",
  },
  commonFull: {
    id: "publicKosts.common.full",
    defaultMessage: "Penuh",
  },
  commonKostImageAlt: {
    id: "publicKosts.common.kostImageAlt",
    defaultMessage: "Kost",
  },

  // Kost types
  typeMale: {
    id: "publicKosts.type.male",
    defaultMessage: "Putra",
  },
  typeFemale: {
    id: "publicKosts.type.female",
    defaultMessage: "Putri",
  },
  typeMixed: {
    id: "publicKosts.type.mixed",
    defaultMessage: "Campur",
  },
  typeAllTypes: {
    id: "publicKosts.type.allTypes",
    defaultMessage: "Semua Tipe",
  },
  typeUnknown: {
    id: "publicKosts.type.unknown",
    defaultMessage: "Lainnya",
  },

  // Legacy kost list
  listTitle: {
    id: "publicKosts.list.title",
    defaultMessage: "Daftar Kost Rekomendasi",
  },
  listGridView: {
    id: "publicKosts.list.gridView",
    defaultMessage: "Katalog Grid",
  },
  listSplitView: {
    id: "publicKosts.list.splitView",
    defaultMessage: "Split View",
  },
  listMapView: {
    id: "publicKosts.list.mapView",
    defaultMessage: "Peta Lokasi",
  },
  listEmptyTitle: {
    id: "publicKosts.list.emptyTitle",
    defaultMessage: "Tidak ada kost yang cocok",
  },
  listEmptyDescription: {
    id: "publicKosts.list.emptyDescription",
    defaultMessage:
      "Coba kurangi filter jarak, ubah rentang harga, atau reset pencarian untuk melihat seluruh pilihan hunian di sekitar Formulatrix.",
  },
  listMapAreaTitle: {
    id: "publicKosts.list.mapAreaTitle",
    defaultMessage: "Kost di Area Peta",
  },

  // Kost card
  cardElectricityIncluded: {
    id: "publicKosts.card.electricityIncluded",
    defaultMessage: "Listrik Termasuk",
  },
  cardElectricityToken: {
    id: "publicKosts.card.electricityToken",
    defaultMessage: "Token Mandiri",
  },
  cardWaterIncluded: {
    id: "publicKosts.card.waterIncluded",
    defaultMessage: "Air Bersih Termasuk",
  },
  cardWaterPaid: {
    id: "publicKosts.card.waterPaid",
    defaultMessage: "Air Bayar",
  },

  // Filter bar
  filterSearchPlaceholder: {
    id: "publicKosts.filter.searchPlaceholder",
    defaultMessage:
      "Cari nama kost atau jalan (misal: Argomulyo, Soekarno Hatta)...",
  },
  filterClearSearch: {
    id: "publicKosts.filter.clearSearch",
    defaultMessage: "Hapus pencarian",
  },
  filterDetail: {
    id: "publicKosts.filter.detailFilter",
    defaultMessage: "Filter Detail",
  },
  filterTypeLabel: {
    id: "publicKosts.filter.typeLabel",
    defaultMessage: "Tipe Kost:",
  },
  filterDistanceLabel: {
    id: "publicKosts.filter.distanceLabel",
    defaultMessage: "Jarak ke Kantor:",
  },
  filterPopularFacilities: {
    id: "publicKosts.filter.popularFacilities",
    defaultMessage: "Fasilitas Populer",
  },
  filterSortLabel: {
    id: "publicKosts.filter.sortLabel",
    defaultMessage: "Urutkan Berdasarkan:",
  },

  // Sort options
  sortDistanceAsc: {
    id: "publicKosts.sort.distanceAsc",
    defaultMessage: "Jarak Terdekat",
  },
  sortPriceAsc: {
    id: "publicKosts.sort.priceAsc",
    defaultMessage: "Harga Terendah",
  },
  sortPriceDesc: {
    id: "publicKosts.sort.priceDesc",
    defaultMessage: "Harga Tertinggi",
  },
  sortAvailableDesc: {
    id: "publicKosts.sort.availableDesc",
    defaultMessage: "Kamar Terbanyak",
  },
  sortDistanceAscDescription: {
    id: "publicKosts.sort.distanceAscDescription",
    defaultMessage: "Urutkan dari jarak paling dekat ke kantor pilihan",
  },
  sortPriceAscDescription: {
    id: "publicKosts.sort.priceAscDescription",
    defaultMessage: "Urutkan dari biaya sewa bulanan paling murah",
  },
  sortPriceDescDescription: {
    id: "publicKosts.sort.priceDescDescription",
    defaultMessage: "Urutkan dari biaya sewa bulanan paling tinggi",
  },
  sortAvailableDescDescription: {
    id: "publicKosts.sort.availableDescDescription",
    defaultMessage: "Urutkan dari sisa kamar kosong terbanyak",
  },

  // Filter dialog
  filterDialogTitle: {
    id: "publicKosts.filterDialog.title",
    defaultMessage: "Filter Hunian Kost",
  },
  filterDialogOfficeFallback: {
    id: "publicKosts.filterDialog.officeFallback",
    defaultMessage: "kantor",
  },
  filterDialogOfficeFallbackCapitalized: {
    id: "publicKosts.filterDialog.officeFallbackCapitalized",
    defaultMessage: "Kantor",
  },
  filterDialogOccupantType: {
    id: "publicKosts.filterDialog.occupantType",
    defaultMessage: "Tipe Penghuni",
  },
  filterDialogSelectOccupantType: {
    id: "publicKosts.filterDialog.selectOccupantType",
    defaultMessage: "Pilih tipe penghuni",
  },
  filterDialogSelectDistance: {
    id: "publicKosts.filterDialog.selectDistance",
    defaultMessage: "Pilih batas jarak",
  },
  filterDialogDistanceAll: {
    id: "publicKosts.filterDialog.distanceAll",
    defaultMessage: "Semua Jarak (Bebas)",
  },
  filterDialogCustom: {
    id: "publicKosts.filterDialog.custom",
    defaultMessage: "Kustom",
  },
  filterDialogCustomDistancePlaceholder: {
    id: "publicKosts.filterDialog.customDistancePlaceholder",
    defaultMessage: "Masukkan batas jarak",
  },
  filterDialogMaxPrice: {
    id: "publicKosts.filterDialog.maxPrice",
    defaultMessage: "Maksimal Harga Sewa per Bulan",
  },
  filterDialogSelectPrice: {
    id: "publicKosts.filterDialog.selectPrice",
    defaultMessage: "Pilih batas harga",
  },
  filterDialogPriceFree: {
    id: "publicKosts.filterDialog.priceFree",
    defaultMessage: "Bebas",
  },
  filterDialogCustomPricePlaceholder: {
    id: "publicKosts.filterDialog.customPricePlaceholder",
    defaultMessage: "Masukkan batas harga",
  },
  filterDialogOnlyAvailable: {
    id: "publicKosts.filterDialog.onlyAvailable",
    defaultMessage: "Hanya tampilkan kost dengan kamar kosong",
  },
  filterDialogFacilities: {
    id: "publicKosts.filterDialog.facilities",
    defaultMessage: "Fasilitas",
  },
  filterDialogNoFacilities: {
    id: "publicKosts.filterDialog.noFacilities",
    defaultMessage: "Tidak ada fasilitas ditemukan.",
  },
  filterDialogApply: {
    id: "publicKosts.filterDialog.apply",
    defaultMessage: "Terapkan Filter",
  },
  filterDialogCategoryRoom: {
    id: "publicKosts.filterDialog.categoryRoom",
    defaultMessage: "Fasilitas Kamar",
  },
  filterDialogCategoryShared: {
    id: "publicKosts.filterDialog.categoryShared",
    defaultMessage: "Fasilitas Bersama",
  },
  filterDialogCategoryEnvironment: {
    id: "publicKosts.filterDialog.categoryEnvironment",
    defaultMessage: "Keamanan & Lingkungan",
  },
  filterDialogCategoryPolicy: {
    id: "publicKosts.filterDialog.categoryPolicy",
    defaultMessage: "Peraturan & Ketentuan",
  },

  // Sort dialog
  sortDialogTitle: {
    id: "publicKosts.sortDialog.title",
    defaultMessage: "Urutkan Kost",
  },
  sortDialogDescription: {
    id: "publicKosts.sortDialog.description",
    defaultMessage: "Pilih cara pengurutan tampilan daftar hunian kost.",
  },
  sortDialogApply: {
    id: "publicKosts.sortDialog.apply",
    defaultMessage: "Terapkan",
  },

  // Map preview
  mapPreviewTitle: {
    id: "publicKosts.mapPreview.title",
    defaultMessage: "Peta Sebaran Kost Sekitar Formulatrix",
  },
  mapPreviewOpenGoogleMaps: {
    id: "publicKosts.mapPreview.openGoogleMaps",
    defaultMessage: "Buka Google Maps",
  },
  mapPreviewOfficeAddress: {
    id: "publicKosts.mapPreview.officeAddress",
    defaultMessage: "Jl. Soekarno-Hatta (Titik Acuan)",
  },
  mapPreviewClose: {
    id: "publicKosts.mapPreview.closePreview",
    defaultMessage: "Tutup preview",
  },
  mapPreviewChatOwner: {
    id: "publicKosts.mapPreview.chatOwner",
    defaultMessage: "Chat Pemilik",
  },
  mapPreviewLegendOffice: {
    id: "publicKosts.mapPreview.legendOffice",
    defaultMessage: "Kantor Formulatrix (Titik Acuan)",
  },
  mapPreviewLegendKost: {
    id: "publicKosts.mapPreview.legendKost",
    defaultMessage: "Pin Lokasi Kost",
  },
  mapPreviewLegendHint: {
    id: "publicKosts.mapPreview.legendHint",
    defaultMessage: "Klik pin harga untuk melihat detail dan rute riil",
  },

  // Explorer map
  mapClosePanel: {
    id: "publicKosts.map.closePanel",
    defaultMessage: "Tutup Panel",
  },
  mapOpenPanel: {
    id: "publicKosts.map.openPanel",
    defaultMessage: "Buka Panel",
  },
  mapClosePanelShortcut: {
    id: "publicKosts.map.closePanelShortcut",
    defaultMessage: "Tutup Panel (Ctrl+B)",
  },
  mapOpenPanelShortcut: {
    id: "publicKosts.map.openPanelShortcut",
    defaultMessage: "Buka Panel (Ctrl+B)",
  },
  mapRemoveRoute: {
    id: "publicKosts.map.removeRoute",
    defaultMessage: "Hapus Rute",
  },
  mapCenterToOffice: {
    id: "publicKosts.map.centerToOffice",
    defaultMessage: "Pusatkan ke Kantor",
  },
  mapOpenInGoogleMaps: {
    id: "publicKosts.map.openInGoogleMaps",
    defaultMessage: "Buka di Google Maps",
  },
  mapOfficeSelectedHint: {
    id: "publicKosts.map.officeSelectedHint",
    defaultMessage: "Kantor terpilih untuk perhitungan jarak hunian",
  },
  mapOfficeSelectHint: {
    id: "publicKosts.map.officeSelectHint",
    defaultMessage: "Klik untuk memilih kantor ini",
  },

  // Sidebar header
  sidebarCloseSidebarShortcut: {
    id: "publicKosts.sidebar.closeSidebarShortcut",
    defaultMessage: "Tutup Sidebar (Ctrl+B)",
  },
  sidebarOfficeLoading: {
    id: "publicKosts.sidebar.officeLoading",
    defaultMessage: "Memuat kantor...",
  },
  sidebarOfficePlaceholder: {
    id: "publicKosts.sidebar.officePlaceholder",
    defaultMessage: "Pilih kantor...",
  },
  sidebarOfficeNotFound: {
    id: "publicKosts.sidebar.officeNotFound",
    defaultMessage: "Kantor tidak ditemukan.",
  },
  sidebarOfficeGroup: {
    id: "publicKosts.sidebar.officeGroup",
    defaultMessage: "Kantor Formulatrix",
  },
  sidebarSearchPlaceholder: {
    id: "publicKosts.sidebar.searchPlaceholder",
    defaultMessage: "Cari nama atau alamat kost...",
  },
  sidebarSort: {
    id: "publicKosts.sidebar.sort",
    defaultMessage: "Urutkan",
  },
  sidebarAdvancedFilter: {
    id: "publicKosts.sidebar.advancedFilter",
    defaultMessage: "Filter Lanjutan",
  },
  sidebarAvailableRooms: {
    id: "publicKosts.sidebar.availableRooms",
    defaultMessage: "Kamar Kosong",
  },
  sidebarResetAll: {
    id: "publicKosts.sidebar.resetAll",
    defaultMessage: "Reset Semua",
  },

  // Sidebar list
  sidebarListErrorTitle: {
    id: "publicKosts.sidebarList.errorTitle",
    defaultMessage: "Gagal Memuat Daftar Kost",
  },
  sidebarListErrorDescription: {
    id: "publicKosts.sidebarList.errorDescription",
    defaultMessage:
      "Terjadi kendala saat menghubungi server. Silakan coba kembali.",
  },
  sidebarListEmptyTitle: {
    id: "publicKosts.sidebarList.emptyTitle",
    defaultMessage: "Tidak Ada Kost yang Cocok",
  },
  sidebarListEmptyDescription: {
    id: "publicKosts.sidebarList.emptyDescription",
    defaultMessage:
      "Coba sesuaikan kata kunci pencarian atau ubah pengaturan filter hunian Anda.",
  },
  sidebarListLoadingMore: {
    id: "publicKosts.sidebarList.loadingMore",
    defaultMessage: "Memuat kost lainnya...",
  },
  sidebarListLoadMore: {
    id: "publicKosts.sidebarList.loadMore",
    defaultMessage: "Muat lebih banyak",
  },
  sidebarListAllShown: {
    id: "publicKosts.sidebarList.allShown",
    defaultMessage: "Semua kost sudah ditampilkan.",
  },

  // Sidebar detail
  detailBackToList: {
    id: "publicKosts.detail.backToList",
    defaultMessage: "Kembali ke daftar",
  },
  detailUpdating: {
    id: "publicKosts.detail.updating",
    defaultMessage: "Memperbarui...",
  },
  detailLoadErrorTitle: {
    id: "publicKosts.detail.loadErrorTitle",
    defaultMessage: "Gagal memuat detail kost",
  },
  detailLoadErrorDescription: {
    id: "publicKosts.detail.loadErrorDescription",
    defaultMessage: "Terjadi kendala saat memuat data lengkap kost.",
  },
  detailNoPhotos: {
    id: "publicKosts.detail.noPhotos",
    defaultMessage: "Foto kost belum tersedia",
  },
  detailOwnerFallback: {
    id: "publicKosts.detail.ownerFallback",
    defaultMessage: "Pemilik Kost",
  },
  detailNew: {
    id: "publicKosts.detail.new",
    defaultMessage: "Baru",
  },
  detailAbout: {
    id: "publicKosts.detail.about",
    defaultMessage: "Tentang Kost",
  },
  detailFacilities: {
    id: "publicKosts.detail.facilities",
    defaultMessage: "Fasilitas Hunian",
  },
  detailViewFullPage: {
    id: "publicKosts.detail.viewFullPage",
    defaultMessage: "Lihat Halaman Lengkap",
  },
  detailRoomOptions: {
    id: "publicKosts.detail.roomOptions",
    defaultMessage: "Pilihan Kamar",
  },
  detailReviewsTab: {
    id: "publicKosts.detail.reviewsTab",
    defaultMessage: "Ulasan",
  },
  detailNoRooms: {
    id: "publicKosts.detail.noRooms",
    defaultMessage: "Belum ada tipe kamar yang didaftarkan untuk kost ini.",
  },
  detailAvailableRoomTypes: {
    id: "publicKosts.detail.availableRoomTypes",
    defaultMessage: "Tipe kamar tersedia",
  },
  detailReviewsLoadErrorTitle: {
    id: "publicKosts.detail.reviewsLoadErrorTitle",
    defaultMessage: "Gagal memuat ulasan",
  },
  detailReviewsLoadErrorDescription: {
    id: "publicKosts.detail.reviewsLoadErrorDescription",
    defaultMessage: "Terjadi kendala saat memuat data ulasan.",
  },
  detailNoReviews: {
    id: "publicKosts.detail.noReviews",
    defaultMessage: "Kost ini belum memiliki ulasan dari penghuni.",
  },
  detailWriteReview: {
    id: "publicKosts.detail.writeReview",
    defaultMessage: "Tulis Ulasan",
  },
  detailFirstReview: {
    id: "publicKosts.detail.firstReview",
    defaultMessage: "Jadilah yang pertama memberikan ulasan untuk kost ini!",
  },
  detailResidentFallback: {
    id: "publicKosts.detail.residentFallback",
    defaultMessage: "Penghuni Kost",
  },
  detailReviewPhotoAlt: {
    id: "publicKosts.detail.reviewPhotoAlt",
    defaultMessage: "Foto ulasan",
  },
  detailLoadingMoreReviews: {
    id: "publicKosts.detail.loadingMoreReviews",
    defaultMessage: "Memuat ulasan lainnya...",
  },
  detailLoadMore: {
    id: "publicKosts.detail.loadMore",
    defaultMessage: "Muat lebih banyak",
  },
  detailAllReviewsShown: {
    id: "publicKosts.detail.allReviewsShown",
    defaultMessage: "Semua ulasan sudah ditampilkan.",
  },
  detailCleanliness: {
    id: "publicKosts.detail.cleanliness",
    defaultMessage: "Kebersihan",
  },
  detailSafety: {
    id: "publicKosts.detail.safety",
    defaultMessage: "Keamanan",
  },
});

export const publicKostValueMessages = {
  listResultSummary: {
    id: "publicKosts.list.resultSummary",
    defaultMessage: "{shown} dari {total} properti",
  },
  listOpenGallery: {
    id: "publicKosts.list.openGallery",
    defaultMessage: "Lihat galeri foto {name}",
  },
  mobileListButton: {
    id: "publicKosts.mobileListButton",
    defaultMessage: "Lihat Daftar Kost ({count})",
  },
  cardDistanceMeters: {
    id: "publicKosts.card.distanceMeters",
    defaultMessage: "{distance, number} m ke kantor",
  },
  cardDistanceKilometers: {
    id: "publicKosts.card.distanceKilometers",
    defaultMessage: "{distance} km ke kantor",
  },
  cardRoomsAvailable: {
    id: "publicKosts.card.roomsAvailable",
    defaultMessage: "{count} Kamar Tersedia",
  },
  cardWhatsAppMessage: {
    id: "publicKosts.card.whatsappMessage",
    defaultMessage:
      "Halo, saya ingin menanyakan ketersediaan kamar di {kostName} (informasi dari Formulatrix Kost Finder). Apakah masih ada kamar kosong? Terima kasih.",
  },
  commonRoomsAvailable: {
    id: "publicKosts.common.roomsAvailable",
    defaultMessage: "{count} kamar kosong",
  },
  commonMoreItems: {
    id: "publicKosts.common.moreItems",
    defaultMessage: "+{count} lainnya",
  },
  commonPhotoAlt: {
    id: "publicKosts.common.photoAlt",
    defaultMessage: "Foto {index}",
  },
  filterLessThanKm: {
    id: "publicKosts.filter.lessThanKm",
    defaultMessage: "< {km} km",
  },
  filterFoundResults: {
    id: "publicKosts.filter.foundResults",
    defaultMessage:
      "Ditemukan <strong>{count}</strong> kost sesuai kriteria",
  },
  filterDialogDescription: {
    id: "publicKosts.filterDialog.description",
    defaultMessage: "Sesuaikan kriteria pencarian di sekitar {office}.",
  },
  filterDialogMaxDistance: {
    id: "publicKosts.filterDialog.maxDistance",
    defaultMessage: "Maksimal Jarak ke {office}",
  },
  filterDialogDistanceOption: {
    id: "publicKosts.filterDialog.distanceOption",
    defaultMessage: "≤ {km} km",
  },
  filterDialogPriceOption: {
    id: "publicKosts.filterDialog.priceOption",
    defaultMessage: "≤ {price}",
  },
  mapPreviewDistanceToOffice: {
    id: "publicKosts.mapPreview.distanceToOffice",
    defaultMessage: "{distance, number} m ke Formulatrix",
  },
  mapPreviewAvailableRoomsShort: {
    id: "publicKosts.mapPreview.availableRoomsShort",
    defaultMessage: "{count} kam",
  },
  mapPreviewWhatsAppMessage: {
    id: "publicKosts.mapPreview.whatsappMessage",
    defaultMessage:
      "Halo, saya ingin menanyakan info kamar di {kostName} dari Formulatrix Kost Finder.",
  },
  mapRouteLabel: {
    id: "publicKosts.map.routeLabel",
    defaultMessage:
      "Rute: <strong>{kostName}</strong> ({distance}{durationSuffix})",
  },
  mapRouteDuration: {
    id: "publicKosts.map.routeDuration",
    defaultMessage: " • ~{duration}",
  },
  mapCenterToOfficeNamed: {
    id: "publicKosts.map.centerToOfficeNamed",
    defaultMessage: "Pusatkan ke {officeName}",
  },
  mapDistanceToOffice: {
    id: "publicKosts.map.distanceToOffice",
    defaultMessage: "{distance} ke {officeName}",
  },
  sidebarSortBadge: {
    id: "publicKosts.sidebar.sortBadge",
    defaultMessage: "Urutan: {sort}",
  },
  sidebarTypeBadge: {
    id: "publicKosts.sidebar.typeBadge",
    defaultMessage: "Tipe: {type}",
  },
  sidebarFacilityFallback: {
    id: "publicKosts.sidebar.facilityFallback",
    defaultMessage: "Fasilitas #{id}",
  },
  detailReviewsCount: {
    id: "publicKosts.detail.reviewsCount",
    defaultMessage: "{count} ulasan",
  },
  detailReviewsSummary: {
    id: "publicKosts.detail.reviewsSummary",
    defaultMessage: "{shown} dari {total} ulasan terbaru",
  },
  detailFacilitiesCount: {
    id: "publicKosts.detail.facilitiesCount",
    defaultMessage: "{count} fasilitas",
  },
  detailContactOwner: {
    id: "publicKosts.detail.contactOwner",
    defaultMessage: "Hubungi Pemilik ({contact})",
  },
  detailAvailableTypesCount: {
    id: "publicKosts.detail.availableTypesCount",
    defaultMessage: "{count} Tipe Tersedia",
  },
  detailRoomCount: {
    id: "publicKosts.detail.roomCount",
    defaultMessage: "{count} Kamar",
  },
  detailDistanceToOffice: {
    id: "publicKosts.detail.distanceToOffice",
    defaultMessage: "ke {officeName}",
  },
  detailWhatsAppMessage: {
    id: "publicKosts.detail.whatsappMessage",
    defaultMessage:
      "Halo {contactName}, saya melihat hunian \"{kostName}\" di KostFinder. Apakah saat ini masih ada kamar yang tersedia?",
  },
  detailRouteDuration: {
    id: "publicKosts.detail.routeDuration",
    defaultMessage: " (~{duration})",
  },
  durationLessThanMinute: {
    id: "publicKosts.duration.lessThanMinute",
    defaultMessage: "< 1 mnt",
  },
  durationMinutes: {
    id: "publicKosts.duration.minutes",
    defaultMessage: "{minutes} mnt",
  },
  durationHoursMinutes: {
    id: "publicKosts.duration.hoursMinutes",
    defaultMessage: "{hours} jam {minutes} mnt",
  },
  durationHours: {
    id: "publicKosts.duration.hours",
    defaultMessage: "{hours} jam",
  },
} satisfies Record<string, MessageDescriptor>;
