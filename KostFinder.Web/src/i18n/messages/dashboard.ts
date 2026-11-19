import { defineMessages, type MessageDescriptor } from "react-intl";

export const dashboardMessages = defineMessages({
  roleOwner: {
    id: "dashboard.role.owner",
    defaultMessage: "Kost Owner",
  },
  roleHr: {
    id: "dashboard.role.hr",
    defaultMessage: "HR Onboarding",
  },
  roleAdmin: {
    id: "dashboard.role.admin",
    defaultMessage: "Administrator",
  },
  roleUser: {
    id: "dashboard.role.user",
    defaultMessage: "User",
  },
  quickActionsTitle: {
    id: "dashboard.quickActions.title",
    defaultMessage: "Aksi Cepat",
  },
  quickManageKosts: {
    id: "dashboard.quick.manageKosts",
    defaultMessage: "Kelola Kost",
  },
  quickManageKostsDescription: {
    id: "dashboard.quick.manageKostsDescription",
    defaultMessage: "Atur harga, foto, dan kamar.",
  },
  quickCatalog: {
    id: "dashboard.quick.catalog",
    defaultMessage: "Lihat Katalog",
  },
  quickCatalogDescription: {
    id: "dashboard.quick.catalogDescription",
    defaultMessage: "Jelajahi katalog publik.",
  },
  viewAll: {
    id: "dashboard.viewAll",
    defaultMessage: "Lihat semua",
  },
  manage: {
    id: "dashboard.manage",
    defaultMessage: "Kelola",
  },
  perMonth: {
    id: "dashboard.perMonth",
    defaultMessage: "/bulan",
  },
  review: {
    id: "dashboard.review",
    defaultMessage: "Tinjau",
  },
  unknownUser: {
    id: "dashboard.unknownUser",
    defaultMessage: "Pengguna",
  },
  emptyTitle: {
    id: "dashboard.empty.title",
    defaultMessage: "Belum ada data",
  },
  emptyDescription: {
    id: "dashboard.empty.description",
    defaultMessage: "Data akan muncul di sini setelah tersedia.",
  },
  kpiTotalKosts: {
    id: "dashboard.kpi.totalKosts",
    defaultMessage: "Total Kost",
  },
  kpiAvailableRooms: {
    id: "dashboard.kpi.availableRooms",
    defaultMessage: "Kamar Tersedia",
  },
  kpiTotalUsers: {
    id: "dashboard.kpi.totalUsers",
    defaultMessage: "Total Pengguna",
  },
  kostStatusPublic: {
    id: "dashboard.kostStatus.public",
    defaultMessage: "Publik",
  },
  kostStatusPrivate: {
    id: "dashboard.kostStatus.private",
    defaultMessage: "Privat",
  },

  ownerDescription: {
    id: "dashboard.owner.description",
    defaultMessage:
      "Ringkasan performa properti dan ulasan penghuni Anda.",
  },
  ownerAddKost: {
    id: "dashboard.owner.addKost",
    defaultMessage: "Tambah Kost",
  },
  ownerKpiOccupancy: {
    id: "dashboard.owner.kpi.occupancy",
    defaultMessage: "Tingkat Hunian",
  },
  ownerKpiRating: {
    id: "dashboard.owner.kpi.rating",
    defaultMessage: "Rating Rata-rata",
  },
  ownerKostsTitle: {
    id: "dashboard.owner.kosts.title",
    defaultMessage: "Kost Saya",
  },
  ownerKostsDescription: {
    id: "dashboard.owner.kosts.description",
    defaultMessage: "Properti yang Anda kelola saat ini.",
  },
  ownerReviewsTitle: {
    id: "dashboard.owner.reviews.title",
    defaultMessage: "Ulasan Terbaru",
  },
  ownerReviewsDescription: {
    id: "dashboard.owner.reviews.description",
    defaultMessage: "Masukan penghuni untuk properti Anda.",
  },
  ownerReviewsViewAll: {
    id: "dashboard.owner.reviews.viewAll",
    defaultMessage: "Lihat semua ulasan",
  },
  ownerQuickAddKost: {
    id: "dashboard.owner.quick.addKost",
    defaultMessage: "Tambah Kost",
  },
  ownerQuickAddKostDescription: {
    id: "dashboard.owner.quick.addKostDescription",
    defaultMessage: "Daftarkan properti baru.",
  },
  ownerQuickReviews: {
    id: "dashboard.owner.quick.reviews",
    defaultMessage: "Ulasan Penghuni",
  },
  ownerQuickReviewsDescription: {
    id: "dashboard.owner.quick.reviewsDescription",
    defaultMessage: "Baca masukan terbaru.",
  },
  ownerLoadError: {
    id: "dashboard.owner.loadError",
    defaultMessage: "Gagal memuat data dashboard.",
  },
  ownerLoading: {
    id: "dashboard.owner.loading",
    defaultMessage: "Memuat data dashboard...",
  },
  ownerRetry: {
    id: "dashboard.owner.retry",
    defaultMessage: "Coba Lagi",
  },

  hrDescription: {
    id: "dashboard.hr.description",
    defaultMessage:
      "Pantau pasokan kost mitra dan tindak lanjuti data yang perlu dilengkapi.",
  },
  hrManageKosts: {
    id: "dashboard.hr.manageKosts",
    defaultMessage: "Kelola Kost",
  },
  hrLoadError: {
    id: "dashboard.hr.loadError",
    defaultMessage: "Gagal memuat data dashboard.",
  },
  hrLoading: {
    id: "dashboard.hr.loading",
    defaultMessage: "Memuat data dashboard...",
  },
  hrRetry: {
    id: "dashboard.hr.retry",
    defaultMessage: "Coba Lagi",
  },
  hrKpiUnassigned: {
    id: "dashboard.hr.kpi.unassigned",
    defaultMessage: "Belum Ada Owner",
  },
  hrKpiUnassignedHint: {
    id: "dashboard.hr.kpi.unassignedHint",
    defaultMessage: "Perlu didelegasikan",
  },
  hrKpiLowReviews: {
    id: "dashboard.hr.kpi.lowReviews",
    defaultMessage: "Ulasan ≤ 2★",
  },
  hrKpiLowReviewsHint: {
    id: "dashboard.hr.kpi.lowReviewsHint",
    defaultMessage: "30 hari terakhir",
  },
  hrActionsTitle: {
    id: "dashboard.hr.actions.title",
    defaultMessage: "Perlu Tindakan",
  },
  hrActionsDescription: {
    id: "dashboard.hr.actions.description",
    defaultMessage: "Antrian pekerjaan operasional yang belum selesai.",
  },
  hrActionUnassignedTitle: {
    id: "dashboard.hr.action.unassignedTitle",
    defaultMessage: "Kost belum memiliki owner",
  },
  hrActionUnassignedDescription: {
    id: "dashboard.hr.action.unassignedDescription",
    defaultMessage: "Delegasikan pengelolaan ke Kost Owner terverifikasi.",
  },
  hrActionPrivateTitle: {
    id: "dashboard.hr.action.privateTitle",
    defaultMessage: "Kost privat menunggu publikasi",
  },
  hrActionPrivateDescription: {
    id: "dashboard.hr.action.privateDescription",
    defaultMessage: "Tinjau kelengkapan data sebelum tayang di katalog.",
  },
  hrActionReviewsTitle: {
    id: "dashboard.hr.action.reviewsTitle",
    defaultMessage: "Ulasan rating rendah",
  },
  hrActionReviewsDescription: {
    id: "dashboard.hr.action.reviewsDescription",
    defaultMessage: "Tindak lanjuti keluhan penghuni pada kost mitra.",
  },
  hrActionRecommendationsTitle: {
    id: "dashboard.hr.action.recommendationsTitle",
    defaultMessage: "Rekomendasi HR aktif",
  },
  hrActionRecommendationsDescription: {
    id: "dashboard.hr.action.recommendationsDescription",
    defaultMessage: "Tinjau kost yang saat ini direkomendasikan.",
  },
  hrReviewsTitle: {
    id: "dashboard.hr.reviews.title",
    defaultMessage: "Ulasan Rating Rendah",
  },
  hrReviewsDescription: {
    id: "dashboard.hr.reviews.description",
    defaultMessage: "Ulasan dengan rating 2 bintang atau kurang.",
  },
  hrRecommendationsTitle: {
    id: "dashboard.hr.recommendations.title",
    defaultMessage: "Rekomendasi Onboarding",
  },
  hrRecommendationsDescription: {
    id: "dashboard.hr.recommendations.description",
    defaultMessage: "Kost mitra yang siap ditawarkan ke karyawan baru.",
  },
  hrQuickRecommendations: {
    id: "dashboard.hr.quick.recommendations",
    defaultMessage: "Rekomendasi HR",
  },
  hrQuickRecommendationsDescription: {
    id: "dashboard.hr.quick.recommendationsDescription",
    defaultMessage: "Kurasi kost untuk karyawan baru.",
  },
  hrQuickReviews: {
    id: "dashboard.hr.quick.reviews",
    defaultMessage: "Moderasi Ulasan",
  },
  hrQuickReviewsDescription: {
    id: "dashboard.hr.quick.reviewsDescription",
    defaultMessage: "Tinjau ulasan dan keluhan penghuni.",
  },

  adminDescription: {
    id: "dashboard.admin.description",
    defaultMessage:
      "Pantau kesehatan platform, pengguna, dan master data FMLX.",
  },
  adminManageUsers: {
    id: "dashboard.admin.manageUsers",
    defaultMessage: "Kelola Pengguna",
  },
  adminLoadError: {
    id: "dashboard.admin.loadError",
    defaultMessage: "Gagal memuat data dashboard.",
  },
  adminLoading: {
    id: "dashboard.admin.loading",
    defaultMessage: "Memuat data dashboard...",
  },
  adminRetry: {
    id: "dashboard.admin.retry",
    defaultMessage: "Coba Lagi",
  },
  adminKpiOffices: {
    id: "dashboard.admin.kpi.offices",
    defaultMessage: "Kantor Aktif",
  },
  adminKpiFacilities: {
    id: "dashboard.admin.kpi.facilities",
    defaultMessage: "Master Fasilitas",
  },
  adminKpiFacilitiesHint: {
    id: "dashboard.admin.kpi.facilitiesHint",
    defaultMessage: "Data referensi aktif",
  },
  adminHealthTitle: {
    id: "dashboard.admin.health.title",
    defaultMessage: "Kesehatan Platform",
  },
  adminHealthDescription: {
    id: "dashboard.admin.health.description",
    defaultMessage: "Area yang membutuhkan perhatian operator.",
  },
  adminHealthUnassignedTitle: {
    id: "dashboard.admin.health.unassignedTitle",
    defaultMessage: "Kost belum memiliki owner",
  },
  adminHealthUnassignedDescription: {
    id: "dashboard.admin.health.unassignedDescription",
    defaultMessage: "Tidak tampil optimal di katalog rekomendasi.",
  },
  adminHealthPrivateTitle: {
    id: "dashboard.admin.health.privateTitle",
    defaultMessage: "Kost privat",
  },
  adminHealthPrivateDescription: {
    id: "dashboard.admin.health.privateDescription",
    defaultMessage: "Disembunyikan dari pencarian publik.",
  },
  adminHealthReviewsTitle: {
    id: "dashboard.admin.health.reviewsTitle",
    defaultMessage: "Ulasan rating rendah",
  },
  adminHealthReviewsDescription: {
    id: "dashboard.admin.health.reviewsDescription",
    defaultMessage: "Rating ≤ 2 dalam 30 hari terakhir.",
  },
  adminHealthOfficesTitle: {
    id: "dashboard.admin.health.officesTitle",
    defaultMessage: "Kantor nonaktif",
  },
  adminHealthOfficesDescription: {
    id: "dashboard.admin.health.officesDescription",
    defaultMessage: "Belum dipakai sebagai titik acuan jarak.",
  },
  adminDistributionTitle: {
    id: "dashboard.admin.distribution.title",
    defaultMessage: "Distribusi Pengguna",
  },
  adminDistributionDescription: {
    id: "dashboard.admin.distribution.description",
    defaultMessage: "Komposisi akun berdasarkan role akses.",
  },
  adminUsersTitle: {
    id: "dashboard.admin.users.title",
    defaultMessage: "Pengguna Terbaru",
  },
  adminUsersDescription: {
    id: "dashboard.admin.users.description",
    defaultMessage: "Akun yang baru bergabung.",
  },
  adminQuickUsers: {
    id: "dashboard.admin.quick.users",
    defaultMessage: "Pengguna & Role",
  },
  adminQuickUsersDescription: {
    id: "dashboard.admin.quick.usersDescription",
    defaultMessage: "Kelola akun dan akses RBAC.",
  },
  adminQuickFacilities: {
    id: "dashboard.admin.quick.facilities",
    defaultMessage: "Master Fasilitas",
  },
  adminQuickFacilitiesDescription: {
    id: "dashboard.admin.quick.facilitiesDescription",
    defaultMessage: "Kelola data referensi fasilitas.",
  },
  adminQuickOffices: {
    id: "dashboard.admin.quick.offices",
    defaultMessage: "Kantor FMLX",
  },
  adminQuickOfficesDescription: {
    id: "dashboard.admin.quick.officesDescription",
    defaultMessage: "Atur titik acuan kantor.",
  },
  adminQuickReviews: {
    id: "dashboard.admin.quick.reviews",
    defaultMessage: "Moderasi Ulasan",
  },
  adminQuickReviewsDescription: {
    id: "dashboard.admin.quick.reviewsDescription",
    defaultMessage: "Tinjau ulasan seluruh platform.",
  },
});

export const dashboardValueMessages = {
  welcome: {
    id: "dashboard.welcome",
    defaultMessage: "Selamat datang, {name}",
  },
  manageKost: {
    id: "dashboard.manageKost",
    defaultMessage: "Kelola {name}",
  },
  ratingLabel: {
    id: "dashboard.ratingLabel",
    defaultMessage: "Rating {rating} dari 5",
  },
  itemCount: {
    id: "dashboard.itemCount",
    defaultMessage: "{count} item",
  },
  reviewItem: {
    id: "dashboard.reviewItem",
    defaultMessage: "Tinjau {item}",
  },
  joined: {
    id: "dashboard.joined",
    defaultMessage: "Bergabung {date}",
  },
  kostPublicPrivate: {
    id: "dashboard.kost.publicPrivate",
    defaultMessage: "{publicCount} publik · {privateCount} privat",
  },
  kostRoomsOfTotal: {
    id: "dashboard.kost.roomsOfTotal",
    defaultMessage: "dari {count} kamar",
  },
  kostAvailability: {
    id: "dashboard.kost.availability",
    defaultMessage: "{available} dari {total} kamar tersedia",
  },
  ownerKpiOccupancyHint: {
    id: "dashboard.owner.kpi.occupancyHint",
    defaultMessage: "{count} kamar terisi",
  },
  ownerKpiRatingHint: {
    id: "dashboard.owner.kpi.ratingHint",
    defaultMessage: "dari {count} ulasan",
  },
  hrRecommendationsDistance: {
    id: "dashboard.hr.recommendations.distance",
    defaultMessage: "{distance} dari kantor",
  },
  hrRecommendationsRooms: {
    id: "dashboard.hr.recommendations.rooms",
    defaultMessage: "{count} kamar tersedia",
  },
  adminKpiUsersHint: {
    id: "dashboard.admin.kpi.usersHint",
    defaultMessage: "+{count} bulan ini",
  },
  adminKpiOfficesHint: {
    id: "dashboard.admin.kpi.officesHint",
    defaultMessage: "{count} kota",
  },
  adminDistributionAccounts: {
    id: "dashboard.admin.distribution.accounts",
    defaultMessage: "{count} akun",
  },
} satisfies Record<string, MessageDescriptor>;
