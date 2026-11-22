import { defineMessages, type MessageDescriptor } from "react-intl";

export const kostDetailMessages = defineMessages({
  notFoundTitle: {
    id: "kostDetail.notFound.title",
    defaultMessage: "Kost Tidak Ditemukan",
  },
  notFoundDescription: {
    id: "kostDetail.notFound.description",
    defaultMessage:
      "Kost yang Anda cari tidak ditemukan atau telah dinonaktifkan.",
  },
  backToSearchMap: {
    id: "kostDetail.backToSearchMap",
    defaultMessage: "Kembali ke Peta Pencarian",
  },
  kostTypeMale: {
    id: "kostDetail.type.male",
    defaultMessage: "Putra",
  },
  kostTypeFemale: {
    id: "kostDetail.type.female",
    defaultMessage: "Putri",
  },
  kostTypeMixed: {
    id: "kostDetail.type.mixed",
    defaultMessage: "Campur",
  },
  recommended: {
    id: "kostDetail.header.recommended",
    defaultMessage: "Rekomendasi HR",
  },
  unnamedKost: {
    id: "kostDetail.header.unnamedKost",
    defaultMessage: "Kost Tanpa Nama",
  },
  defaultLocation: {
    id: "kostDetail.header.defaultLocation",
    defaultMessage: "Lokasi Salatiga",
  },
  linkCopied: {
    id: "kostDetail.header.linkCopied",
    defaultMessage: "Link Disalin",
  },
  share: {
    id: "kostDetail.header.share",
    defaultMessage: "Bagikan",
  },
  aboutTitle: {
    id: "kostDetail.overview.title",
    defaultMessage: "Tentang Kost Ini",
  },
  noDescription: {
    id: "kostDetail.overview.noDescription",
    defaultMessage: "Tidak ada deskripsi detail untuk kost ini.",
  },
  kostType: {
    id: "kostDetail.overview.kostType",
    defaultMessage: "Tipe Kost",
  },
  capacity: {
    id: "kostDetail.overview.capacity",
    defaultMessage: "Kapasitas",
  },
  officeDistance: {
    id: "kostDetail.overview.officeDistance",
    defaultMessage: "Jarak Kantor",
  },
  electricity: {
    id: "kostDetail.overview.electricity",
    defaultMessage: "Listrik",
  },
  electricityIncluded: {
    id: "kostDetail.overview.electricityIncluded",
    defaultMessage: "Termasuk Listrik",
  },
  electricityToken: {
    id: "kostDetail.overview.electricityToken",
    defaultMessage: "Token Mandiri",
  },
  facilitiesTitle: {
    id: "kostDetail.overview.facilitiesTitle",
    defaultMessage: "Fasilitas yang Disediakan",
  },
  roomsTitle: {
    id: "kostDetail.rooms.title",
    defaultMessage: "Pilihan Kamar",
  },
  roomsEmpty: {
    id: "kostDetail.rooms.empty",
    defaultMessage:
      "Belum ada data tipe kamar yang terdaftar untuk kost ini.",
  },
  roomsSubtitle: {
    id: "kostDetail.rooms.subtitle",
    defaultMessage: "Pilih tipe kamar yang sesuai dengan kebutuhan Anda",
  },
  roomPhotoTitle: {
    id: "kostDetail.rooms.photoTitle",
    defaultMessage: "Foto Kamar",
  },
  viewAllPhotos: {
    id: "kostDetail.rooms.viewAllPhotos",
    defaultMessage: "Lihat semua foto",
  },
  roomPhotoUnavailable: {
    id: "kostDetail.rooms.photoUnavailable",
    defaultMessage: "Foto kamar belum tersedia",
  },
  roomFull: {
    id: "kostDetail.rooms.full",
    defaultMessage: "Kamar Penuh",
  },
  roomTypeFallback: {
    id: "kostDetail.rooms.typeFallback",
    defaultMessage: "Tipe Kamar",
  },
  roomFallback: {
    id: "kostDetail.rooms.roomFallback",
    defaultMessage: "kamar",
  },
  roomFullShort: {
    id: "kostDetail.rooms.fullShort",
    defaultMessage: "Penuh",
  },
  roomPriceLabel: {
    id: "kostDetail.rooms.priceLabel",
    defaultMessage: "Harga sewa",
  },
  perMonth: {
    id: "kostDetail.perMonth",
    defaultMessage: "/ bulan",
  },
  perMonthShort: {
    id: "kostDetail.perMonthShort",
    defaultMessage: "/bln",
  },
  askRoom: {
    id: "kostDetail.rooms.askRoom",
    defaultMessage: "Tanya Kamar",
  },
  ownerFallback: {
    id: "kostDetail.ownerFallback",
    defaultMessage: "Pemilik",
  },
  reviewsLoadError: {
    id: "kostDetail.reviews.loadError",
    defaultMessage: "Gagal memuat ulasan kost ini.",
  },
  reviewsSubtitle: {
    id: "kostDetail.reviews.subtitle",
    defaultMessage:
      "Testimoni asli dari rekan karyawan Formulatrix yang pernah atau sedang tinggal",
  },
  retry: {
    id: "kostDetail.reviews.retry",
    defaultMessage: "Coba Lagi",
  },
  reviewsOverall: {
    id: "kostDetail.reviews.overall",
    defaultMessage: "Penilaian Keseluruhan",
  },
  reviewsCleanliness: {
    id: "kostDetail.reviews.cleanliness",
    defaultMessage: "Kebersihan",
  },
  reviewsSafety: {
    id: "kostDetail.reviews.safety",
    defaultMessage: "Keamanan",
  },
  reviewsEmpty: {
    id: "kostDetail.reviews.empty",
    defaultMessage: "Kost ini belum memiliki ulasan dari penghuni.",
  },
  reviewsCtaTitle: {
    id: "kostDetail.reviews.ctaTitle",
    defaultMessage: "Pernah Tinggal di Kost Ini?",
  },
  reviewsCtaDescription: {
    id: "kostDetail.reviews.ctaDescription",
    defaultMessage:
      "Bagikan pengalaman Anda dengan memberi Penilaian Keseluruhan, Kebersihan, dan Keamanan untuk membantu rekan Formulatrix memilih hunian.",
  },
  reviewsLoginRequired: {
    id: "kostDetail.reviews.loginRequired",
    defaultMessage:
      "Anda harus masuk terlebih dahulu untuk menulis ulasan.",
  },
  reviewsWrite: {
    id: "kostDetail.reviews.write",
    defaultMessage: "Tulis Ulasan",
  },
  reviewsLoadingMore: {
    id: "kostDetail.reviews.loadingMore",
    defaultMessage: "Memuat ulasan lainnya...",
  },
  reviewsLoadMore: {
    id: "kostDetail.reviews.loadMore",
    defaultMessage: "Muat lebih banyak",
  },
  reviewsAllShown: {
    id: "kostDetail.reviews.allShown",
    defaultMessage: "Semua ulasan sudah ditampilkan.",
  },
  sidebarPriceFrom: {
    id: "kostDetail.sidebar.priceFrom",
    defaultMessage: "Harga mulai dari",
  },
  sidebarContactWhatsApp: {
    id: "kostDetail.sidebar.contactWhatsApp",
    defaultMessage: "Hubungi via WhatsApp",
  },
  sidebarGateAccess: {
    id: "kostDetail.sidebar.gateAccess",
    defaultMessage: "Akses gerbang bebas 24 jam",
  },
  sidebarNoAdminFee: {
    id: "kostDetail.sidebar.noAdminFee",
    defaultMessage: "Tidak ada biaya admin tambahan",
  },
  sidebarNearShuttle: {
    id: "kostDetail.sidebar.nearShuttle",
    defaultMessage: "Dekat rute shuttle / jalan kaki ke kantor",
  },
  galleryNoPhoto: {
    id: "kostDetail.gallery.noPhoto",
    defaultMessage: "Belum ada foto",
  },
  galleryMorePhotos: {
    id: "kostDetail.gallery.morePhotos",
    defaultMessage: "foto lainnya",
  },
  galleryZoomIn: {
    id: "kostDetail.gallery.zoomIn",
    defaultMessage: "Perbesar",
  },
  galleryZoomOut: {
    id: "kostDetail.gallery.zoomOut",
    defaultMessage: "Perkecil",
  },
  lightboxGalleryTitle: {
    id: "kostDetail.lightbox.galleryTitle",
    defaultMessage: "Galeri foto",
  },
  lightboxGalleryHeading: {
    id: "kostDetail.lightbox.galleryHeading",
    defaultMessage: "Galeri Foto",
  },
  lightboxClose: {
    id: "kostDetail.lightbox.close",
    defaultMessage: "Tutup galeri",
  },
  lightboxPrevious: {
    id: "kostDetail.lightbox.previous",
    defaultMessage: "Foto sebelumnya",
  },
  lightboxNext: {
    id: "kostDetail.lightbox.next",
    defaultMessage: "Foto berikutnya",
  },
  reviewImagePathRequired: {
    id: "kostDetail.reviewForm.imagePathRequired",
    defaultMessage: "Path gambar wajib ada.",
  },
  reviewThumbnailPathRequired: {
    id: "kostDetail.reviewForm.thumbnailPathRequired",
    defaultMessage: "Path thumbnail wajib ada.",
  },
  reviewCaptionRequired: {
    id: "kostDetail.reviewForm.captionRequired",
    defaultMessage: "Keterangan foto wajib diisi.",
  },
  reviewCaptionMax: {
    id: "kostDetail.reviewForm.captionMax",
    defaultMessage: "Keterangan maksimal 255 karakter.",
  },
  reviewRatingRequired: {
    id: "kostDetail.reviewForm.ratingRequired",
    defaultMessage: "Pilih rating bintang.",
  },
  reviewRatingMin: {
    id: "kostDetail.reviewForm.ratingMin",
    defaultMessage: "Berikan rating bintang minimal 1.",
  },
  reviewRatingMax: {
    id: "kostDetail.reviewForm.ratingMax",
    defaultMessage: "Rating maksimal 5 bintang.",
  },
  reviewCommentRequired: {
    id: "kostDetail.reviewForm.commentRequired",
    defaultMessage: "Ulasan wajib diisi.",
  },
  reviewCommentMax: {
    id: "kostDetail.reviewForm.commentMax",
    defaultMessage: "Ulasan maksimal 1000 karakter.",
  },
  reviewImagesMax: {
    id: "kostDetail.reviewForm.imagesMax",
    defaultMessage: "Maksimal 5 foto ulasan.",
  },
  ratingVeryBad: {
    id: "kostDetail.reviewForm.ratingVeryBad",
    defaultMessage: "Sangat Buruk",
  },
  ratingBad: {
    id: "kostDetail.reviewForm.ratingBad",
    defaultMessage: "Buruk",
  },
  ratingFair: {
    id: "kostDetail.reviewForm.ratingFair",
    defaultMessage: "Cukup",
  },
  ratingGood: {
    id: "kostDetail.reviewForm.ratingGood",
    defaultMessage: "Bagus",
  },
  ratingVeryGood: {
    id: "kostDetail.reviewForm.ratingVeryGood",
    defaultMessage: "Sangat Bagus",
  },
  attachmentLimitTitle: {
    id: "kostDetail.reviewForm.attachmentLimitTitle",
    defaultMessage: "Batas Lampiran Tercapai",
  },
  unsupportedFormatTitle: {
    id: "kostDetail.reviewForm.unsupportedFormatTitle",
    defaultMessage: "Format Tidak Didukung",
  },
  fileTooLargeTitle: {
    id: "kostDetail.reviewForm.fileTooLargeTitle",
    defaultMessage: "Ukuran Terlalu Besar",
  },
  uploadSuccessTitle: {
    id: "kostDetail.reviewForm.uploadSuccessTitle",
    defaultMessage: "Foto Berhasil Diunggah",
  },
  uploadFailedTitle: {
    id: "kostDetail.reviewForm.uploadFailedTitle",
    defaultMessage: "Gagal Mengunggah Foto",
  },
  uploadFailedDescription: {
    id: "kostDetail.reviewForm.uploadFailedDescription",
    defaultMessage: "Terjadi kesalahan saat mengunggah foto ulasan.",
  },
  saveChanges: {
    id: "kostDetail.reviewForm.saveChanges",
    defaultMessage: "Simpan Perubahan",
  },
  submitReview: {
    id: "kostDetail.reviewForm.submitReview",
    defaultMessage: "Kirim Ulasan",
  },
  overallRating: {
    id: "kostDetail.reviewForm.overallRating",
    defaultMessage: "Penilaian Keseluruhan",
  },
  reviewComment: {
    id: "kostDetail.reviewForm.reviewComment",
    defaultMessage: "Ulasan Anda",
  },
  reviewCommentPlaceholder: {
    id: "kostDetail.reviewForm.reviewCommentPlaceholder",
    defaultMessage:
      "Ceritakan pengalaman Anda mengenai fasilitas, lingkungan, suasana kost, dan kemudahan akses...",
  },
  reviewPhotos: {
    id: "kostDetail.reviewForm.reviewPhotos",
    defaultMessage: "Foto Ulasan (Opsional)",
  },
  removePhoto: {
    id: "kostDetail.reviewForm.removePhoto",
    defaultMessage: "Hapus foto",
  },
  photoCaptionPlaceholder: {
    id: "kostDetail.reviewForm.photoCaptionPlaceholder",
    defaultMessage: "Keterangan foto (wajib)",
  },
  addPhoto: {
    id: "kostDetail.reviewForm.addPhoto",
    defaultMessage: "+ Foto",
  },
  updatedTitle: {
    id: "kostDetail.reviewDialog.updatedTitle",
    defaultMessage: "Ulasan Diperbarui",
  },
  createdTitle: {
    id: "kostDetail.reviewDialog.createdTitle",
    defaultMessage: "Ulasan Berhasil Dikirim",
  },
  updatedDescription: {
    id: "kostDetail.reviewDialog.updatedDescription",
    defaultMessage: "Perubahan ulasan Anda berhasil disimpan.",
  },
  createdDescription: {
    id: "kostDetail.reviewDialog.createdDescription",
    defaultMessage:
      "Terima kasih atas ulasan dan penilaian yang Anda berikan!",
  },
  createFailedTitle: {
    id: "kostDetail.reviewDialog.createFailedTitle",
    defaultMessage: "Gagal Mengirim Ulasan",
  },
  createFailedDescription: {
    id: "kostDetail.reviewDialog.createFailedDescription",
    defaultMessage: "Terjadi kesalahan saat mengirim ulasan.",
  },
  updateFailedTitle: {
    id: "kostDetail.reviewDialog.updateFailedTitle",
    defaultMessage: "Gagal Memperbarui Ulasan",
  },
  updateFailedDescription: {
    id: "kostDetail.reviewDialog.updateFailedDescription",
    defaultMessage: "Terjadi kesalahan saat memperbarui ulasan.",
  },
  editTitle: {
    id: "kostDetail.reviewDialog.editTitle",
    defaultMessage: "Edit Ulasan",
  },
  createTitle: {
    id: "kostDetail.reviewDialog.createTitle",
    defaultMessage: "Tulis Ulasan",
  },
  thisKost: {
    id: "kostDetail.reviewDialog.thisKost",
    defaultMessage: "kost ini",
  },
  deleteTitle: {
    id: "kostDetail.deleteDialog.title",
    defaultMessage: "Hapus Ulasan?",
  },
  deleteConfirm: {
    id: "kostDetail.deleteDialog.confirm",
    defaultMessage: "Hapus Ulasan",
  },
  deletedTitle: {
    id: "kostDetail.deleteDialog.deletedTitle",
    defaultMessage: "Ulasan Dihapus",
  },
  deletedDescription: {
    id: "kostDetail.deleteDialog.deletedDescription",
    defaultMessage: "Ulasan berhasil dihapus.",
  },
  deleteFailedTitle: {
    id: "kostDetail.deleteDialog.deleteFailedTitle",
    defaultMessage: "Gagal Menghapus Ulasan",
  },
  deleteNotSupported: {
    id: "kostDetail.deleteDialog.notSupported",
    defaultMessage:
      "Penghapusan ulasan oleh penulis belum didukung server. Silakan hubungi admin untuk menghapus ulasan ini.",
  },
  deleteFailedDescription: {
    id: "kostDetail.deleteDialog.deleteFailedDescription",
    defaultMessage: "Terjadi kesalahan saat menghapus ulasan.",
  },
  deleteDefaultError: {
    id: "kostDetail.deleteDialog.defaultError",
    defaultMessage: "Gagal menghapus ulasan.",
  },
  reviewPhotoCaption: {
    id: "kostDetail.reviewCard.photoCaption",
    defaultMessage: "Foto ulasan",
  },
  reviewMe: {
    id: "kostDetail.reviewCard.me",
    defaultMessage: "Saya",
  },
  reviewJustNow: {
    id: "kostDetail.reviewCard.justNow",
    defaultMessage: "Baru saja",
  },
  reviewYourReview: {
    id: "kostDetail.reviewCard.yourReview",
    defaultMessage: "Ulasan Anda",
  },
  reviewEdit: {
    id: "kostDetail.reviewCard.edit",
    defaultMessage: "Edit Ulasan",
  },
  reviewDelete: {
    id: "kostDetail.reviewCard.delete",
    defaultMessage: "Hapus Ulasan",
  },
  reviewOverall: {
    id: "kostDetail.reviewCard.overall",
    defaultMessage: "Penilaian Keseluruhan:",
  },
  reviewCleanliness: {
    id: "kostDetail.reviewCard.cleanliness",
    defaultMessage: "Kebersihan:",
  },
  reviewSafety: {
    id: "kostDetail.reviewCard.safety",
    defaultMessage: "Keamanan:",
  },
  reviewResident: {
    id: "kostDetail.reviewCard.resident",
    defaultMessage: "Penghuni Kost",
  },
  reviewResidentFallback: {
    id: "kostDetail.reviewCard.residentFallback",
    defaultMessage: "penghuni",
  },
  roomCardNoPhoto: {
    id: "kostDetail.roomCard.noPhoto",
    defaultMessage: "Foto Belum Tersedia",
  },
  roomCardFull: {
    id: "kostDetail.roomCard.full",
    defaultMessage: "Kamar Penuh",
  },
  roomCardViewDetail: {
    id: "kostDetail.roomCard.viewDetail",
    defaultMessage: "Lihat Detail",
  },
  roomCardContactOwner: {
    id: "kostDetail.roomCard.contactOwner",
    defaultMessage: "Hubungi Pemilik Kost via WhatsApp",
  },
  roomCardAsk: {
    id: "kostDetail.roomCard.ask",
    defaultMessage: "Tanya",
  },
  roomListTitle: {
    id: "kostDetail.roomList.title",
    defaultMessage: "Pilihan Tipe Kamar",
  },
  roomListEmptyTitle: {
    id: "kostDetail.roomList.emptyTitle",
    defaultMessage: "Tidak ada kamar yang cocok",
  },
  roomListEmptyDescription: {
    id: "kostDetail.roomList.emptyDescription",
    defaultMessage: "Semua kamar saat ini sedang terisi penuh.",
  },
  roomDetailDescription: {
    id: "kostDetail.roomDetail.description",
    defaultMessage: "Rincian spesifikasi, foto kamar, dan fasilitas unit",
  },
  roomDetailFull: {
    id: "kostDetail.roomDetail.full",
    defaultMessage: "Kamar Penuh",
  },
  roomDetailNoPhoto: {
    id: "kostDetail.roomDetail.noPhoto",
    defaultMessage: "Foto belum tersedia",
  },
  roomDetailPrice: {
    id: "kostDetail.roomDetail.price",
    defaultMessage: "Tarif Sewa",
  },
  roomDetailDimensions: {
    id: "kostDetail.roomDetail.dimensions",
    defaultMessage: "Dimensi Kamar",
  },
  roomDetailStandardSize: {
    id: "kostDetail.roomDetail.standardSize",
    defaultMessage: "Ukuran standar",
  },
  roomDetailRoomDescription: {
    id: "kostDetail.roomDetail.roomDescription",
    defaultMessage: "Deskripsi Kamar",
  },
  roomDetailFacilities: {
    id: "kostDetail.roomDetail.facilities",
    defaultMessage: "Fasilitas di Dalam Kamar",
  },
  roomDetailClose: {
    id: "kostDetail.roomDetail.close",
    defaultMessage: "Tutup",
  },
  roomDetailAskWhatsApp: {
    id: "kostDetail.roomDetail.askWhatsApp",
    defaultMessage: "Tanya Ketersediaan via WhatsApp",
  },
});

export const kostDetailValueMessages = {
  typeBadge: {
    id: "kostDetail.header.typeBadge",
    defaultMessage: "Kost {type}",
  },
  roomsAvailable: {
    id: "kostDetail.header.roomsAvailable",
    defaultMessage:
      "{available, plural, one {# kamar kosong} other {# kamar kosong}} dari {total}",
  },
  reviewCount: {
    id: "kostDetail.header.reviewCount",
    defaultMessage:
      "{count, plural, one {# ulasan penghuni} other {# ulasan penghuni}}",
  },
  distanceToOffice: {
    id: "kostDetail.distance.toOffice",
    defaultMessage: "{distance} ke {office}",
  },
  totalRooms: {
    id: "kostDetail.overview.totalRooms",
    defaultMessage: "{count} Total Kamar",
  },
  roomTypeCount: {
    id: "kostDetail.rooms.typeCount",
    defaultMessage:
      "{count, plural, one {# Tipe Kamar} other {# Tipe Kamar}}",
  },
  viewRoomPhotos: {
    id: "kostDetail.rooms.viewPhotos",
    defaultMessage: "Lihat {count} foto {roomName}",
  },
  roomAvailableBadge: {
    id: "kostDetail.rooms.availableBadge",
    defaultMessage:
      "{count, plural, one {# Kamar Tersedia} other {# Kamar Tersedia}}",
  },
  roomTypeLabel: {
    id: "kostDetail.rooms.typeLabel",
    defaultMessage: "Tipe {type}",
  },
  roomInquiry: {
    id: "kostDetail.whatsapp.roomInquiry",
    defaultMessage:
      "Halo {contactName}, saya tertarik dengan {roomName} di {kostName}. Apakah masih tersedia?",
  },
  reviewsHeading: {
    id: "kostDetail.reviews.heading",
    defaultMessage: "Ulasan Penghuni ({count})",
  },
  reviewsBasedOnPartial: {
    id: "kostDetail.reviews.basedOnPartial",
    defaultMessage:
      "Berdasarkan {loaded} dari {total} ulasan terbaru",
  },
  reviewsBasedOn: {
    id: "kostDetail.reviews.basedOn",
    defaultMessage: "Berdasarkan {count} ulasan",
  },
  roomsLeft: {
    id: "kostDetail.sidebar.roomsLeft",
    defaultMessage:
      "{count, plural, one {# Kamar Masih Tersedia} other {# Kamar Masih Tersedia}}",
  },
  kostInquiry: {
    id: "kostDetail.whatsapp.kostInquiry",
    defaultMessage:
      "Halo {contactName}, saya melihat kost {kostName} di KostFinder dan ingin menanyakan ketersediaan kamar.",
  },
  callContact: {
    id: "kostDetail.sidebar.callContact",
    defaultMessage: "Telepon {contactName}",
  },
  galleryViewPhoto: {
    id: "kostDetail.gallery.viewPhoto",
    defaultMessage: "Lihat foto {index} dari {total}",
  },
  galleryAlt: {
    id: "kostDetail.gallery.alt",
    defaultMessage: "{name} - Foto {index}",
  },
  galleryViewAll: {
    id: "kostDetail.gallery.viewAll",
    defaultMessage: "Lihat semua {count} foto",
  },
  galleryPhotoCount: {
    id: "kostDetail.gallery.photoCount",
    defaultMessage:
      "{count, plural, one {# foto} other {# foto}}",
  },
  lightboxAlt: {
    id: "kostDetail.lightbox.alt",
    defaultMessage: "{title} - Foto {index}",
  },
  lightboxThumbnailLabel: {
    id: "kostDetail.lightbox.thumbnailLabel",
    defaultMessage: "Foto {index}: {caption}",
  },
  lightboxThumbnailView: {
    id: "kostDetail.lightbox.thumbnailView",
    defaultMessage: "Lihat foto {index}",
  },
  attachmentLimitDescription: {
    id: "kostDetail.reviewForm.attachmentLimitDescription",
    defaultMessage: "Maksimal {max} foto per ulasan.",
  },
  unsupportedFormatDescription: {
    id: "kostDetail.reviewForm.unsupportedFormatDescription",
    defaultMessage: "File \"{name}\" dilewati karena bukan gambar.",
  },
  fileTooLargeDescription: {
    id: "kostDetail.reviewForm.fileTooLargeDescription",
    defaultMessage: "File \"{name}\" melebihi batas 5MB.",
  },
  uploadSuccessDescription: {
    id: "kostDetail.reviewForm.uploadSuccessDescription",
    defaultMessage:
      "{count} foto ditambahkan. Isi keterangan setiap foto sebelum mengirim ulasan.",
  },
  starRatingLabel: {
    id: "kostDetail.reviewForm.starRatingLabel",
    defaultMessage: "Beri rating {count} bintang",
  },
  cleanlinessStarLabel: {
    id: "kostDetail.reviewForm.cleanlinessStarLabel",
    defaultMessage: "Kebersihan {count} bintang",
  },
  safetyStarLabel: {
    id: "kostDetail.reviewForm.safetyStarLabel",
    defaultMessage: "Keamanan {count} bintang",
  },
  photoCounter: {
    id: "kostDetail.reviewForm.photoCounter",
    defaultMessage: "{current} / {max} foto",
  },
  reviewPhotoAlt: {
    id: "kostDetail.reviewForm.reviewPhotoAlt",
    defaultMessage: "Foto ulasan {index}",
  },
  removePhotoLabel: {
    id: "kostDetail.reviewForm.removePhotoLabel",
    defaultMessage: "Hapus foto {index}",
  },
  photosHint: {
    id: "kostDetail.reviewForm.photosHint",
    defaultMessage:
      "Maksimal {max} foto (JPG, PNG, atau WEBP, maks. 5MB per berkas). Setiap foto wajib diberi keterangan.",
  },
  editDescription: {
    id: "kostDetail.reviewDialog.editDescription",
    defaultMessage:
      "Perbarui ulasan dan penilaian Anda untuk {kostName}.",
  },
  createDescription: {
    id: "kostDetail.reviewDialog.createDescription",
    defaultMessage:
      "Bagikan pengalaman Anda tinggal atau berkunjung di {kostName}.",
  },
  deleteDescription: {
    id: "kostDetail.deleteDialog.description",
    defaultMessage:
      "Apakah Anda yakin ingin menghapus ulasan untuk <name>{kostName}</name>? Tindakan ini akan menghapus penilaian dan foto yang telah dibagikan.",
  },
  enlargeReviewPhoto: {
    id: "kostDetail.reviewCard.enlargePhoto",
    defaultMessage: "Perbesar foto ulasan {index}",
  },
  reviewedOn: {
    id: "kostDetail.reviewCard.reviewedOn",
    defaultMessage: "Diulas pada {date}",
  },
  reviewPhotoGalleryTitle: {
    id: "kostDetail.reviewCard.photoGalleryTitle",
    defaultMessage: "Foto ulasan {name}",
  },
  roomCardInquiry: {
    id: "kostDetail.roomCard.inquiry",
    defaultMessage:
      "Halo, saya ingin menanyakan ketersediaan kamar tipe \"{roomName}\" di KostFinder.",
  },
  roomCardRoomsAvailable: {
    id: "kostDetail.roomCard.roomsAvailable",
    defaultMessage:
      "{count, plural, one {# Kamar Kosong} other {# Kamar Kosong}}",
  },
  roomCardPhotoCount: {
    id: "kostDetail.roomCard.photoCount",
    defaultMessage: "{count, plural, one {# Foto} other {# Foto}}",
  },
  roomCardDimensions: {
    id: "kostDetail.roomCard.dimensions",
    defaultMessage: "{length} x {width} meter",
  },
  roomCardMoreFacilities: {
    id: "kostDetail.roomCard.moreFacilities",
    defaultMessage: "+{count} lainnya",
  },
  roomListSummary: {
    id: "kostDetail.roomList.summary",
    defaultMessage:
      "Tersedia {types} pilihan tipe unit ({rooms} kamar siap huni)",
  },
  roomListAll: {
    id: "kostDetail.roomList.all",
    defaultMessage: "Semua ({count})",
  },
  roomListOnlyAvailable: {
    id: "kostDetail.roomList.onlyAvailable",
    defaultMessage: "Hanya yang Kosong ({count})",
  },
  roomDetailInquiry: {
    id: "kostDetail.roomDetail.inquiry",
    defaultMessage:
      "Halo, saya tertarik dengan kamar tipe \"{roomName}\" di KostFinder. Apakah masih tersedia?",
  },
  roomDetailRoomsAvailable: {
    id: "kostDetail.roomDetail.roomsAvailable",
    defaultMessage:
      "{count, plural, one {# Kamar Tersedia} other {# Kamar Tersedia}}",
  },
  roomDetailPhotoAlt: {
    id: "kostDetail.roomDetail.photoAlt",
    defaultMessage: "Foto {index}",
  },
  roomDetailDimensions: {
    id: "kostDetail.roomDetail.dimensionsValue",
    defaultMessage: "{length} x {width} meter",
  },
} satisfies Record<string, MessageDescriptor>;
