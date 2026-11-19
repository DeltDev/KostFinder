import { defineMessages, type MessageDescriptor } from "react-intl";

export const adminMessages = defineMessages({
  headerTitle: {
    id: "admin.header.title",
    defaultMessage: "Admin & GA Portal",
  },
  headerBadge: {
    id: "admin.header.badge",
    defaultMessage: "Control Center",
  },
  headerDescription: {
    id: "admin.header.description",
    defaultMessage:
      "Kelola otorisasi peran pengguna (RBAC), master data fasilitas, dan titik acuan kantor Formulatrix.",
  },
  headerAdminFallback: {
    id: "admin.header.adminFallback",
    defaultMessage: "Administrator",
  },
  navUsers: {
    id: "admin.nav.users",
    defaultMessage: "Pengguna & Peran (RBAC)",
  },
  navFacilities: {
    id: "admin.nav.facilities",
    defaultMessage: "Master Fasilitas",
  },
  navOffice: {
    id: "admin.nav.office",
    defaultMessage: "Titik Acuan Kantor",
  },

  retry: {
    id: "admin.common.retry",
    defaultMessage: "Coba Lagi",
  },
  clearSearch: {
    id: "admin.common.clearSearch",
    defaultMessage: "Hapus pencarian",
  },
  filter: {
    id: "admin.common.filter",
    defaultMessage: "Filter",
  },
  resetFilter: {
    id: "admin.common.resetFilter",
    defaultMessage: "Reset Filter",
  },
  actionsMenu: {
    id: "admin.common.actionsMenu",
    defaultMessage: "Menu Aksi",
  },
  save: {
    id: "admin.common.save",
    defaultMessage: "Simpan",
  },
  saveChanges: {
    id: "admin.common.saveChanges",
    defaultMessage: "Simpan Perubahan",
  },
  undo: {
    id: "admin.common.undo",
    defaultMessage: "Urungkan",
  },
  loadErrorFallback: {
    id: "admin.common.loadErrorFallback",
    defaultMessage: "Terjadi kesalahan saat memuat data.",
  },
  branchFallback: {
    id: "admin.common.branchFallback",
    defaultMessage: "cabang",
  },

  facilitiesTitle: {
    id: "admin.facilities.title",
    defaultMessage: "Master Fasilitas",
  },
  facilitiesDescription: {
    id: "admin.facilities.description",
    defaultMessage:
      "Kelola master data fasilitas kamar, fasilitas bersama, keamanan sekitar, dan kebijakan kost.",
  },
  facilitiesTableName: {
    id: "admin.facilities.table.name",
    defaultMessage: "Nama Fasilitas",
  },
  facilitiesTableCategory: {
    id: "admin.facilities.table.category",
    defaultMessage: "Kategori",
  },
  facilitiesTableActions: {
    id: "admin.facilities.table.actions",
    defaultMessage: "Aksi",
  },
  facilitiesSearchPlaceholder: {
    id: "admin.facilities.searchPlaceholder",
    defaultMessage: "Cari nama fasilitas...",
  },
  facilitiesFilterLabel: {
    id: "admin.facilities.filter.label",
    defaultMessage: "Filter Kategori",
  },
  facilitiesFilterAll: {
    id: "admin.facilities.filter.all",
    defaultMessage: "Semua Kategori",
  },
  facilitiesAddButton: {
    id: "admin.facilities.addButton",
    defaultMessage: "Tambah Fasilitas",
  },
  facilitiesLoading: {
    id: "admin.facilities.loading",
    defaultMessage: "Memuat data fasilitas...",
  },
  facilitiesEmpty: {
    id: "admin.facilities.empty",
    defaultMessage:
      "Tidak ada fasilitas yang cocok dengan pencarian atau filter.",
  },
  facilitiesActionsLabel: {
    id: "admin.facilities.actions.label",
    defaultMessage: "Aksi Fasilitas",
  },
  facilitiesActionsEdit: {
    id: "admin.facilities.actions.edit",
    defaultMessage: "Ubah Fasilitas",
  },
  facilitiesActionsDelete: {
    id: "admin.facilities.actions.delete",
    defaultMessage: "Hapus Fasilitas",
  },
  facilitiesCategoryRoomBadge: {
    id: "admin.facilities.category.roomBadge",
    defaultMessage: "Kamar Pribadi",
  },
  facilitiesCategorySharedBadge: {
    id: "admin.facilities.category.sharedBadge",
    defaultMessage: "Fasilitas Bersama",
  },
  facilitiesCategoryEnvironmentBadge: {
    id: "admin.facilities.category.environmentBadge",
    defaultMessage: "Keamanan Sekitar",
  },
  facilitiesCategoryPolicyBadge: {
    id: "admin.facilities.category.policyBadge",
    defaultMessage: "Aturan & Akses",
  },
  facilitiesRowsPerPage: {
    id: "admin.facilities.pagination.rowsPerPage",
    defaultMessage: "Baris per halaman:",
  },
  facilitiesPaginationShowing: {
    id: "admin.facilities.pagination.showing",
    defaultMessage: "Menampilkan",
  },
  facilitiesPaginationOf: {
    id: "admin.facilities.pagination.of",
    defaultMessage: "dari",
  },
  facilitiesPaginationUnit: {
    id: "admin.facilities.pagination.unit",
    defaultMessage: "fasilitas",
  },

  facilitiesDialogCreateTitle: {
    id: "admin.facilities.dialog.createTitle",
    defaultMessage: "Tambah Fasilitas Baru",
  },
  facilitiesDialogEditTitle: {
    id: "admin.facilities.dialog.editTitle",
    defaultMessage: "Ubah Fasilitas",
  },
  facilitiesDialogCreateDescription: {
    id: "admin.facilities.dialog.createDescription",
    defaultMessage:
      "Tambahkan opsi fasilitas master yang dapat dipilih oleh pemilik kost dan menjadi opsi filter pencarian.",
  },
  facilitiesDialogEditDescription: {
    id: "admin.facilities.dialog.editDescription",
    defaultMessage:
      "Perbarui informasi fasilitas master yang digunakan pada filter dan profil kost.",
  },
  facilitiesDialogNameLabel: {
    id: "admin.facilities.dialog.nameLabel",
    defaultMessage: "Nama Fasilitas",
  },
  facilitiesDialogNamePlaceholder: {
    id: "admin.facilities.dialog.namePlaceholder",
    defaultMessage: "Contoh: Mesin Cuci Bersama, Water Heater, dll.",
  },
  facilitiesDialogCategoryLabel: {
    id: "admin.facilities.dialog.categoryLabel",
    defaultMessage: "Kategori Fasilitas",
  },
  facilitiesDialogCategoryPlaceholder: {
    id: "admin.facilities.dialog.categoryPlaceholder",
    defaultMessage: "Pilih kategori...",
  },
  facilitiesDialogCategoryRoom: {
    id: "admin.facilities.dialog.category.room",
    defaultMessage: "Kamar (Room) - Pribadi dalam kamar",
  },
  facilitiesDialogCategoryShared: {
    id: "admin.facilities.dialog.category.shared",
    defaultMessage: "Fasilitas Bersama (Shared) - Digunakan bersama",
  },
  facilitiesDialogCategoryPolicy: {
    id: "admin.facilities.dialog.category.policy",
    defaultMessage: "Kebijakan & Akses (Policy) - Jam malam, akses 24 jam",
  },
  facilitiesDialogCategoryEnvironment: {
    id: "admin.facilities.dialog.category.environment",
    defaultMessage: "Keamanan & Sekitar (Environment) - CCTV, portal",
  },
  facilitiesDialogIconLabel: {
    id: "admin.facilities.dialog.iconLabel",
    defaultMessage: "Pilih Ikon Representatif",
  },
  facilitiesDialogSaveCreate: {
    id: "admin.facilities.dialog.saveCreate",
    defaultMessage: "Simpan Fasilitas",
  },

  facilitiesDeleteDialogTitle: {
    id: "admin.facilities.deleteDialog.title",
    defaultMessage: "Hapus Fasilitas?",
  },
  facilitiesDeleteDialogConfirm: {
    id: "admin.facilities.deleteDialog.confirm",
    defaultMessage: "Hapus",
  },

  facilitiesIconFeature: {
    id: "admin.facilities.icon.feature",
    defaultMessage: "Fitur",
  },
  facilitiesIconBathroom: {
    id: "admin.facilities.icon.bathroom",
    defaultMessage: "K. Mandi",
  },
  facilitiesIconClimate: {
    id: "admin.facilities.icon.climate",
    defaultMessage: "AC / Kipas",
  },
  facilitiesIconWifi: {
    id: "admin.facilities.icon.wifi",
    defaultMessage: "WiFi",
  },
  facilitiesIconCar: {
    id: "admin.facilities.icon.car",
    defaultMessage: "Mobil",
  },
  facilitiesIconMotorcycle: {
    id: "admin.facilities.icon.motorcycle",
    defaultMessage: "Motor",
  },
  facilitiesIconKitchen: {
    id: "admin.facilities.icon.kitchen",
    defaultMessage: "Dapur",
  },
  facilitiesIconHours24: {
    id: "admin.facilities.icon.hours24",
    defaultMessage: "24 Jam",
  },
  facilitiesIconSecurity: {
    id: "admin.facilities.icon.security",
    defaultMessage: "Keamanan",
  },
  facilitiesIconCctv: {
    id: "admin.facilities.icon.cctv",
    defaultMessage: "CCTV",
  },

  facilitiesToastCreateTitle: {
    id: "admin.facilities.toast.createTitle",
    defaultMessage: "Fasilitas Ditambahkan",
  },
  facilitiesToastCreateErrorTitle: {
    id: "admin.facilities.toast.createErrorTitle",
    defaultMessage: "Gagal Menambahkan Fasilitas",
  },
  facilitiesToastCreateErrorFallback: {
    id: "admin.facilities.toast.createErrorFallback",
    defaultMessage: "Terjadi kesalahan saat menambahkan fasilitas.",
  },
  facilitiesToastUpdateTitle: {
    id: "admin.facilities.toast.updateTitle",
    defaultMessage: "Fasilitas Diperbarui",
  },
  facilitiesToastUpdateErrorTitle: {
    id: "admin.facilities.toast.updateErrorTitle",
    defaultMessage: "Gagal Memperbarui Fasilitas",
  },
  facilitiesToastUpdateErrorFallback: {
    id: "admin.facilities.toast.updateErrorFallback",
    defaultMessage: "Terjadi kesalahan saat memperbarui fasilitas.",
  },
  facilitiesToastDeleteTitle: {
    id: "admin.facilities.toast.deleteTitle",
    defaultMessage: "Fasilitas Dihapus",
  },
  facilitiesToastDeleteDescription: {
    id: "admin.facilities.toast.deleteDescription",
    defaultMessage: "Fasilitas telah dihapus dari master data.",
  },
  facilitiesToastDeleteErrorTitle: {
    id: "admin.facilities.toast.deleteErrorTitle",
    defaultMessage: "Gagal Menghapus Fasilitas",
  },
  facilitiesToastDeleteErrorFallback: {
    id: "admin.facilities.toast.deleteErrorFallback",
    defaultMessage: "Terjadi kesalahan saat menghapus fasilitas.",
  },

  officesTitle: {
    id: "admin.offices.title",
    defaultMessage: "Lokasi Kantor & Cabang",
  },
  officesDescription: {
    id: "admin.offices.description",
    defaultMessage:
      "Kelola lokasi kantor, pabrik, dan lab R&D untuk kalkulasi jarak hunian bagi karyawan.",
  },
  officesSearchPlaceholder: {
    id: "admin.offices.searchPlaceholder",
    defaultMessage: "Cari nama, kota, atau alamat...",
  },
  officesSearchAria: {
    id: "admin.offices.searchAria",
    defaultMessage: "Cari kantor",
  },
  officesFilterLabel: {
    id: "admin.offices.filter.label",
    defaultMessage: "Filter Status",
  },
  officesFilterAll: {
    id: "admin.offices.filter.all",
    defaultMessage: "Semua Status",
  },
  officesAddButton: {
    id: "admin.offices.addButton",
    defaultMessage: "Tambah Cabang",
  },
  officesEmptyFiltered: {
    id: "admin.offices.emptyFiltered",
    defaultMessage:
      "Tidak ada lokasi kantor yang cocok dengan pencarian atau filter.",
  },
  officesEmpty: {
    id: "admin.offices.empty",
    defaultMessage: "Belum ada lokasi kantor yang terdaftar.",
  },
  officesUnnamed: {
    id: "admin.offices.unnamed",
    defaultMessage: "Kantor Tanpa Nama",
  },
  officesActionsLabel: {
    id: "admin.offices.actions.label",
    defaultMessage: "Aksi Cabang",
  },
  officesActionsEdit: {
    id: "admin.offices.actions.edit",
    defaultMessage: "Ubah Data",
  },
  officesActionsDelete: {
    id: "admin.offices.actions.delete",
    defaultMessage: "Hapus Cabang",
  },
  officesCardCity: {
    id: "admin.offices.card.city",
    defaultMessage: "Kota:",
  },
  officesCardCoordinates: {
    id: "admin.offices.card.coordinates",
    defaultMessage: "Koordinat:",
  },
  officesCardStatus: {
    id: "admin.offices.card.status",
    defaultMessage: "Status:",
  },
  officesCardOperating: {
    id: "admin.offices.card.operating",
    defaultMessage: "Beroperasi",
  },
  officesCardNotOperating: {
    id: "admin.offices.card.notOperating",
    defaultMessage: "Tidak Aktif",
  },
  officesCardMaps: {
    id: "admin.offices.card.maps",
    defaultMessage: "Maps",
  },
  officesStatusActive: {
    id: "admin.offices.status.active",
    defaultMessage: "Aktif",
  },
  officesStatusInactive: {
    id: "admin.offices.status.inactive",
    defaultMessage: "Nonaktif",
  },
  officesMetricsTotal: {
    id: "admin.offices.metrics.total",
    defaultMessage: "Total Lokasi",
  },
  officesMetricsActive: {
    id: "admin.offices.metrics.active",
    defaultMessage: "Lokasi Aktif",
  },
  officesMetricsCities: {
    id: "admin.offices.metrics.cities",
    defaultMessage: "Kota Operasional",
  },

  officesCreateDialogTitle: {
    id: "admin.offices.createDialog.title",
    defaultMessage: "Tambah Cabang Baru",
  },
  officesCreateDialogDescription: {
    id: "admin.offices.createDialog.description",
    defaultMessage:
      "Masukkan informasi lokasi kantor Formulatrix yang baru untuk perhitungan jarak hunian.",
  },
  officesEditDialogTitle: {
    id: "admin.offices.editDialog.title",
    defaultMessage: "Ubah Data Cabang",
  },
  officesEditDialogDescription: {
    id: "admin.offices.editDialog.description",
    defaultMessage:
      "Perbarui informasi lokasi dan status operasional kantor Formulatrix.",
  },
  officesFormNameLabel: {
    id: "admin.offices.form.nameLabel",
    defaultMessage: "Nama Kantor",
  },
  officesFormNamePlaceholder: {
    id: "admin.offices.form.namePlaceholder",
    defaultMessage: "Contoh: Formulatrix Yogyakarta Hub",
  },
  officesFormCityLabel: {
    id: "admin.offices.form.cityLabel",
    defaultMessage: "Kota",
  },
  officesFormCityPlaceholder: {
    id: "admin.offices.form.cityPlaceholder",
    defaultMessage: "Contoh: Yogyakarta",
  },
  officesFormAddressLabel: {
    id: "admin.offices.form.addressLabel",
    defaultMessage: "Alamat Lengkap",
  },
  officesFormAddressPlaceholder: {
    id: "admin.offices.form.addressPlaceholder",
    defaultMessage: "Contoh: Jl. Kaliurang KM 7, Sleman, DI Yogyakarta",
  },
  officesFormGmapsLabel: {
    id: "admin.offices.form.gmapsLabel",
    defaultMessage: "Tautan Google Maps (Opsional)",
  },
  officesFormGmapsPlaceholder: {
    id: "admin.offices.form.gmapsPlaceholder",
    defaultMessage: "Tempel link Google Maps (@lat,lng atau ?q=lat,lng)...",
  },
  officesFormGmapsDescriptionCreate: {
    id: "admin.offices.form.gmapsDescriptionCreate",
    defaultMessage:
      "Tempel tautan Google Maps untuk mengisi Latitude & Longitude secara otomatis.",
  },
  officesFormGmapsDescriptionEdit: {
    id: "admin.offices.form.gmapsDescriptionEdit",
    defaultMessage:
      "Tempel tautan Google Maps untuk mengisi ulang Latitude & Longitude secara otomatis.",
  },
  officesFormStatusLabel: {
    id: "admin.offices.form.statusLabel",
    defaultMessage: "Status Kantor",
  },
  officesFormStatusPlaceholder: {
    id: "admin.offices.form.statusPlaceholder",
    defaultMessage: "Pilih status...",
  },

  officesDeleteDialogTitle: {
    id: "admin.offices.deleteDialog.title",
    defaultMessage: "Hapus Lokasi Kantor?",
  },
  officesDeleteDialogDescriptionPrefix: {
    id: "admin.offices.deleteDialog.descriptionPrefix",
    defaultMessage: "Apakah Anda yakin ingin menghapus lokasi kantor",
  },
  officesDeleteDialogDescriptionSuffix: {
    id: "admin.offices.deleteDialog.descriptionSuffix",
    defaultMessage:
      "? Kantor yang dihapus tidak akan muncul lagi di daftar kantor maupun filter jarak kost.",
  },
  officesDeleteDialogConfirm: {
    id: "admin.offices.deleteDialog.confirm",
    defaultMessage: "Hapus Cabang",
  },

  officesToastCreateTitle: {
    id: "admin.offices.toast.createTitle",
    defaultMessage: "Cabang Ditambahkan",
  },
  officesToastCreateErrorTitle: {
    id: "admin.offices.toast.createErrorTitle",
    defaultMessage: "Gagal Menambahkan Cabang",
  },
  officesToastCreateErrorFallback: {
    id: "admin.offices.toast.createErrorFallback",
    defaultMessage: "Terjadi kesalahan saat menambahkan lokasi kantor.",
  },
  officesToastUpdateTitle: {
    id: "admin.offices.toast.updateTitle",
    defaultMessage: "Cabang Diperbarui",
  },
  officesToastUpdateErrorTitle: {
    id: "admin.offices.toast.updateErrorTitle",
    defaultMessage: "Gagal Memperbarui Cabang",
  },
  officesToastUpdateErrorFallback: {
    id: "admin.offices.toast.updateErrorFallback",
    defaultMessage: "Terjadi kesalahan saat memperbarui lokasi kantor.",
  },
  officesToastRestoreTitle: {
    id: "admin.offices.toast.restoreTitle",
    defaultMessage: "Cabang Dipulihkan",
  },
  officesToastRestoreErrorTitle: {
    id: "admin.offices.toast.restoreErrorTitle",
    defaultMessage: "Gagal Memulihkan Cabang",
  },
  officesToastRestoreErrorFallback: {
    id: "admin.offices.toast.restoreErrorFallback",
    defaultMessage: "Terjadi kesalahan saat memulihkan lokasi kantor.",
  },
  officesToastDeleteTitle: {
    id: "admin.offices.toast.deleteTitle",
    defaultMessage: "Cabang Dihapus",
  },
  officesToastDeleteErrorTitle: {
    id: "admin.offices.toast.deleteErrorTitle",
    defaultMessage: "Gagal Menghapus Cabang",
  },
  officesToastDeleteErrorFallback: {
    id: "admin.offices.toast.deleteErrorFallback",
    defaultMessage: "Terjadi kesalahan saat menghapus lokasi kantor.",
  },
  officesToastCoordsTitle: {
    id: "admin.offices.toast.coordsTitle",
    defaultMessage: "Koordinat Diekstrak",
  },
});

export const adminValueMessages = {
  facilitiesLoadError: {
    id: "admin.facilities.loadError",
    defaultMessage: "Gagal memuat data fasilitas: {message}",
  },
  facilitiesToastCreateDescription: {
    id: "admin.facilities.toast.createDescription",
    defaultMessage:
      'Fasilitas "{name}" berhasil ditambahkan ke master data.',
  },
  facilitiesToastUpdateDescription: {
    id: "admin.facilities.toast.updateDescription",
    defaultMessage: 'Fasilitas "{name}" berhasil diperbarui.',
  },
  facilitiesDeleteDialogDescription: {
    id: "admin.facilities.deleteDialog.description",
    defaultMessage:
      'Apakah Anda yakin ingin menghapus fasilitas "{name}" dari master data? Tindakan ini tidak dapat dibatalkan.',
  },
  officesLoadError: {
    id: "admin.offices.loadError",
    defaultMessage: "Gagal memuat data kantor: {message}",
  },
  officesToastSaveDescription: {
    id: "admin.offices.toast.saveDescription",
    defaultMessage: "Lokasi {name} berhasil disimpan.",
  },
  officesToastRestoreDescription: {
    id: "admin.offices.toast.restoreDescription",
    defaultMessage: "Lokasi kantor {name} berhasil dipulihkan.",
  },
  officesToastDeleteDescription: {
    id: "admin.offices.toast.deleteDescription",
    defaultMessage: "Lokasi kantor {name} berhasil dihapus.",
  },
  officesMetricsCityCount: {
    id: "admin.offices.metrics.cityCount",
    defaultMessage: "{count} Kota",
  },
  officesToastCoordsDescription: {
    id: "admin.offices.toast.coordsDescription",
    defaultMessage:
      "Latitude ({latitude}) & Longitude ({longitude}) terisi otomatis dari tautan Google Maps.",
  },
} satisfies Record<string, MessageDescriptor>;
