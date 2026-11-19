import { defineMessages, type MessageDescriptor } from "react-intl";

export const authMessages = defineMessages({
  loginTitle: {
    id: "auth.login.title",
    defaultMessage: "Selamat datang kembali",
  },
  loginSubtitle: {
    id: "auth.login.subtitle",
    defaultMessage: "Masuk ke akun KostFinder Anda",
  },
  emailLabel: {
    id: "auth.login.emailLabel",
    defaultMessage: "Email",
  },
  passwordLabel: {
    id: "auth.login.passwordLabel",
    defaultMessage: "Password",
  },
  passwordPlaceholder: {
    id: "auth.login.passwordPlaceholder",
    defaultMessage: "Masukkan password Anda",
  },
  showPassword: {
    id: "auth.login.showPassword",
    defaultMessage: "Tampilkan password",
  },
  hidePassword: {
    id: "auth.login.hidePassword",
    defaultMessage: "Sembunyikan password",
  },
  submit: {
    id: "auth.login.submit",
    defaultMessage: "Masuk",
  },
  submitting: {
    id: "auth.login.submitting",
    defaultMessage: "Sedang masuk...",
  },
  successTitle: {
    id: "auth.login.successTitle",
    defaultMessage: "Berhasil Masuk",
  },
  failureTitle: {
    id: "auth.login.failureTitle",
    defaultMessage: "Gagal Masuk",
  },
  invalidResponse: {
    id: "auth.login.invalidResponse",
    defaultMessage: "Respons autentikasi tidak valid diterima dari server.",
  },
  invalidCredentials: {
    id: "auth.login.invalidCredentials",
    defaultMessage:
      "Email atau password salah. Periksa kembali kredensial Anda dan coba lagi.",
  },
  imageAlt: {
    id: "auth.login.imageAlt",
    defaultMessage:
      "Fotografi bangunan beton hitam putih dari sudut rendah oleh Luke van Zyl",
  },
  imageQuote: {
    id: "auth.login.imageQuote",
    defaultMessage:
      "Temukan kamar nyaman dekat tempat kerja Anda dengan mudah.",
  },
  imageCaption: {
    id: "auth.login.imageCaption",
    defaultMessage: "Pencarian Kost Area Kantor",
  },
});

export const authValueMessages = {
  welcomeBack: {
    id: "auth.login.welcomeBack",
    defaultMessage: "Selamat datang kembali, {name}!",
  },
  legalNotice: {
    id: "auth.login.legalNotice",
    defaultMessage:
      "Dengan mengklik lanjutkan, Anda menyetujui <terms>Syarat Layanan</terms> dan <privacy>Kebijakan Privasi</privacy> kami.",
  },
} satisfies Record<string, MessageDescriptor>;

export const accountMessages = defineMessages({
  profileTitle: {
    id: "account.profile.title",
    defaultMessage: "Profil Saya",
  },
  profileSubtitle: {
    id: "account.profile.subtitle",
    defaultMessage: "Informasi akun yang sedang aktif.",
  },
  accountInfoTitle: {
    id: "account.profile.accountInfoTitle",
    defaultMessage: "Informasi Akun",
  },
  accountInfoDescription: {
    id: "account.profile.accountInfoDescription",
    defaultMessage: "Data ini diambil langsung dari sesi login Anda.",
  },
  changeName: {
    id: "account.profile.changeName",
    defaultMessage: "Ubah Nama",
  },
  changePassword: {
    id: "account.profile.changePassword",
    defaultMessage: "Ubah Password",
  },
  securityTitle: {
    id: "account.profile.securityTitle",
    defaultMessage: "Keamanan",
  },
  securityDescription: {
    id: "account.profile.securityDescription",
    defaultMessage:
      "Kelola password yang digunakan untuk masuk ke akun Anda.",
  },
  passwordLabel: {
    id: "account.profile.passwordLabel",
    defaultMessage: "Password",
  },
  passwordHint: {
    id: "account.profile.passwordHint",
    defaultMessage:
      "Gunakan password yang kuat dan tidak dipakai di akun lain.",
  },
  fullNameLabel: {
    id: "account.field.fullName",
    defaultMessage: "Nama Lengkap",
  },
  emailLabel: {
    id: "account.field.email",
    defaultMessage: "Alamat Email",
  },
  rolesLabel: {
    id: "account.field.roles",
    defaultMessage: "Peran Pengguna",
  },
  nameDialogTitle: {
    id: "account.name.dialogTitle",
    defaultMessage: "Ubah Nama",
  },
  nameDialogDescription: {
    id: "account.name.dialogDescription",
    defaultMessage: "Perbarui nama lengkap yang tampil pada akun Anda.",
  },
  namePlaceholder: {
    id: "account.name.placeholder",
    defaultMessage: "Contoh: Budi Santoso",
  },
  nameSubmit: {
    id: "account.name.submit",
    defaultMessage: "Simpan Nama",
  },
  nameUpdatedTitle: {
    id: "account.name.updatedTitle",
    defaultMessage: "Nama Diperbarui",
  },
  nameUpdateFailedTitle: {
    id: "account.name.updateFailedTitle",
    defaultMessage: "Gagal Memperbarui Nama",
  },
  nameUpdateFailedFallback: {
    id: "account.name.updateFailedFallback",
    defaultMessage: "Terjadi kesalahan saat memperbarui nama lengkap.",
  },
  passwordDialogTitle: {
    id: "account.password.dialogTitle",
    defaultMessage: "Ubah Password",
  },
  passwordDialogDescription: {
    id: "account.password.dialogDescription",
    defaultMessage:
      "Masukkan password saat ini, lalu tentukan password baru. Anda akan diminta masuk kembali setelah berhasil.",
  },
  currentPasswordLabel: {
    id: "account.password.currentLabel",
    defaultMessage: "Password Saat Ini",
  },
  currentPasswordPlaceholder: {
    id: "account.password.currentPlaceholder",
    defaultMessage: "Masukkan password saat ini",
  },
  showCurrentPassword: {
    id: "account.password.showCurrent",
    defaultMessage: "Tampilkan password saat ini",
  },
  hideCurrentPassword: {
    id: "account.password.hideCurrent",
    defaultMessage: "Sembunyikan password saat ini",
  },
  newPasswordLabel: {
    id: "account.password.newLabel",
    defaultMessage: "Password Baru",
  },
  newPasswordPlaceholder: {
    id: "account.password.newPlaceholder",
    defaultMessage: "Minimal 6 karakter",
  },
  showNewPassword: {
    id: "account.password.showNew",
    defaultMessage: "Tampilkan password baru",
  },
  hideNewPassword: {
    id: "account.password.hideNew",
    defaultMessage: "Sembunyikan password baru",
  },
  confirmPasswordLabel: {
    id: "account.password.confirmLabel",
    defaultMessage: "Konfirmasi Password Baru",
  },
  confirmPasswordPlaceholder: {
    id: "account.password.confirmPlaceholder",
    defaultMessage: "Ulangi password baru",
  },
  showConfirmPassword: {
    id: "account.password.showConfirm",
    defaultMessage: "Tampilkan konfirmasi password",
  },
  hideConfirmPassword: {
    id: "account.password.hideConfirm",
    defaultMessage: "Sembunyikan konfirmasi password",
  },
  passwordSubmit: {
    id: "account.password.submit",
    defaultMessage: "Ubah Password",
  },
  passwordChangedTitle: {
    id: "account.password.changedTitle",
    defaultMessage: "Password Diubah",
  },
  passwordChangedDescription: {
    id: "account.password.changedDescription",
    defaultMessage: "Silakan masuk kembali dengan password baru Anda.",
  },
  passwordChangeFailedTitle: {
    id: "account.password.changeFailedTitle",
    defaultMessage: "Gagal Mengubah Password",
  },
  passwordChangeFailedFallback: {
    id: "account.password.changeFailedFallback",
    defaultMessage: "Terjadi kesalahan saat mengubah password.",
  },
  reviewsTitle: {
    id: "account.reviews.title",
    defaultMessage: "Review Saya",
  },
  reviewsSubtitle: {
    id: "account.reviews.subtitle",
    defaultMessage: "Ulasan yang pernah Anda tulis untuk kost.",
  },
  reviewsEmptyTitle: {
    id: "account.reviews.emptyTitle",
    defaultMessage: "Belum ada ulasan",
  },
  reviewsEmptyDescription: {
    id: "account.reviews.emptyDescription",
    defaultMessage:
      "Ulasan yang Anda tulis akan muncul di sini setelah Anda menginap dan memberikan penilaian.",
  },
  reviewsExplore: {
    id: "account.reviews.explore",
    defaultMessage: "Jelajahi Kost",
  },
});

export const accountValueMessages = {
  nameUpdatedDescription: {
    id: "account.name.updatedDescription",
    defaultMessage: "Nama lengkap berhasil diubah menjadi {name}.",
  },
} satisfies Record<string, MessageDescriptor>;

export const dashboardMessages = defineMessages({
  subtitle: {
    id: "dashboard.subtitle",
    defaultMessage:
      "Pusat kendali dan dashboard multi-role Formulatrix Kost Finder Platform.",
  },
  quickAccess: {
    id: "dashboard.quickAccess",
    defaultMessage: "Akses Cepat Modul Berdasarkan Wewenang",
  },
  kostsTitle: {
    id: "dashboard.kosts.title",
    defaultMessage: "Kelola Properti Kost",
  },
  kostsDescription: {
    id: "dashboard.kosts.description",
    defaultMessage:
      "Daftarkan hunian baru, edit foto & harga, serta ubah ketersediaan kamar kosong secara instan.",
  },
  kostsOpen: {
    id: "dashboard.kosts.open",
    defaultMessage: "Buka Kelola Kost",
  },
  kostsCreate: {
    id: "dashboard.kosts.create",
    defaultMessage: "+ Tambah Kost Baru",
  },
  hrTitle: {
    id: "dashboard.hr.title",
    defaultMessage: "Kurasi Rekomendasi HR",
  },
  hrDescription: {
    id: "dashboard.hr.description",
    defaultMessage:
      "Kelola rekomendasi hunian rekanan resmi Formulatrix untuk karyawan baru dan mahasiswa magang.",
  },
  hrOpen: {
    id: "dashboard.hr.open",
    defaultMessage: "Buka Rekomendasi HR",
  },
  adminTitle: {
    id: "dashboard.admin.title",
    defaultMessage: "Admin & GA Control",
  },
  adminDescription: {
    id: "dashboard.admin.description",
    defaultMessage:
      "Manajemen akun pengguna, penetapan peran RBAC, moderasi global, serta titik acuan kantor FMLX.",
  },
  adminOpen: {
    id: "dashboard.admin.open",
    defaultMessage: "Buka Admin Center",
  },
  accountTitle: {
    id: "dashboard.account.title",
    defaultMessage: "Profil Akun Aktif",
  },
  accountDescription: {
    id: "dashboard.account.description",
    defaultMessage: "Identitas dan hak otorisasi sesi saat ini",
  },
  securityTitle: {
    id: "dashboard.security.title",
    defaultMessage: "Keamanan & Sesi",
  },
  securityDescription: {
    id: "dashboard.security.description",
    defaultMessage: "Token JWT Bearer dan hak akses endpoint",
  },
  securityBody: {
    id: "dashboard.security.body",
    defaultMessage:
      "Autentikasi dikelola dengan aman di browser local storage dan otomatis disematkan pada setiap request API KostFinder.",
  },
  securityTip: {
    id: "dashboard.security.tip",
    defaultMessage:
      "Untuk berganti akun dengan role berbeda (Admin / HR / Owner), gunakan tombol Logout di navbar.",
  },
});

export const dashboardValueMessages = {
  welcome: {
    id: "dashboard.welcome",
    defaultMessage: "Selamat Datang, {name}!",
  },
} satisfies Record<string, MessageDescriptor>;

export const navMessages = defineMessages({
  groupMain: {
    id: "nav.group.main",
    defaultMessage: "Menu Utama",
  },
  dashboard: {
    id: "nav.dashboard",
    defaultMessage: "Dashboard Hub",
  },
  catalog: {
    id: "nav.catalog",
    defaultMessage: "Katalog Pencarian",
  },
  catalogTooltip: {
    id: "nav.catalogTooltip",
    defaultMessage: "Katalog Pencarian Publik",
  },
  groupManage: {
    id: "nav.group.manage",
    defaultMessage: "Kelola Properti",
  },
  manageKostsAdmin: {
    id: "nav.manageKostsAdmin",
    defaultMessage: "Kelola & Delegasi Kost",
  },
  manageKostsOwner: {
    id: "nav.manageKostsOwner",
    defaultMessage: "Daftar Kost Saya",
  },
  reviewsAdmin: {
    id: "nav.reviewsAdmin",
    defaultMessage: "Ulasan & Moderasi",
  },
  reviewsOwner: {
    id: "nav.reviewsOwner",
    defaultMessage: "Ulasan Penghuni",
  },
  groupHr: {
    id: "nav.group.hr",
    defaultMessage: "HR Onboarding",
  },
  hrRecommendations: {
    id: "nav.hrRecommendations",
    defaultMessage: "Rekomendasi Kos HR",
  },
  groupAdmin: {
    id: "nav.group.admin",
    defaultMessage: "Admin & GA Center",
  },
  users: {
    id: "nav.users",
    defaultMessage: "Pengguna & Role (RBAC)",
  },
  facilities: {
    id: "nav.facilities",
    defaultMessage: "Master Fasilitas",
  },
  offices: {
    id: "nav.offices",
    defaultMessage: "Cabang Kantor FMLX",
  },
  groupAccount: {
    id: "nav.group.account",
    defaultMessage: "Akun",
  },
  account: {
    id: "nav.account",
    defaultMessage: "Akun Saya",
  },
  reviews: {
    id: "nav.reviews",
    defaultMessage: "Review Saya",
  },
  logout: {
    id: "nav.logout",
    defaultMessage: "Keluar Akun",
  },
  userFallback: {
    id: "nav.userFallback",
    defaultMessage: "User",
  },
});

export const pageTitleMessages = defineMessages({
  dashboard: {
    id: "nav.pageTitle.dashboard",
    defaultMessage: "Dashboard Hub",
  },
  kostsCreate: {
    id: "nav.pageTitle.kostsCreate",
    defaultMessage: "Tambah Kost Baru",
  },
  kostsEdit: {
    id: "nav.pageTitle.kostsEdit",
    defaultMessage: "Edit Kost",
  },
  kosts: {
    id: "nav.pageTitle.kosts",
    defaultMessage: "Kelola Properti Kost",
  },
  reviews: {
    id: "nav.pageTitle.reviews",
    defaultMessage: "Ulasan & Moderasi Penghuni",
  },
  accountProfile: {
    id: "nav.pageTitle.accountProfile",
    defaultMessage: "Akun Saya",
  },
  accountReviews: {
    id: "nav.pageTitle.accountReviews",
    defaultMessage: "Review Saya",
  },
  hrRecommendations: {
    id: "nav.pageTitle.hrRecommendations",
    defaultMessage: "Kurasi Rekomendasi HR",
  },
  adminUsers: {
    id: "nav.pageTitle.adminUsers",
    defaultMessage: "Pengguna & Role (RBAC)",
  },
  adminFacilities: {
    id: "nav.pageTitle.adminFacilities",
    defaultMessage: "Master Fasilitas",
  },
  adminOffice: {
    id: "nav.pageTitle.adminOffice",
    defaultMessage: "Manajemen Kantor FMLX",
  },
  admin: {
    id: "nav.pageTitle.admin",
    defaultMessage: "Admin & GA Control Center",
  },
});
