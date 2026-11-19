import { defineMessages, type MessageDescriptor } from "react-intl";

export const manageReviewMessages = defineMessages({
  searchPlaceholder: {
    id: "manageReviews.search.placeholder",
    defaultMessage: "Cari berdasarkan nama, kost, atau ulasan...",
  },
  clearSearch: {
    id: "manageReviews.search.clear",
    defaultMessage: "Hapus pencarian",
  },
  filterTooltip: {
    id: "manageReviews.filter.tooltip",
    defaultMessage: "Filter Ulasan",
  },
  filter: {
    id: "manageReviews.filter.label",
    defaultMessage: "Filter",
  },
  reset: {
    id: "manageReviews.filter.reset",
    defaultMessage: "Reset",
  },
  apply: {
    id: "manageReviews.filter.apply",
    defaultMessage: "Terapkan Filter",
  },
  tableReviewer: {
    id: "manageReviews.table.reviewer",
    defaultMessage: "Pengulas",
  },
  tableKost: {
    id: "manageReviews.table.kost",
    defaultMessage: "Properti Kost",
  },
  tableRating: {
    id: "manageReviews.table.rating",
    defaultMessage: "Rating",
  },
  tableComment: {
    id: "manageReviews.table.comment",
    defaultMessage: "Isi Ulasan",
  },
  tableDate: {
    id: "manageReviews.table.date",
    defaultMessage: "Tanggal",
  },
  tableActions: {
    id: "manageReviews.table.actions",
    defaultMessage: "Aksi",
  },
  loading: {
    id: "manageReviews.loading",
    defaultMessage: "Memuat ulasan...",
  },
  empty: {
    id: "manageReviews.empty",
    defaultMessage: "Tidak ada ulasan yang cocok dengan kriteria.",
  },
  actionsMenu: {
    id: "manageReviews.actions.menu",
    defaultMessage: "Menu Aksi",
  },
  viewDetail: {
    id: "manageReviews.actions.viewDetail",
    defaultMessage: "Lihat Detail",
  },
  deleteReview: {
    id: "manageReviews.actions.delete",
    defaultMessage: "Hapus Ulasan",
  },
  rowsPerPage: {
    id: "manageReviews.pagination.rowsPerPage",
    defaultMessage: "Baris per halaman:",
  },
  paginationShowing: {
    id: "manageReviews.pagination.showing",
    defaultMessage: "Menampilkan",
  },
  paginationOf: {
    id: "manageReviews.pagination.of",
    defaultMessage: "dari",
  },
  paginationUnit: {
    id: "manageReviews.pagination.unit",
    defaultMessage: "ulasan",
  },
  allRatings: {
    id: "manageReviews.rating.all",
    defaultMessage: "Semua Rating",
  },
  rating5: {
    id: "manageReviews.rating.5",
    defaultMessage: "Bintang 5",
  },
  rating4: {
    id: "manageReviews.rating.4",
    defaultMessage: "Bintang 4",
  },
  rating3: {
    id: "manageReviews.rating.3",
    defaultMessage: "Bintang 3",
  },
  ratingLow: {
    id: "manageReviews.rating.low",
    defaultMessage: "Bintang 1 - 2 (Rendah)",
  },
  filterTitle: {
    id: "manageReviews.filter.title",
    defaultMessage: "Filter Ulasan",
  },
  filterDescription: {
    id: "manageReviews.filter.description",
    defaultMessage:
      "Saring daftar ulasan berdasarkan rating bintang dan properti kost.",
  },
  ratingLabel: {
    id: "manageReviews.filter.ratingLabel",
    defaultMessage: "Rating Bintang",
  },
  ratingPlaceholder: {
    id: "manageReviews.filter.ratingPlaceholder",
    defaultMessage: "Pilih Rating Bintang",
  },
  kostLabel: {
    id: "manageReviews.filter.kostLabel",
    defaultMessage: "Properti Kost",
  },
  kostPlaceholder: {
    id: "manageReviews.filter.kostPlaceholder",
    defaultMessage: "Cari atau pilih properti kost...",
  },
  kostEmpty: {
    id: "manageReviews.filter.kostEmpty",
    defaultMessage: "Properti tidak ditemukan.",
  },
  allKosts: {
    id: "manageReviews.filter.allKosts",
    defaultMessage: "Semua Properti Kos",
  },
  detailTitle: {
    id: "manageReviews.detail.title",
    defaultMessage: "Detail Ulasan Penghuni",
  },
  scoreMain: {
    id: "manageReviews.detail.scoreMain",
    defaultMessage: "Skor Utama",
  },
  cleanliness: {
    id: "manageReviews.detail.cleanliness",
    defaultMessage: "Kebersihan",
  },
  safety: {
    id: "manageReviews.detail.safety",
    defaultMessage: "Keamanan",
  },
  commentLabel: {
    id: "manageReviews.detail.commentLabel",
    defaultMessage: "Isi Ulasan:",
  },
  photoAlt: {
    id: "manageReviews.detail.photoAlt",
    defaultMessage: "Foto lampiran ulasan",
  },
  deleteTitle: {
    id: "manageReviews.delete.title",
    defaultMessage: "Hapus Ulasan Bermasalah?",
  },
  cancel: {
    id: "manageReviews.cancel",
    defaultMessage: "Batal",
  },
  retry: {
    id: "manageReviews.retry",
    defaultMessage: "Coba Lagi",
  },
  pageTitleModerate: {
    id: "manageReviews.page.titleModerate",
    defaultMessage: "Moderasi Ulasan",
  },
  pageTitleOwner: {
    id: "manageReviews.page.titleOwner",
    defaultMessage: "Ulasan Penghuni",
  },
  pageDescriptionModerate: {
    id: "manageReviews.page.descriptionModerate",
    defaultMessage:
      "Pantau dan moderasi ulasan, keluhan, serta rating kepuasan penghuni di seluruh properti kost.",
  },
  pageDescriptionOwner: {
    id: "manageReviews.page.descriptionOwner",
    defaultMessage:
      "Pantau ulasan dan rating kepuasan penghuni pada properti kost Anda.",
  },
  loadErrorFallback: {
    id: "manageReviews.error.loadFallback",
    defaultMessage: "Terjadi kesalahan saat memuat data.",
  },
  metricsTotal: {
    id: "manageReviews.metrics.total",
    defaultMessage: "Total Ulasan",
  },
  metricsFiltered: {
    id: "manageReviews.metrics.filtered",
    defaultMessage: "Sesuai pencarian dan filter",
  },
  metricsAll: {
    id: "manageReviews.metrics.all",
    defaultMessage: "Seluruh ulasan",
  },
  metricsPage: {
    id: "manageReviews.metrics.page",
    defaultMessage: "Halaman",
  },
  metricsFilterActive: {
    id: "manageReviews.metrics.filterActive",
    defaultMessage: "Filter Aktif",
  },
  metricsAllFilter: {
    id: "manageReviews.metrics.allFilter",
    defaultMessage: "Semua",
  },
  metricsAppliedByServer: {
    id: "manageReviews.metrics.appliedByServer",
    defaultMessage: "Diterapkan oleh server",
  },
  toastDeletedTitle: {
    id: "manageReviews.toast.deletedTitle",
    defaultMessage: "Ulasan Dihapus",
  },
  toastDeletedDescription: {
    id: "manageReviews.toast.deletedDescription",
    defaultMessage: "Ulasan berhasil dihapus dari sistem.",
  },
  toastDeleteErrorTitle: {
    id: "manageReviews.toast.deleteErrorTitle",
    defaultMessage: "Gagal Menghapus Ulasan",
  },
  toastDeleteErrorFallback: {
    id: "manageReviews.toast.deleteErrorFallback",
    defaultMessage: "Terjadi kesalahan saat menghapus ulasan.",
  },
});

export const manageReviewValueMessages = {
  photosAttached: {
    id: "manageReviews.photosAttached",
    defaultMessage: "{count} Foto Terlampir",
  },
  photosLabel: {
    id: "manageReviews.detail.photosLabel",
    defaultMessage: "Foto Lampiran ({count})",
  },
  ratingCleanliness: {
    id: "manageReviews.rating.cleanliness",
    defaultMessage: "Bersih {value}/5",
  },
  ratingSafety: {
    id: "manageReviews.rating.safety",
    defaultMessage: "Aman {value}/5",
  },
  deleteDescription: {
    id: "manageReviews.delete.description",
    defaultMessage:
      'Apakah Anda yakin ingin menghapus ulasan dari "{user}" pada properti "{kost}"? Tindakan ini tidak dapat dibatalkan.',
  },
  metricsPerPage: {
    id: "manageReviews.metrics.perPage",
    defaultMessage: "{count} ulasan per halaman",
  },
  loadError: {
    id: "manageReviews.error.load",
    defaultMessage:
      "Gagal memuat data ulasan: {message}",
  },
} satisfies Record<string, MessageDescriptor>;
