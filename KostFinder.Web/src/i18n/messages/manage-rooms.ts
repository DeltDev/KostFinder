import { defineMessages, type MessageDescriptor } from "react-intl";

export const manageRoomMessages = defineMessages({
  backToKostManagement: {
    id: "manageRooms.backToKostManagement",
    defaultMessage: "Kembali ke Manajemen Kost",
  },
  back: {
    id: "manageRooms.back",
    defaultMessage: "Kembali",
  },
  retry: {
    id: "manageRooms.retry",
    defaultMessage: "Coba Lagi",
  },
  addRoom: {
    id: "manageRooms.addRoom",
    defaultMessage: "Tambah Tipe Kamar",
  },
  pageDescription: {
    id: "manageRooms.page.description",
    defaultMessage:
      "Atur harga, foto, spesifikasi, dan sesuaikan ketersediaan unit kosong.",
  },
  notFoundKostTitle: {
    id: "manageRooms.notFound.kostTitle",
    defaultMessage: "Data Kost Tidak Ditemukan",
  },
  notFoundKostDescription: {
    id: "manageRooms.notFound.kostDescription",
    defaultMessage:
      "Properti kost tidak ditemukan atau gagal dimuat dari server.",
  },
  notFoundCreateTitle: {
    id: "manageRooms.notFound.createTitle",
    defaultMessage: "Properti Kost Tidak Ditemukan",
  },
  notFoundCreateDescription: {
    id: "manageRooms.notFound.createDescription",
    defaultMessage:
      "Data properti kost tidak ditemukan atau gagal dimuat dari server.",
  },
  notFoundRoomTitle: {
    id: "manageRooms.notFound.roomTitle",
    defaultMessage: "Tipe Kamar Tidak Ditemukan",
  },
  notFoundRoomDescription: {
    id: "manageRooms.notFound.roomDescription",
    defaultMessage:
      "Data tipe kamar tidak ditemukan atau gagal dimuat dari server.",
  },
  metricsTotalTypes: {
    id: "manageRooms.metrics.totalTypes",
    defaultMessage: "Total Varian Kamar",
  },
  metricsAvailableRooms: {
    id: "manageRooms.metrics.availableRooms",
    defaultMessage: "Kamar Siap Huni",
  },
  metricsLowestPrice: {
    id: "manageRooms.metrics.lowestPrice",
    defaultMessage: "Tarif Termurah (Base Price)",
  },
  perMonth: {
    id: "manageRooms.price.perMonth",
    defaultMessage: "/bln",
  },
  searchPlaceholder: {
    id: "manageRooms.table.searchPlaceholder",
    defaultMessage: "Cari tipe kamar atau fasilitas...",
  },
  clearSearch: {
    id: "manageRooms.table.clearSearch",
    defaultMessage: "Hapus pencarian",
  },
  filterTitle: {
    id: "manageRooms.table.filterTitle",
    defaultMessage: "Filter Tipe Kamar",
  },
  filter: {
    id: "manageRooms.table.filter",
    defaultMessage: "Filter",
  },
  availabilityLabel: {
    id: "manageRooms.table.availabilityLabel",
    defaultMessage: "Ketersediaan Kamar",
  },
  availabilityAll: {
    id: "manageRooms.table.availabilityAll",
    defaultMessage: "Semua Ketersediaan",
  },
  availabilityAvailable: {
    id: "manageRooms.table.availabilityAvailable",
    defaultMessage: "Kamar Kosong (Tersedia)",
  },
  availabilityFull: {
    id: "manageRooms.table.availabilityFull",
    defaultMessage: "Kamar Penuh",
  },
  resetFilter: {
    id: "manageRooms.table.resetFilter",
    defaultMessage: "Reset Filter",
  },
  reset: {
    id: "manageRooms.table.reset",
    defaultMessage: "Reset",
  },
  viewTable: {
    id: "manageRooms.table.viewTable",
    defaultMessage: "Tampilan Tabel",
  },
  viewGrid: {
    id: "manageRooms.table.viewGrid",
    defaultMessage: "Tampilan Grid Kartu",
  },
  emptyTitle: {
    id: "manageRooms.table.emptyTitle",
    defaultMessage: "Belum ada tipe kamar yang didaftarkan",
  },
  emptyNoMatchTitle: {
    id: "manageRooms.table.emptyNoMatchTitle",
    defaultMessage: "Tidak ada tipe kamar yang cocok",
  },
  emptyDescription: {
    id: "manageRooms.table.emptyDescription",
    defaultMessage:
      "Daftarkan tipe kamar pertama kost ini agar tarif termurah dapat dihitung dan listing siap ditayangkan.",
  },
  emptyNoMatchDescription: {
    id: "manageRooms.table.emptyNoMatchDescription",
    defaultMessage:
      "Coba ubah kata kunci pencarian atau sesuaikan filter ketersediaan kamar.",
  },
  emptyAddFirst: {
    id: "manageRooms.table.emptyAddFirst",
    defaultMessage: "Tambah Tipe Kamar Pertama",
  },
  tableRoomType: {
    id: "manageRooms.table.roomType",
    defaultMessage: "Tipe Kamar",
  },
  tableFacilities: {
    id: "manageRooms.table.facilities",
    defaultMessage: "Fasilitas",
  },
  tablePrice: {
    id: "manageRooms.table.price",
    defaultMessage: "Tarif Sewa",
  },
  tableAvailability: {
    id: "manageRooms.table.availability",
    defaultMessage: "Ketersediaan",
  },
  tableActions: {
    id: "manageRooms.table.actions",
    defaultMessage: "Aksi",
  },
  photoFallback: {
    id: "manageRooms.room.photoFallback",
    defaultMessage: "Foto kamar",
  },
  noPhoto: {
    id: "manageRooms.room.noPhoto",
    defaultMessage: "Belum ada foto",
  },
  actionsMenu: {
    id: "manageRooms.room.actionsMenu",
    defaultMessage: "Menu Aksi",
  },
  actionsLabel: {
    id: "manageRooms.room.actionsLabel",
    defaultMessage: "Aksi Kamar",
  },
  updateAvailability: {
    id: "manageRooms.room.updateAvailability",
    defaultMessage: "Ubah Ketersediaan",
  },
  editRoomType: {
    id: "manageRooms.room.editType",
    defaultMessage: "Ubah Tipe Kamar",
  },
  deleteRoomType: {
    id: "manageRooms.room.deleteType",
    defaultMessage: "Hapus Tipe Kamar",
  },
  full: {
    id: "manageRooms.room.full",
    defaultMessage: "Penuh",
  },
  vacantRooms: {
    id: "manageRooms.room.vacantRooms",
    defaultMessage: "Kamar Kosong:",
  },
  deleteSuccessTitle: {
    id: "manageRooms.deleteDialog.successTitle",
    defaultMessage: "Tipe Kamar Dihapus",
  },
  deleteErrorTitle: {
    id: "manageRooms.deleteDialog.errorTitle",
    defaultMessage: "Gagal Menghapus Tipe Kamar",
  },
  deleteErrorDescription: {
    id: "manageRooms.deleteDialog.errorDescription",
    defaultMessage: "Terjadi kesalahan saat menghapus tipe kamar.",
  },
  deleteTitle: {
    id: "manageRooms.deleteDialog.title",
    defaultMessage: "Hapus Tipe kamar?",
  },
  deleteSubtitle: {
    id: "manageRooms.deleteDialog.subtitle",
    defaultMessage: "Konfirmasi penghapusan unit tipe kamar",
  },
  deleteLastRoomTitle: {
    id: "manageRooms.deleteDialog.lastRoomTitle",
    defaultMessage: "⚠️ Peringatan: Ini Adalah Tipe Kamar Terakhir",
  },
  deleting: {
    id: "manageRooms.deleteDialog.deleting",
    defaultMessage: "Menghapus...",
  },
  confirmDelete: {
    id: "manageRooms.deleteDialog.confirmDelete",
    defaultMessage: "Hapus Kamar",
  },
  formCreateTitle: {
    id: "manageRooms.form.createTitle",
    defaultMessage: "Tambah Tipe Kamar Baru",
  },
  formCreateDescription: {
    id: "manageRooms.form.createDescription",
    defaultMessage:
      "Lengkapi rincian nama tipe, tarif bulanan, ketersediaan unit, fasilitas dalam kamar, dan galeri foto.",
  },
  formEditDescription: {
    id: "manageRooms.form.editDescription",
    defaultMessage:
      "Perbarui spesifikasi, tarif bulanan, ketersediaan unit, fasilitas dalam kamar, dan galeri foto.",
  },
  sectionBasicTitle: {
    id: "manageRooms.form.sectionBasicTitle",
    defaultMessage: "1. Informasi Dasar & Tarif",
  },
  sectionBasicDescription: {
    id: "manageRooms.form.sectionBasicDescription",
    defaultMessage:
      "Atur nama varian kamar, ketersediaan kamar kosong, dimensi kamar, dan harga sewa bulanan",
  },
  nameLabel: {
    id: "manageRooms.form.nameLabel",
    defaultMessage: "Nama Tipe Kamar",
  },
  namePlaceholder: {
    id: "manageRooms.form.namePlaceholder",
    defaultMessage: "Contoh: Standard Room, Deluxe AC, VIP King Size...",
  },
  priceLabel: {
    id: "manageRooms.form.priceLabel",
    defaultMessage: "Tarif Sewa Per Bulan (Rp)",
  },
  pricePlaceholder: {
    id: "manageRooms.form.pricePlaceholder",
    defaultMessage: "Contoh: 1250000",
  },
  availableLabel: {
    id: "manageRooms.form.availableLabel",
    defaultMessage: "Jumlah Kamar Tersedia (Siap Huni)",
  },
  availablePlaceholder: {
    id: "manageRooms.form.availablePlaceholder",
    defaultMessage: "Contoh: 3",
  },
  lengthLabel: {
    id: "manageRooms.form.lengthLabel",
    defaultMessage: "Panjang Kamar (meter)",
  },
  lengthPlaceholder: {
    id: "manageRooms.form.lengthPlaceholder",
    defaultMessage: "Contoh: 3.5",
  },
  widthLabel: {
    id: "manageRooms.form.widthLabel",
    defaultMessage: "Lebar Kamar (meter)",
  },
  widthPlaceholder: {
    id: "manageRooms.form.widthPlaceholder",
    defaultMessage: "Contoh: 3.0",
  },
  descriptionLabel: {
    id: "manageRooms.form.descriptionLabel",
    defaultMessage: "Deskripsi & Keunggulan Kamar (Opsional)",
  },
  descriptionPlaceholder: {
    id: "manageRooms.form.descriptionPlaceholder",
    defaultMessage:
      "Jelaskan keunggulan tipe kamar ini, tata letak, pencahayaan alami, atau fasilitas unik lainnya...",
  },
  sectionFacilitiesTitle: {
    id: "manageRooms.form.sectionFacilitiesTitle",
    defaultMessage: "2. Fasilitas di Dalam Kamar",
  },
  sectionFacilitiesDescription: {
    id: "manageRooms.form.sectionFacilitiesDescription",
    defaultMessage:
      "Fasilitas pribadi yang disediakan di dalam setiap unit kamar tipe ini",
  },
  sectionPhotosTitle: {
    id: "manageRooms.form.sectionPhotosTitle",
    defaultMessage: "3. Galeri Foto Tipe Kamar",
  },
  sectionPhotosDescription: {
    id: "manageRooms.form.sectionPhotosDescription",
    defaultMessage:
      "Unggah foto sudut kamar, tempat tidur, kamar mandi dalam, dan jendela unit. Foto pertama otomatis menjadi Cover utama.",
  },
  primaryPhoto: {
    id: "manageRooms.form.primaryPhoto",
    defaultMessage: "Foto Utama (Cover)",
  },
  captionPlaceholder: {
    id: "manageRooms.form.captionPlaceholder",
    defaultMessage:
      "Contoh: Area Tempat Tidur, Kamar Mandi Dalam, Meja Kerja...",
  },
  setPrimaryPhoto: {
    id: "manageRooms.form.setPrimaryPhoto",
    defaultMessage: "Jadikan Foto Utama",
  },
  removePhoto: {
    id: "manageRooms.form.removePhoto",
    defaultMessage: "Hapus",
  },
  uploading: {
    id: "manageRooms.form.uploading",
    defaultMessage: "Sedang mengunggah foto ke server...",
  },
  uploadingHint: {
    id: "manageRooms.form.uploadingHint",
    defaultMessage: "Mohon tunggu beberapa saat",
  },
  addMorePhotos: {
    id: "manageRooms.form.addMorePhotos",
    defaultMessage: "Tambah Foto Kamar Lainnya",
  },
  choosePhotos: {
    id: "manageRooms.form.choosePhotos",
    defaultMessage: "Pilih atau Seret Foto-Foto Kamar ke Sini",
  },
  photoHint: {
    id: "manageRooms.form.photoHint",
    defaultMessage:
      "Bisa memilih beberapa foto sekaligus (JPG, PNG, atau WEBP, maks 5MB per file)",
  },
  chooseFile: {
    id: "manageRooms.form.chooseFile",
    defaultMessage: "Pilih File dari Komputer",
  },
  saving: {
    id: "manageRooms.form.saving",
    defaultMessage: "Menyimpan...",
  },
  saveEdit: {
    id: "manageRooms.form.saveEdit",
    defaultMessage: "Simpan Perubahan Kamar",
  },
  saveCreate: {
    id: "manageRooms.form.saveCreate",
    defaultMessage: "Daftarkan Tipe Kamar",
  },
  createSuccessTitle: {
    id: "manageRooms.form.createSuccessTitle",
    defaultMessage: "Tipe Kamar Ditambahkan",
  },
  createErrorTitle: {
    id: "manageRooms.form.createErrorTitle",
    defaultMessage: "Gagal Menambahkan Tipe Kamar",
  },
  createErrorDescription: {
    id: "manageRooms.form.createErrorDescription",
    defaultMessage:
      "Terjadi kesalahan saat menambahkan tipe kamar baru.",
  },
  updateSuccessTitle: {
    id: "manageRooms.form.updateSuccessTitle",
    defaultMessage: "Perubahan Disimpan",
  },
  updateErrorTitle: {
    id: "manageRooms.form.updateErrorTitle",
    defaultMessage: "Gagal Menyimpan Perubahan",
  },
  updateErrorDescription: {
    id: "manageRooms.form.updateErrorDescription",
    defaultMessage:
      "Terjadi kesalahan saat menyimpan perubahan tipe kamar.",
  },
  unsupportedFormatTitle: {
    id: "manageRooms.form.unsupportedFormatTitle",
    defaultMessage: "Format Tidak Didukung",
  },
  unsupportedFormatDescription: {
    id: "manageRooms.form.unsupportedFormatDescription",
    defaultMessage: "Gunakan format JPG, PNG, atau WEBP.",
  },
  fileTooLargeTitle: {
    id: "manageRooms.form.fileTooLargeTitle",
    defaultMessage: "Ukuran File Terlalu Besar",
  },
  fileTooLargeDescription: {
    id: "manageRooms.form.fileTooLargeDescription",
    defaultMessage: "Setiap file foto kamar maksimal berukuran 5MB.",
  },
  uploadSuccessTitle: {
    id: "manageRooms.form.uploadSuccessTitle",
    defaultMessage: "Foto Berhasil Ditambahkan",
  },
  uploadErrorTitle: {
    id: "manageRooms.form.uploadErrorTitle",
    defaultMessage: "Gagal Mengunggah Foto",
  },
  uploadErrorDescription: {
    id: "manageRooms.form.uploadErrorDescription",
    defaultMessage:
      "Terjadi kesalahan saat mengunggah foto ke server.",
  },
  primaryUpdatedTitle: {
    id: "manageRooms.form.primaryUpdatedTitle",
    defaultMessage: "Foto Utama Diperbarui",
  },
  primaryUpdatedDescription: {
    id: "manageRooms.form.primaryUpdatedDescription",
    defaultMessage:
      "Foto terpilih kini menjadi cover utama tipe kamar ini.",
  },
  draftTitle: {
    id: "manageRooms.form.draftTitle",
    defaultMessage: "Lanjutkan Draf Kamar?",
  },
  draftDescription: {
    id: "manageRooms.form.draftDescription",
    defaultMessage:
      "Kami menemukan draf tipe kamar yang belum selesai tersimpan di peramban Anda. Apakah Anda ingin melanjutkan pengisian dari draf ini atau memulai formulir baru?",
  },
  draftStartNew: {
    id: "manageRooms.form.draftStartNew",
    defaultMessage: "Mulai Baru",
  },
  draftContinue: {
    id: "manageRooms.form.draftContinue",
    defaultMessage: "Lanjutkan Draf",
  },
  formDraftRestoredTitle: {
    id: "manageRooms.form.draftRestoredTitle",
    defaultMessage: "Draf Dipulihkan",
  },
  formDraftRestoredDescription: {
    id: "manageRooms.form.draftRestoredDescription",
    defaultMessage: "Formulir telah diisi kembali dengan draf tersimpan.",
  },
  formDraftDiscardedTitle: {
    id: "manageRooms.form.draftDiscardedTitle",
    defaultMessage: "Draf Dibuang",
  },
  formDraftDiscardedDescription: {
    id: "manageRooms.form.draftDiscardedDescription",
    defaultMessage: "Memulai formulir baru yang bersih.",
  },
  availabilityTitle: {
    id: "manageRooms.availabilityDialog.title",
    defaultMessage: "Ubah Ketersediaan Kamar",
  },
  availabilityDialogLabel: {
    id: "manageRooms.availabilityDialog.label",
    defaultMessage: "Jumlah Kamar Siap Huni (Unit)",
  },
  availabilityDecrement: {
    id: "manageRooms.availabilityDialog.decrement",
    defaultMessage: "Kurangi 1 unit",
  },
  availabilityIncrement: {
    id: "manageRooms.availabilityDialog.increment",
    defaultMessage: "Tambah 1 unit",
  },
  availabilitySave: {
    id: "manageRooms.availabilityDialog.save",
    defaultMessage: "Simpan Perubahan",
  },
  availabilitySuccessTitle: {
    id: "manageRooms.availabilityDialog.successTitle",
    defaultMessage: "Ketersediaan Diperbarui",
  },
  availabilityErrorTitle: {
    id: "manageRooms.availabilityDialog.errorTitle",
    defaultMessage: "Gagal Mengubah Ketersediaan",
  },
  availabilityErrorDescription: {
    id: "manageRooms.availabilityDialog.errorDescription",
    defaultMessage:
      "Terjadi kesalahan saat mengubah ketersediaan kamar.",
  },
  stepperDecrement: {
    id: "manageRooms.stepper.decrement",
    defaultMessage: "Kurangi ketersediaan kamar",
  },
  stepperIncrement: {
    id: "manageRooms.stepper.increment",
    defaultMessage: "Tambah ketersediaan kamar",
  },
});

export const manageRoomValueMessages = {
  pageTitle: {
    id: "manageRooms.page.title",
    defaultMessage: "Kelola Kamar — {kostName}",
  },
  metricsTypesCount: {
    id: "manageRooms.metrics.typesCount",
    defaultMessage: "{count, plural, one {# Tipe} other {# Tipe}}",
  },
  metricsUnits: {
    id: "manageRooms.metrics.units",
    defaultMessage: "{count, plural, one {# Unit} other {# Unit}}",
  },
  roomSize: {
    id: "manageRooms.room.size",
    defaultMessage: "Ukuran: {length} x {width} m",
  },
  roomAvailableCount: {
    id: "manageRooms.room.availableCount",
    defaultMessage: "{count, plural, one {# Tersedia} other {# Tersedia}}",
  },
  roomMoreFacilities: {
    id: "manageRooms.room.moreFacilities",
    defaultMessage: "+{count} lainnya",
  },
  deleteSuccessDescription: {
    id: "manageRooms.deleteDialog.successDescription",
    defaultMessage: 'Tipe kamar "{roomName}" berhasil dihapus.',
  },
  deleteDescriptionPrefix: {
    id: "manageRooms.deleteDialog.descriptionPrefix",
    defaultMessage: 'Apakah Anda yakin ingin menghapus tipe kamar "',
  },
  deleteDescriptionSuffix: {
    id: "manageRooms.deleteDialog.descriptionSuffix",
    defaultMessage:
      '". Harga termurah kost (Base Price Monthly) akan otomatis dikalkulasi ulang berdasarkan sisa tipe kamar yang masih aktif.',
  },
  deleteConfirmation: {
    id: "manageRooms.deleteDialog.confirmation",
    defaultMessage:
      'Apakah Anda yakin ingin menghapus tipe kamar <strong>"{roomName}"</strong>?',
  },
  deleteLastRoomDescription: {
    id: "manageRooms.deleteDialog.lastRoomDescription",
    defaultMessage:
      "Menghapus tipe kamar terakhir akan mereset tarif termurah kost menjadi Rp 0, dan otomatis mengembalikan status tayang kost menjadi <strong>Draft</strong>.",
  },
  deleteRecalculateDescription: {
    id: "manageRooms.deleteDialog.recalculateDescription",
    defaultMessage:
      "Harga termurah kost (<em>Base Price Monthly</em>) akan otomatis dikalkulasi ulang berdasarkan sisa tipe kamar yang masih aktif.",
  },
  formFacilitiesSelected: {
    id: "manageRooms.form.facilitiesSelected",
    defaultMessage:
      "{count, plural, one {# fasilitas dipilih} other {# fasilitas dipilih}}",
  },
  formPhotoCount: {
    id: "manageRooms.form.photoCount",
    defaultMessage: "{count, plural, one {# Foto} other {# Foto}}",
  },
  formPhotoAlt: {
    id: "manageRooms.form.photoAlt",
    defaultMessage: "Foto kamar {index}",
  },
  formCaptionLabel: {
    id: "manageRooms.form.captionLabel",
    defaultMessage: "Keterangan / Caption Foto #{index}",
  },
  formCreateSuccessDescription: {
    id: "manageRooms.form.createSuccessDescription",
    defaultMessage: 'Tipe kamar "{roomName}" berhasil didaftarkan.',
  },
  formUpdateSuccessDescription: {
    id: "manageRooms.form.updateSuccessDescription",
    defaultMessage: 'Data tipe kamar "{roomName}" berhasil diperbarui.',
  },
  formUploadSuccessDescription: {
    id: "manageRooms.form.uploadSuccessDescription",
    defaultMessage:
      "{count, plural, one {# foto berhasil diunggah ke server.} other {# foto berhasil diunggah ke server.}}",
  },
  formDraftMessage: {
    id: "manageRooms.form.draftMessage",
    defaultMessage:
      "Kami menemukan draf isian tipe kamar yang belum tersimpan. Draf terakhir diperbarui <strong>{savedAt}</strong>.",
  },
  formDraftHint: {
    id: "manageRooms.form.draftHint",
    defaultMessage:
      "Pilih <strong>Lanjutkan Draf</strong> untuk melanjutkan isian sebelumnya, atau <strong>Mulai Baru</strong> untuk mengabaikannya.",
  },
  availabilityDescription: {
    id: "manageRooms.availabilityDialog.description",
    defaultMessage:
      "Tentukan jumlah unit kamar kosong untuk tipe kamar <strong>{roomName}</strong>.",
  },
  availabilitySuccessDescription: {
    id: "manageRooms.availabilityDialog.successDescription",
    defaultMessage:
      "Ketersediaan tipe kamar {roomName} berhasil diubah menjadi {count} unit.",
  },
} satisfies Record<string, MessageDescriptor>;
