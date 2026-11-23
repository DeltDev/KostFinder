import { defineMessages, type MessageDescriptor } from "react-intl";

export const hrMessages = defineMessages({
  recommendationsTitle: {
    id: "hr.recommendations.title",
    defaultMessage: "Kurasi Rekomendasi HR",
  },
  recommendationsMetricsTotal: {
    id: "hr.recommendations.metrics.total",
    defaultMessage: "Total Kos Terdata",
  },
  recommendationsMetricsRegular: {
    id: "hr.recommendations.metrics.regular",
    defaultMessage: "Listing Reguler",
  },
  recommendationsToastMarkedTitle: {
    id: "hr.recommendations.toast.markedTitle",
    defaultMessage: "Ditandai Rekomendasi HR",
  },
  recommendationsToastUnmarkedTitle: {
    id: "hr.recommendations.toast.unmarkedTitle",
    defaultMessage: "Rekomendasi Dicabut",
  },
  statusRecommended: {
    id: "hr.status.recommended",
    defaultMessage: "HR Recommended",
  },
  statusRegular: {
    id: "hr.status.regular",
    defaultMessage: "Reguler",
  },
  tableSearchPlaceholder: {
    id: "hr.table.searchPlaceholder",
    defaultMessage: "Cari nama atau lokasi kost...",
  },
  tableClearSearch: {
    id: "hr.table.clearSearch",
    defaultMessage: "Hapus pencarian",
  },
  tableFilter: {
    id: "hr.table.filter",
    defaultMessage: "Filter",
  },
  tableFilterTitle: {
    id: "hr.table.filterTitle",
    defaultMessage: "Filter Rekomendasi",
  },
  tableFilterAll: {
    id: "hr.table.filterAll",
    defaultMessage: "Semua Kos",
  },
  tableResetFilter: {
    id: "hr.table.resetFilter",
    defaultMessage: "Reset Filter",
  },
  tableColumnProperty: {
    id: "hr.table.column.property",
    defaultMessage: "Properti Kost",
  },
  tableColumnDistance: {
    id: "hr.table.column.distance",
    defaultMessage: "Jarak ke Kantor",
  },
  tableColumnPrice: {
    id: "hr.table.column.price",
    defaultMessage: "Tarif & Kamar",
  },
  tableColumnContact: {
    id: "hr.table.column.contact",
    defaultMessage: "Kontak Pemilik",
  },
  tableColumnStatus: {
    id: "hr.table.column.status",
    defaultMessage: "Status Rekomendasi",
  },
  tableColumnActions: {
    id: "hr.table.column.actions",
    defaultMessage: "Aksi",
  },
  tableEmpty: {
    id: "hr.table.empty",
    defaultMessage:
      "Tidak ada data kos yang sesuai dengan pencarian atau filter.",
  },
  tableActionMenu: {
    id: "hr.table.actionMenu",
    defaultMessage: "Menu Aksi",
  },
  tableActionTitle: {
    id: "hr.table.actionTitle",
    defaultMessage: "Aksi Kurasi HR",
  },
  tableRowsPerPage: {
    id: "hr.table.rowsPerPage",
    defaultMessage: "Baris per halaman:",
  },
  tablePaginationPrevious: {
    id: "hr.table.paginationPrevious",
    defaultMessage: "Sebelumnya",
  },
  tablePaginationNext: {
    id: "hr.table.paginationNext",
    defaultMessage: "Berikutnya",
  },
  actionUnrecommend: {
    id: "hr.action.unrecommend",
    defaultMessage: "Cabut Rekomendasi",
  },
  actionRecommend: {
    id: "hr.action.recommend",
    defaultMessage: "Ya, Rekomendasikan",
  },
  actionMarkRecommended: {
    id: "hr.action.markRecommended",
    defaultMessage: "Tandai HR Recommended",
  },
  dialogUnrecommendTitle: {
    id: "hr.dialog.unrecommendTitle",
    defaultMessage: "Cabut Rekomendasi HR?",
  },
  dialogRecommendTitle: {
    id: "hr.dialog.recommendTitle",
    defaultMessage: "Tandai sebagai HR Recommended?",
  },
});

export const hrValueMessages = {
  recommendationsDescription: {
    id: "hr.recommendations.description",
    defaultMessage:
      "Kelola lencana <strong>HR Recommended</strong> pada hunian yang telah dikurasi khusus untuk mempermudah karyawan baru dan mahasiswa magang.",
  },
  recommendationsToastMarkedDescription: {
    id: "hr.recommendations.toast.markedDescription",
    defaultMessage:
      "{name} sekarang resmi berlabel HR Recommended untuk karyawan baru.",
  },
  recommendationsToastUnmarkedDescription: {
    id: "hr.recommendations.toast.unmarkedDescription",
    defaultMessage: "{name} sekarang berstatus listing reguler.",
  },
  tableRooms: {
    id: "hr.table.rooms",
    defaultMessage: "{available, number} kosong / {total, number} total",
  },
  tablePaginationRange: {
    id: "hr.table.paginationRange",
    defaultMessage:
      "Menampilkan <strong>{start, number}</strong> - <strong>{end, number}</strong> dari <strong>{total, number}</strong> properti kos",
  },
  dialogUnrecommendDescription: {
    id: "hr.dialog.unrecommendDescription",
    defaultMessage:
      'Apakah Anda yakin ingin mencabut lencana rekomendasi HR dari "{name}"? Kos ini akan kembali berstatus reguler.',
  },
  dialogRecommendDescription: {
    id: "hr.dialog.recommendDescription",
    defaultMessage:
      'Apakah Anda yakin ingin merekomendasikan "{name}"? Kos ini akan mendapat badge resmi HR Recommended di katalog.',
  },
} satisfies Record<string, MessageDescriptor>;
