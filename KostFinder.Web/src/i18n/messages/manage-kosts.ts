import { defineMessages, type MessageDescriptor } from "react-intl";

export const manageKostMessages = defineMessages({
  pageAdminTitle: {
    id: "manageKosts.page.adminTitle",
    defaultMessage: "Manajemen Properti Kost",
  },
  pageAdminDescription: {
    id: "manageKosts.page.adminDescription",
    defaultMessage:
      "Kelola semua listing properti kost mitra, delegasikan kepemilikan akun Kost Owner, dan pantau ketersediaan kamar.",
  },
  pageOwnerTitle: {
    id: "manageKosts.page.ownerTitle",
    defaultMessage: "Kelola Properti Kost",
  },
  pageOwnerDescription: {
    id: "manageKosts.page.ownerDescription",
    defaultMessage:
      "Kelola daftar kamar kost Anda, perbarui ketersediaan unit kosong secara instan, dan pastikan data listing selalu mutakhir.",
  },
  addKost: {
    id: "manageKosts.page.addKost",
    defaultMessage: "Tambah Kost Baru",
  },
  notFoundTitle: {
    id: "manageKosts.edit.notFoundTitle",
    defaultMessage: "Properti Tidak Ditemukan",
  },
  notFoundDescription: {
    id: "manageKosts.edit.notFoundDescription",
    defaultMessage:
      "Properti kost dengan ID tersebut tidak dapat ditemukan atau telah dihapus.",
  },
  backToList: {
    id: "manageKosts.edit.backToList",
    defaultMessage: "Kembali ke Kelola Kost",
  },
  statusPublic: {
    id: "manageKosts.status.public",
    defaultMessage: "Publik",
  },
  statusPrivate: {
    id: "manageKosts.status.private",
    defaultMessage: "Privat",
  },
  kostTypeMale: {
    id: "manageKosts.kostType.male",
    defaultMessage: "Putra",
  },
  kostTypeFemale: {
    id: "manageKosts.kostType.female",
    defaultMessage: "Putri",
  },
  kostTypeMixed: {
    id: "manageKosts.kostType.mixed",
    defaultMessage: "Campur",
  },
  kostTypeUnknownOption: {
    id: "manageKosts.kostType.unknownOption",
    defaultMessage: "Belum Diketahui / Tidak Tahu",
  },
  kostTypeMaleOption: {
    id: "manageKosts.kostType.maleOption",
    defaultMessage: "Putra (Khusus Pria)",
  },
  kostTypeFemaleOption: {
    id: "manageKosts.kostType.femaleOption",
    defaultMessage: "Putri (Khusus Wanita)",
  },
  kostTypeMixedOption: {
    id: "manageKosts.kostType.mixedOption",
    defaultMessage: "Campur (Pria & Wanita)",
  },
  notAssigned: {
    id: "manageKosts.common.notAssigned",
    defaultMessage: "Belum Di-assign",
  },
  notLinked: {
    id: "manageKosts.common.notLinked",
    defaultMessage: "Belum Ditautkan",
  },
  perMonth: {
    id: "manageKosts.common.perMonth",
    defaultMessage: "/ bln",
  },
  partnerBadge: {
    id: "manageKosts.common.partnerBadge",
    defaultMessage: "Mitra FMLX",
  },
  officeFallback: {
    id: "manageKosts.common.officeFallback",
    defaultMessage: "kantor",
  },
  actionMenu: {
    id: "manageKosts.common.actionMenu",
    defaultMessage: "Menu Aksi",
  },
  propertyActions: {
    id: "manageKosts.common.propertyActions",
    defaultMessage: "Aksi Properti",
  },
  manageRooms: {
    id: "manageKosts.common.manageRooms",
    defaultMessage: "Kelola Ruangan",
  },
  editInfo: {
    id: "manageKosts.common.editInfo",
    defaultMessage: "Ubah Informasi",
  },
  viewInCatalog: {
    id: "manageKosts.common.viewInCatalog",
    defaultMessage: "Lihat di Katalog",
  },
  changeStatus: {
    id: "manageKosts.common.changeStatus",
    defaultMessage: "Ubah Status",
  },
  changeOwner: {
    id: "manageKosts.common.changeOwner",
    defaultMessage: "Ganti Pemilik",
  },
  linkOwner: {
    id: "manageKosts.common.linkOwner",
    defaultMessage: "Tautkan Pemilik",
  },
  deleteKost: {
    id: "manageKosts.common.deleteKost",
    defaultMessage: "Hapus Kost",
  },
  facilityCategoryRoomTitle: {
    id: "manageKosts.facilityCategory.room.title",
    defaultMessage: "Fasilitas Kamar (Pribadi)",
  },
  facilityCategoryRoomSubtitle: {
    id: "manageKosts.facilityCategory.room.subtitle",
    defaultMessage: "Fasilitas yang disediakan di dalam setiap unit kamar",
  },
  facilityCategorySharedTitle: {
    id: "manageKosts.facilityCategory.shared.title",
    defaultMessage: "Fasilitas Bersama",
  },
  facilityCategorySharedSubtitle: {
    id: "manageKosts.facilityCategory.shared.subtitle",
    defaultMessage:
      "Sarana yang dapat dipakai bersama oleh seluruh penghuni kost",
  },
  facilityCategoryEnvironmentTitle: {
    id: "manageKosts.facilityCategory.environment.title",
    defaultMessage: "Keamanan & Lingkungan",
  },
  facilityCategoryEnvironmentSubtitle: {
    id: "manageKosts.facilityCategory.environment.subtitle",
    defaultMessage:
      "Proteksi keamanan lingkungan bagi kenyamanan penghuni",
  },
  facilityCategoryPolicyTitle: {
    id: "manageKosts.facilityCategory.policy.title",
    defaultMessage: "Kebijakan & Ketentuan Sewa",
  },
  facilityCategoryPolicySubtitle: {
    id: "manageKosts.facilityCategory.policy.subtitle",
    defaultMessage:
      "Ketentuan operasional dan sewa yang berlaku bagi penghuni",
  },
  listSearchPlaceholder: {
    id: "manageKosts.list.searchPlaceholder",
    defaultMessage: "Cari properti berdasarkan nama, alamat, atau pemilik...",
  },
  listClearSearch: {
    id: "manageKosts.list.clearSearch",
    defaultMessage: "Hapus pencarian",
  },
  listFilterTitle: {
    id: "manageKosts.list.filterTitle",
    defaultMessage: "Filter Properti",
  },
  listFilter: {
    id: "manageKosts.list.filter",
    defaultMessage: "Filter",
  },
  listStatusLabel: {
    id: "manageKosts.list.statusLabel",
    defaultMessage: "Status Listing",
  },
  listAllStatuses: {
    id: "manageKosts.list.allStatuses",
    defaultMessage: "Semua Status",
  },
  listTypeLabel: {
    id: "manageKosts.list.typeLabel",
    defaultMessage: "Tipe Kost",
  },
  listAllTypes: {
    id: "manageKosts.list.allTypes",
    defaultMessage: "Semua Tipe",
  },
  listOwnershipLabel: {
    id: "manageKosts.list.ownershipLabel",
    defaultMessage: "Delegasi Pemilik",
  },
  listAllProperties: {
    id: "manageKosts.list.allProperties",
    defaultMessage: "Semua Properti",
  },
  listAssigned: {
    id: "manageKosts.list.assigned",
    defaultMessage: "Sudah Ditautkan",
  },
  listResetFilter: {
    id: "manageKosts.list.resetFilter",
    defaultMessage: "Reset Filter",
  },
  listReset: {
    id: "manageKosts.list.reset",
    defaultMessage: "Reset",
  },
  listTableView: {
    id: "manageKosts.list.tableView",
    defaultMessage: "Tampilan Tabel",
  },
  listGridView: {
    id: "manageKosts.list.gridView",
    defaultMessage: "Tampilan Grid Kartu",
  },
  rowsPerPage: {
    id: "manageKosts.list.pagination.rowsPerPage",
    defaultMessage: "Baris per halaman:",
  },
  paginationShowing: {
    id: "manageKosts.list.pagination.showing",
    defaultMessage: "Menampilkan",
  },
  paginationOf: {
    id: "manageKosts.list.pagination.of",
    defaultMessage: "dari",
  },
  paginationProperties: {
    id: "manageKosts.list.pagination.properties",
    defaultMessage: "properti kost",
  },
  listGridEmptyTitle: {
    id: "manageKosts.list.grid.emptyTitle",
    defaultMessage: "Belum ada kost ditemukan",
  },
  listGridEmptyDescription: {
    id: "manageKosts.list.grid.emptyDescription",
    defaultMessage:
      "Tidak ada properti kost yang cocok dengan filter atau pencarian Anda.",
  },
  listTableEmpty: {
    id: "manageKosts.list.table.empty",
    defaultMessage:
      "Tidak ada properti kost yang cocok dengan kriteria pencarian.",
  },
  metricsTotal: {
    id: "manageKosts.metrics.total",
    defaultMessage: "Total Properti",
  },
  metricsPublic: {
    id: "manageKosts.metrics.public",
    defaultMessage: "Listing Publik",
  },
  metricsPrivate: {
    id: "manageKosts.metrics.private",
    defaultMessage: "Listing Privat",
  },
  metricsAvailableRooms: {
    id: "manageKosts.metrics.availableRooms",
    defaultMessage: "Kamar Tersedia",
  },
  cardFallbackName: {
    id: "manageKosts.card.fallbackName",
    defaultMessage: "Properti Kost",
  },
  cardRentPrice: {
    id: "manageKosts.card.rentPrice",
    defaultMessage: "Harga Sewa:",
  },
  cardOwner: {
    id: "manageKosts.card.owner",
    defaultMessage: "Pemilik:",
  },
  cardStatus: {
    id: "manageKosts.card.status",
    defaultMessage: "Status:",
  },
  tableProperty: {
    id: "manageKosts.table.property",
    defaultMessage: "Properti Kost",
  },
  tableTypeAndPartner: {
    id: "manageKosts.table.typeAndPartner",
    defaultMessage: "Tipe & Mitra",
  },
  tableOwner: {
    id: "manageKosts.table.owner",
    defaultMessage: "Pemilik (Owner)",
  },
  tableRentPrice: {
    id: "manageKosts.table.rentPrice",
    defaultMessage: "Harga Sewa",
  },
  tableStatus: {
    id: "manageKosts.table.status",
    defaultMessage: "Status",
  },
  tableActions: {
    id: "manageKosts.table.actions",
    defaultMessage: "Aksi",
  },
  assignTitle: {
    id: "manageKosts.assign.title",
    defaultMessage: "Tautkan Pemilik Kost (Delegasi)",
  },
  assignDescriptionPrefix: {
    id: "manageKosts.assign.descriptionPrefix",
    defaultMessage: "Tautkan properti",
  },
  assignDescriptionSuffix: {
    id: "manageKosts.assign.descriptionSuffix",
    defaultMessage:
      "ke akun Kost Owner terdaftar agar pemilik dapat mengelola kamar secara mandiri.",
  },
  assignOwnerLabel: {
    id: "manageKosts.assign.ownerLabel",
    defaultMessage: "Pilih Kost Owner",
  },
  assignLoading: {
    id: "manageKosts.assign.loading",
    defaultMessage: "Memuat daftar Kost Owner...",
  },
  assignPlaceholder: {
    id: "manageKosts.assign.placeholder",
    defaultMessage: "Cari atau pilih Kost Owner...",
  },
  assignEmpty: {
    id: "manageKosts.assign.empty",
    defaultMessage: "Kost Owner tidak ditemukan.",
  },
  assignLoadErrorTitle: {
    id: "manageKosts.assign.loadErrorTitle",
    defaultMessage: "Gagal memuat daftar Kost Owner",
  },
  assignLoadErrorDescription: {
    id: "manageKosts.assign.loadErrorDescription",
    defaultMessage: "Terjadi kesalahan saat memuat data.",
  },
  assignRetry: {
    id: "manageKosts.assign.retry",
    defaultMessage: "Coba Lagi",
  },
  assignNoOwners: {
    id: "manageKosts.assign.noOwners",
    defaultMessage: "Belum ada akun Kost Owner terdaftar.",
  },
  assignSave: {
    id: "manageKosts.assign.save",
    defaultMessage: "Simpan Delegasi",
  },
  assignUnassignedOwner: {
    id: "manageKosts.assign.unassignedOwner",
    defaultMessage: "Belum Ada Pemilik",
  },
  assignNoName: {
    id: "manageKosts.assign.noName",
    defaultMessage: "Tanpa Nama",
  },
  assignCurrentOwner: {
    id: "manageKosts.assign.currentOwner",
    defaultMessage: "Pemilik saat ini",
  },
  assignNewOwner: {
    id: "manageKosts.assign.newOwner",
    defaultMessage: "pemilik baru",
  },
  assignLinkedTitle: {
    id: "manageKosts.assign.linkedTitle",
    defaultMessage: "Kepemilikan Ditautkan",
  },
  assignUnlinkedTitle: {
    id: "manageKosts.assign.unlinkedTitle",
    defaultMessage: "Kepemilikan Dicabut",
  },
  assignErrorTitle: {
    id: "manageKosts.assign.errorTitle",
    defaultMessage: "Gagal Menyimpan Delegasi",
  },
  assignErrorDescription: {
    id: "manageKosts.assign.errorDescription",
    defaultMessage:
      "Terjadi kesalahan saat menyimpan delegasi kepemilikan.",
  },
  deleteTitle: {
    id: "manageKosts.delete.title",
    defaultMessage: "Hapus Properti Kost?",
  },
  deleteDescriptionPrefix: {
    id: "manageKosts.delete.descriptionPrefix",
    defaultMessage: "Apakah Anda yakin ingin menghapus properti kost",
  },
  deleteDescriptionSuffix: {
    id: "manageKosts.delete.descriptionSuffix",
    defaultMessage:
      "? Properti kost beserta seluruh kamar dan fasilitasnya tidak akan lagi ditampilkan di katalog publik.",
  },
  deleteFallbackName: {
    id: "manageKosts.delete.fallbackName",
    defaultMessage: "ini",
  },
  deleteDeletedTitle: {
    id: "manageKosts.delete.deletedTitle",
    defaultMessage: "Kost Dihapus",
  },
  deleteDeleteErrorTitle: {
    id: "manageKosts.delete.deleteErrorTitle",
    defaultMessage: "Gagal Menghapus Kost",
  },
  deleteDeleteErrorDescription: {
    id: "manageKosts.delete.deleteErrorDescription",
    defaultMessage: "Terjadi kesalahan saat menghapus properti kost.",
  },
  deleteRestoredTitle: {
    id: "manageKosts.delete.restoredTitle",
    defaultMessage: "Kost Dipulihkan",
  },
  deleteRestoreErrorTitle: {
    id: "manageKosts.delete.restoreErrorTitle",
    defaultMessage: "Gagal Memulihkan Kost",
  },
  deleteRestoreErrorDescription: {
    id: "manageKosts.delete.restoreErrorDescription",
    defaultMessage: "Terjadi kesalahan saat memulihkan properti kost.",
  },
  deleteUndo: {
    id: "manageKosts.delete.undo",
    defaultMessage: "Urungkan",
  },
  draftTitle: {
    id: "manageKosts.draft.title",
    defaultMessage: "Pulihkan Draf Formulir?",
  },
  draftDescription: {
    id: "manageKosts.draft.description",
    defaultMessage:
      "Kami menemukan draf pendaftaran kost yang belum selesai tersimpan di peramban Anda. Apakah Anda ingin melanjutkan pengisian dari draf ini atau memulai formulir baru?",
  },
  draftStartNew: {
    id: "manageKosts.draft.startNew",
    defaultMessage: "Mulai Baru",
  },
  draftContinue: {
    id: "manageKosts.draft.continue",
    defaultMessage: "Lanjutkan Draf",
  },
  formEditTitle: {
    id: "manageKosts.form.editTitle",
    defaultMessage: "Edit Data Kost",
  },
  formCreateTitle: {
    id: "manageKosts.form.createTitle",
    defaultMessage: "Daftarkan Kost Baru",
  },
  formEditDescription: {
    id: "manageKosts.form.editDescription",
    defaultMessage:
      "Perbarui rincian tipe, fasilitas, kontak pemilik, dan galeri foto kost.",
  },
  formCreateDescription: {
    id: "manageKosts.form.createDescription",
    defaultMessage:
      "Lengkapi rincian properti kost. Kost yang baru dibuat akan disimpan sebagai draf terlebih dahulu.",
  },
  formSaving: {
    id: "manageKosts.form.saving",
    defaultMessage: "Menyimpan...",
  },
  formSaveChanges: {
    id: "manageKosts.form.saveChanges",
    defaultMessage: "Simpan Perubahan Kost",
  },
  formSaveDraft: {
    id: "manageKosts.form.saveDraft",
    defaultMessage: "Simpan Sebagai Draf",
  },
  formCreatedTitle: {
    id: "manageKosts.form.createdTitle",
    defaultMessage: "Kost Berhasil Didaftarkan",
  },
  formCreateErrorTitle: {
    id: "manageKosts.form.createErrorTitle",
    defaultMessage: "Gagal Mendaftarkan Kost",
  },
  formCreateErrorDescription: {
    id: "manageKosts.form.createErrorDescription",
    defaultMessage:
      "Terjadi kesalahan saat menyimpan data properti kost.",
  },
  formUpdatedTitle: {
    id: "manageKosts.form.updatedTitle",
    defaultMessage: "Perubahan Disimpan",
  },
  formUpdateErrorTitle: {
    id: "manageKosts.form.updateErrorTitle",
    defaultMessage: "Gagal Memperbarui Kost",
  },
  formUpdateErrorDescription: {
    id: "manageKosts.form.updateErrorDescription",
    defaultMessage:
      "Terjadi kesalahan saat memperbarui data properti kost.",
  },
  formDraftRestoredTitle: {
    id: "manageKosts.form.draftRestoredTitle",
    defaultMessage: "Draf Dipulihkan",
  },
  formDraftRestoredDescription: {
    id: "manageKosts.form.draftRestoredDescription",
    defaultMessage: "Formulir telah diisi kembali dengan draf tersimpan.",
  },
  formDraftDiscardedTitle: {
    id: "manageKosts.form.draftDiscardedTitle",
    defaultMessage: "Draf Dibuang",
  },
  formDraftDiscardedDescription: {
    id: "manageKosts.form.draftDiscardedDescription",
    defaultMessage: "Memulai formulir baru yang bersih.",
  },
  formPhotoRequiredTitle: {
    id: "manageKosts.form.photoRequiredTitle",
    defaultMessage: "Foto Diperlukan",
  },
  formPhotoRequiredDescription: {
    id: "manageKosts.form.photoRequiredDescription",
    defaultMessage:
      "Harap unggah minimal 1 foto untuk properti kost Anda.",
  },
  formIncompleteTitle: {
    id: "manageKosts.form.incompleteTitle",
    defaultMessage: "Formulir Belum Lengkap",
  },
  formIncompleteDescription: {
    id: "manageKosts.form.incompleteDescription",
    defaultMessage:
      "Mohon periksa kembali inputan Anda, ada data yang belum valid.",
  },
  formBasicTitle: {
    id: "manageKosts.form.basic.title",
    defaultMessage: "1. Informasi Dasar Kost",
  },
  formBasicDescription: {
    id: "manageKosts.form.basic.description",
    defaultMessage:
      "Nama properti, tipe penghuni, dan deskripsi singkat",
  },
  formBasicNameLabel: {
    id: "manageKosts.form.basic.nameLabel",
    defaultMessage: "Nama Kost",
  },
  formBasicNamePlaceholder: {
    id: "manageKosts.form.basic.namePlaceholder",
    defaultMessage: "Contoh: Kost Griya Asri Noborejo",
  },
  formBasicTypeLabel: {
    id: "manageKosts.form.basic.typeLabel",
    defaultMessage: "Tipe Penghuni Kost",
  },
  formBasicTypePlaceholder: {
    id: "manageKosts.form.basic.typePlaceholder",
    defaultMessage: "Pilih tipe penghuni...",
  },
  formBasicDescriptionLabel: {
    id: "manageKosts.form.basic.descriptionLabel",
    defaultMessage: "Deskripsi Kost & Lingkungan",
  },
  formBasicDescriptionPlaceholder: {
    id: "manageKosts.form.basic.descriptionPlaceholder",
    defaultMessage:
      "Ceritakan kelebihan kost, suasana lingkungan, jarak ke warung makan, dsb...",
  },
  formLocationTitle: {
    id: "manageKosts.form.location.title",
    defaultMessage: "2. Lokasi & Alamat Properti",
  },
  formLocationDescription: {
    id: "manageKosts.form.location.description",
    defaultMessage:
      "Alamat fisik lengkap, tautan Google Maps, serta koordinat GPS untuk menghitung jarak ke kantor Formulatrix",
  },
  formLocationAddressLabel: {
    id: "manageKosts.form.location.addressLabel",
    defaultMessage: "Alamat Lengkap",
  },
  formLocationAddressPlaceholder: {
    id: "manageKosts.form.location.addressPlaceholder",
    defaultMessage:
      "Contoh: Jl. Soekarno Hatta Gang Melati No. 12, Kelurahan Noborejo, Kec. Argomulyo, Kota Salatiga",
  },
  formLocationAddressHint: {
    id: "manageKosts.form.location.addressHint",
    defaultMessage:
      "Tuliskan nama jalan, nomor rumah, RT/RW, dan patokan sekitar agar mudah dijangkau.",
  },
  formLocationGmapsLabel: {
    id: "manageKosts.form.location.gmapsLabel",
    defaultMessage: "Tautan Google Maps (gmaps_url)",
  },
  formLocationGmapsHint: {
    id: "manageKosts.form.location.gmapsHint",
    defaultMessage:
      "Tempel tautan Google Maps kost Anda. Koordinat latitude & longitude akan diekstrak otomatis jika tersedia.",
  },
  formLocationCoordsTitle: {
    id: "manageKosts.form.location.coordsTitle",
    defaultMessage: "Koordinat Berhasil Diekstrak",
  },
  formFacilitiesTitle: {
    id: "manageKosts.form.facilities.title",
    defaultMessage: "3. Fasilitas & Kebijakan Kost",
  },
  formFacilitiesDescription: {
    id: "manageKosts.form.facilities.description",
    defaultMessage:
      "Pilih fasilitas dan ketentuan sewa yang disediakan, dikelompokkan berdasarkan kategori master data",
  },
  formFacilitiesEmpty: {
    id: "manageKosts.form.facilities.empty",
    defaultMessage: "Tidak ada data fasilitas yang tersedia dari server.",
  },
  formContactTitle: {
    id: "manageKosts.form.contact.title",
    defaultMessage: "4. Kontak Pengelola",
  },
  formContactDescription: {
    id: "manageKosts.form.contact.description",
    defaultMessage:
      "Narahubung pengelola yang dapat dihubungi oleh calon penyewa",
  },
  formContactNameLabel: {
    id: "manageKosts.form.contact.nameLabel",
    defaultMessage: "Nama Kontak Pengelola",
  },
  formContactNamePlaceholder: {
    id: "manageKosts.form.contact.namePlaceholder",
    defaultMessage: "Contoh: Budi Santoso / Ibu Siti",
  },
  formContactNameHint: {
    id: "manageKosts.form.contact.nameHint",
    defaultMessage:
      "Nama pemilik atau penjaga kost yang bertindak sebagai narahubung calon penyewa.",
  },
  formContactPhoneLabel: {
    id: "manageKosts.form.contact.phoneLabel",
    defaultMessage: "Nomor WhatsApp / Kontak Aktif",
  },
  formContactPhonePlaceholder: {
    id: "manageKosts.form.contact.phonePlaceholder",
    defaultMessage: "Contoh: 081234567890",
  },
  formContactPhoneHint: {
    id: "manageKosts.form.contact.phoneHint",
    defaultMessage:
      "Nomor WhatsApp aktif untuk menerima pesan obrolan langsung dari tombol WhatsApp di kartu kost.",
  },
  formGalleryTitle: {
    id: "manageKosts.form.gallery.title",
    defaultMessage: "5. Galeri Foto Properti Kost",
  },
  formGalleryDescription: {
    id: "manageKosts.form.gallery.description",
    defaultMessage:
      "Unggah foto tampak depan, lingkungan, serta fasilitas umum kost",
  },
  formGalleryPhotoLabel: {
    id: "manageKosts.form.gallery.photoLabel",
    defaultMessage: "Foto Properti Kost",
  },
  formGalleryPhotoHint: {
    id: "manageKosts.form.gallery.photoHint",
    defaultMessage:
      "Unggah beberapa foto kamar tidur, kamar mandi, fasad depan, dan fasilitas bersama. Foto pertama otomatis menjadi Cover utama.",
  },
  formGalleryUploadingTitle: {
    id: "manageKosts.form.gallery.uploadingTitle",
    defaultMessage: "Sedang Mengunggah Foto ke Server...",
  },
  formGalleryAddMore: {
    id: "manageKosts.form.gallery.addMore",
    defaultMessage: "Tambah Foto Kost Lainnya",
  },
  formGalleryDropTitle: {
    id: "manageKosts.form.gallery.dropTitle",
    defaultMessage: "Pilih atau Seret Foto-Foto Kost ke Sini",
  },
  formGalleryUploadingHint: {
    id: "manageKosts.form.gallery.uploadingHint",
    defaultMessage: "Mohon tunggu hingga proses unggah selesai",
  },
  formGalleryDropHint: {
    id: "manageKosts.form.gallery.dropHint",
    defaultMessage:
      "Bisa memilih beberapa foto sekaligus (JPG, PNG, atau WEBP, maks 5MB per file)",
  },
  formGalleryUploadingButton: {
    id: "manageKosts.form.gallery.uploadingButton",
    defaultMessage: "Mengunggah...",
  },
  formGalleryChooseFiles: {
    id: "manageKosts.form.gallery.chooseFiles",
    defaultMessage: "Pilih File dari Komputer",
  },
  formGalleryPrimaryBadge: {
    id: "manageKosts.form.gallery.primaryBadge",
    defaultMessage: "Foto Utama (Cover)",
  },
  formGalleryCaptionPlaceholder: {
    id: "manageKosts.form.gallery.captionPlaceholder",
    defaultMessage:
      "Contoh: Tampak Luar Fasad Depan, Kamar Tidur, Kamar Mandi...",
  },
  formGalleryPhotoActions: {
    id: "manageKosts.form.gallery.photoActions",
    defaultMessage: "Aksi foto",
  },
  formGallerySetCover: {
    id: "manageKosts.form.gallery.setCover",
    defaultMessage: "Jadikan Cover",
  },
  formGalleryDeletePhoto: {
    id: "manageKosts.form.gallery.deletePhoto",
    defaultMessage: "Hapus Foto",
  },
  formGalleryDefaultPrimaryCaption: {
    id: "manageKosts.form.gallery.defaultPrimaryCaption",
    defaultMessage: "Foto Utama / Fasad Depan",
  },
  formGalleryUnsupportedFormatTitle: {
    id: "manageKosts.form.gallery.unsupportedFormatTitle",
    defaultMessage: "Format Tidak Didukung",
  },
  formGalleryTooLargeTitle: {
    id: "manageKosts.form.gallery.tooLargeTitle",
    defaultMessage: "Ukuran Terlalu Besar",
  },
  formGalleryUploadFailedTitle: {
    id: "manageKosts.form.gallery.uploadFailedTitle",
    defaultMessage: "Gagal Mengunggah",
  },
  formGalleryUploadSuccessTitle: {
    id: "manageKosts.form.gallery.uploadSuccessTitle",
    defaultMessage: "Foto Berhasil Diunggah",
  },
  formGalleryCoverUpdatedTitle: {
    id: "manageKosts.form.gallery.coverUpdatedTitle",
    defaultMessage: "Foto Utama Diperbarui",
  },
  formGalleryCoverUpdatedDescription: {
    id: "manageKosts.form.gallery.coverUpdatedDescription",
    defaultMessage:
      "Foto terpilih kini dijadikan foto utama (cover listing).",
  },
  formGalleryDeletedTitle: {
    id: "manageKosts.form.gallery.deletedTitle",
    defaultMessage: "Foto Dihapus",
  },
  formGalleryDeletedDescription: {
    id: "manageKosts.form.gallery.deletedDescription",
    defaultMessage: "Foto telah dikeluarkan dari galeri listing kost.",
  },
  formDeleteImageTitle: {
    id: "manageKosts.form.deleteImage.title",
    defaultMessage: "Hapus Foto Ini?",
  },
  formDeleteImageDescription: {
    id: "manageKosts.form.deleteImage.description",
    defaultMessage:
      "Apakah Anda yakin ingin menghapus foto ini dari galeri listing kost?",
  },
  statusDialogTitle: {
    id: "manageKosts.statusDialog.title",
    defaultMessage: "Ubah Status Publikasi",
  },
  statusDialogDescriptionPrefix: {
    id: "manageKosts.statusDialog.descriptionPrefix",
    defaultMessage: "Pilih status publikasi untuk properti",
  },
  statusDialogFallbackName: {
    id: "manageKosts.statusDialog.fallbackName",
    defaultMessage: "kost",
  },
  statusDialogLabel: {
    id: "manageKosts.statusDialog.label",
    defaultMessage: "Status Properti",
  },
  statusDialogPlaceholder: {
    id: "manageKosts.statusDialog.placeholder",
    defaultMessage: "Pilih status...",
  },
  statusDialogSave: {
    id: "manageKosts.statusDialog.save",
    defaultMessage: "Simpan Status",
  },
  statusDialogSuccessTitle: {
    id: "manageKosts.statusDialog.successTitle",
    defaultMessage: "Status Berhasil Diperbarui",
  },
  statusDialogErrorTitle: {
    id: "manageKosts.statusDialog.errorTitle",
    defaultMessage: "Gagal Mengubah Status",
  },
  statusDialogErrorDescription: {
    id: "manageKosts.statusDialog.errorDescription",
    defaultMessage: "Terjadi kesalahan saat memperbarui status kost.",
  },
});

export const manageKostValueMessages = {
  distanceFromOffice: {
    id: "manageKosts.common.distanceFromOffice",
    defaultMessage: "{distance} m dari {officeName}",
  },
  availableUnits: {
    id: "manageKosts.metrics.availableUnits",
    defaultMessage: "{count} Unit",
  },
  facilityCategoryFallbackTitle: {
    id: "manageKosts.form.facilities.fallbackTitle",
    defaultMessage: "Fasilitas {category}",
  },
  facilityCategoryFallbackSubtitle: {
    id: "manageKosts.form.facilities.fallbackSubtitle",
    defaultMessage: "Daftar fasilitas untuk kategori {category}",
  },
  assignLinkedDescription: {
    id: "manageKosts.assign.linkedDescription",
    defaultMessage: "{kostName} berhasil ditautkan ke {ownerName}.",
  },
  assignUnlinkedDescription: {
    id: "manageKosts.assign.unlinkedDescription",
    defaultMessage: "Tautan kepemilikan {kostName} dicabut.",
  },
  deleteDeletedDescription: {
    id: "manageKosts.delete.deletedDescription",
    defaultMessage: 'Properti kost "{kostName}" berhasil dihapus.',
  },
  deleteRestoredDescription: {
    id: "manageKosts.delete.restoredDescription",
    defaultMessage: 'Properti kost "{kostName}" berhasil dipulihkan.',
  },
  formCreatedDescription: {
    id: "manageKosts.form.createdDescription",
    defaultMessage: 'Kost "{kostName}" telah disimpan sebagai draf.',
  },
  formUpdatedDescription: {
    id: "manageKosts.form.updatedDescription",
    defaultMessage: 'Data kost "{kostName}" berhasil diperbarui.',
  },
  formLocationCoordsDescription: {
    id: "manageKosts.form.location.coordsDescription",
    defaultMessage:
      "Latitude ({lat}) & Longitude ({lng}) terisi otomatis dari URL Google Maps.",
  },
  formGalleryDefaultFacilityCaption: {
    id: "manageKosts.form.gallery.defaultFacilityCaption",
    defaultMessage: "Foto Fasilitas Kost #{number}",
  },
  formGalleryUnsupportedFormatDescription: {
    id: "manageKosts.form.gallery.unsupportedFormatDescription",
    defaultMessage:
      'File "{fileName}" dilewati karena bukan gambar (JPG, PNG, atau WEBP).',
  },
  formGalleryTooLargeDescription: {
    id: "manageKosts.form.gallery.tooLargeDescription",
    defaultMessage: 'File "{fileName}" melebihi batas 5MB.',
  },
  formGalleryUploadFailedDescription: {
    id: "manageKosts.form.gallery.uploadFailedDescription",
    defaultMessage: 'Gagal mengunggah file "{fileName}" ke server.',
  },
  formGalleryUploadSuccessDescription: {
    id: "manageKosts.form.gallery.uploadSuccessDescription",
    defaultMessage: "{count} foto telah tersimpan di server.",
  },
  formGalleryImageAlt: {
    id: "manageKosts.form.gallery.imageAlt",
    defaultMessage: "Foto kost {number}",
  },
  formGalleryCaptionLabel: {
    id: "manageKosts.form.gallery.captionLabel",
    defaultMessage: "Keterangan / Caption Foto #{number}",
  },
  formDeleteImageDescriptionWithCaption: {
    id: "manageKosts.form.deleteImage.descriptionWithCaption",
    defaultMessage:
      'Apakah Anda yakin ingin menghapus foto "{caption}" dari galeri listing kost?',
  },
  statusDialogSuccessDescription: {
    id: "manageKosts.statusDialog.successDescription",
    defaultMessage:
      'Status properti "{kostName}" kini menjadi {status}.',
  },
} satisfies Record<string, MessageDescriptor>;
