import { defineMessages, type MessageDescriptor } from "react-intl";

export const adminUserMessages = defineMessages({
  pageTitle: {
    id: "admin.users.page.title",
    defaultMessage: "Manajemen Pengguna",
  },
  pageDescription: {
    id: "admin.users.page.description",
    defaultMessage:
      "Kelola akun terdaftar dan otorisasi RBAC (Admin, HR, Kost Owner, User).",
  },
  retry: {
    id: "admin.users.retry",
    defaultMessage: "Coba Lagi",
  },
  loadErrorFallback: {
    id: "admin.users.error.loadFallback",
    defaultMessage: "Terjadi kesalahan saat memuat data.",
  },
  metricsTotal: {
    id: "admin.users.metrics.total",
    defaultMessage: "Total Akun",
  },
  roleUser: {
    id: "admin.users.role.user",
    defaultMessage: "User",
  },
  roleKostOwner: {
    id: "admin.users.role.kostOwner",
    defaultMessage: "Kost Owner",
  },
  roleHr: {
    id: "admin.users.role.hr",
    defaultMessage: "HR Onboarding",
  },
  roleAdmin: {
    id: "admin.users.role.admin",
    defaultMessage: "Administrator",
  },
  searchPlaceholder: {
    id: "admin.users.search.placeholder",
    defaultMessage: "Cari nama atau email pengguna...",
  },
  searchClear: {
    id: "admin.users.search.clear",
    defaultMessage: "Hapus pencarian",
  },
  filterLabel: {
    id: "admin.users.filter.label",
    defaultMessage: "Filter",
  },
  filterRoleLabel: {
    id: "admin.users.filter.roleLabel",
    defaultMessage: "Filter Role",
  },
  filterAllRoles: {
    id: "admin.users.filter.allRoles",
    defaultMessage: "Semua Role",
  },
  filterReset: {
    id: "admin.users.filter.reset",
    defaultMessage: "Reset Filter",
  },
  createButton: {
    id: "admin.users.create.button",
    defaultMessage: "Tambah Pengguna",
  },
  tableName: {
    id: "admin.users.table.name",
    defaultMessage: "Nama Lengkap",
  },
  tableEmail: {
    id: "admin.users.table.email",
    defaultMessage: "Email",
  },
  tableRole: {
    id: "admin.users.table.role",
    defaultMessage: "Role Akses",
  },
  tableJoined: {
    id: "admin.users.table.joined",
    defaultMessage: "Bergabung",
  },
  tableActions: {
    id: "admin.users.table.actions",
    defaultMessage: "Aksi",
  },
  tableEmpty: {
    id: "admin.users.table.empty",
    defaultMessage:
      "Tidak ada pengguna yang cocok dengan pencarian atau filter.",
  },
  actionsMenu: {
    id: "admin.users.actions.menu",
    defaultMessage: "Menu Aksi",
  },
  actionsTitle: {
    id: "admin.users.actions.title",
    defaultMessage: "Aksi Pengguna",
  },
  actionsEditProfile: {
    id: "admin.users.actions.editProfile",
    defaultMessage: "Ubah Profil",
  },
  actionsEditRole: {
    id: "admin.users.actions.editRole",
    defaultMessage: "Ubah Role",
  },
  actionsDelete: {
    id: "admin.users.actions.delete",
    defaultMessage: "Hapus Pengguna",
  },
  rowsPerPage: {
    id: "admin.users.pagination.rowsPerPage",
    defaultMessage: "Baris per halaman:",
  },
  paginationShowing: {
    id: "admin.users.pagination.showing",
    defaultMessage: "Menampilkan",
  },
  paginationOf: {
    id: "admin.users.pagination.of",
    defaultMessage: "dari",
  },
  paginationUsers: {
    id: "admin.users.pagination.users",
    defaultMessage: "pengguna",
  },
  createTitle: {
    id: "admin.users.create.title",
    defaultMessage: "Tambah Pengguna Baru",
  },
  createDescription: {
    id: "admin.users.create.description",
    defaultMessage: "Masukkan data pengguna untuk membuat akun baru.",
  },
  formFullName: {
    id: "admin.users.form.fullName",
    defaultMessage: "Nama Lengkap",
  },
  formFullNamePlaceholder: {
    id: "admin.users.form.fullNamePlaceholder",
    defaultMessage: "Contoh: Budi Santoso",
  },
  formEmail: {
    id: "admin.users.form.email",
    defaultMessage: "Email",
  },
  formEmailPlaceholder: {
    id: "admin.users.form.emailPlaceholder",
    defaultMessage: "Contoh: budi.santoso@formulatrix.com",
  },
  formPassword: {
    id: "admin.users.form.password",
    defaultMessage: "Password",
  },
  formPasswordPlaceholder: {
    id: "admin.users.form.passwordPlaceholder",
    defaultMessage: "Masukkan password awal (minimal 6 karakter)...",
  },
  formRole: {
    id: "admin.users.form.role",
    defaultMessage: "Hak Akses (Role)",
  },
  rolePlaceholder: {
    id: "admin.users.rolePlaceholder",
    defaultMessage: "Pilih role...",
  },
  cancel: {
    id: "admin.users.cancel",
    defaultMessage: "Batal",
  },
  createSubmit: {
    id: "admin.users.create.submit",
    defaultMessage: "Simpan",
  },
  createSuccessTitle: {
    id: "admin.users.create.successTitle",
    defaultMessage: "Pengguna Ditambahkan",
  },
  createErrorTitle: {
    id: "admin.users.create.errorTitle",
    defaultMessage: "Gagal Menambahkan Pengguna",
  },
  createErrorFallback: {
    id: "admin.users.create.errorFallback",
    defaultMessage: "Terjadi kesalahan saat membuat akun pengguna.",
  },
  deleteTitle: {
    id: "admin.users.delete.title",
    defaultMessage: "Hapus Pengguna?",
  },
  deleteConfirmPrefix: {
    id: "admin.users.delete.confirmPrefix",
    defaultMessage: "Apakah Anda yakin ingin menghapus akun",
  },
  deleteConfirmSuffix: {
    id: "admin.users.delete.confirmSuffix",
    defaultMessage: "? Pengguna tidak akan dapat login kembali setelah dihapus.",
  },
  deleteSelfWarning: {
    id: "admin.users.delete.selfWarning",
    defaultMessage:
      "Anda tidak dapat menghapus akun Anda sendiri yang sedang aktif.",
  },
  deleteSubmit: {
    id: "admin.users.delete.submit",
    defaultMessage: "Hapus Pengguna",
  },
  deleteSuccessTitle: {
    id: "admin.users.delete.successTitle",
    defaultMessage: "Pengguna Dihapus",
  },
  deleteErrorTitle: {
    id: "admin.users.delete.errorTitle",
    defaultMessage: "Gagal Menghapus Pengguna",
  },
  deleteErrorFallback: {
    id: "admin.users.delete.errorFallback",
    defaultMessage: "Terjadi kesalahan saat menghapus pengguna.",
  },
  userFallback: {
    id: "admin.users.userFallback",
    defaultMessage: "pengguna",
  },
  editTitle: {
    id: "admin.users.edit.title",
    defaultMessage: "Ubah Data Pengguna",
  },
  editDescription: {
    id: "admin.users.edit.description",
    defaultMessage: "Perbarui nama lengkap dan alamat email akun pengguna.",
  },
  saveChanges: {
    id: "admin.users.saveChanges",
    defaultMessage: "Simpan Perubahan",
  },
  editSuccessTitle: {
    id: "admin.users.edit.successTitle",
    defaultMessage: "Data Pengguna Diperbarui",
  },
  editErrorTitle: {
    id: "admin.users.edit.errorTitle",
    defaultMessage: "Gagal Memperbarui Pengguna",
  },
  editErrorFallback: {
    id: "admin.users.edit.errorFallback",
    defaultMessage: "Terjadi kesalahan saat memperbarui data pengguna.",
  },
  editRoleTitle: {
    id: "admin.users.editRole.title",
    defaultMessage: "Ubah Hak Akses (Role)",
  },
  editRoleDescriptionPrefix: {
    id: "admin.users.editRole.descriptionPrefix",
    defaultMessage: "Tentukan hak akses untuk pengguna",
  },
  editRoleNewRole: {
    id: "admin.users.editRole.newRole",
    defaultMessage: "Pilih Role Baru",
  },
  editRoleSelfDemotion: {
    id: "admin.users.editRole.selfDemotion",
    defaultMessage:
      "Anda tidak dapat menurunkan role akun Anda sendiri dari Administrator.",
  },
  editRoleSuccessTitle: {
    id: "admin.users.editRole.successTitle",
    defaultMessage: "Role Diperbarui",
  },
  editRoleErrorTitle: {
    id: "admin.users.editRole.errorTitle",
    defaultMessage: "Gagal Mengubah Role",
  },
  editRoleErrorFallback: {
    id: "admin.users.editRole.errorFallback",
    defaultMessage: "Terjadi kesalahan saat mengubah hak akses pengguna.",
  },
});

export const adminUserValueMessages = {
  loadError: {
    id: "admin.users.error.load",
    defaultMessage: "Gagal memuat data pengguna: {message}",
  },
  createSuccessDescription: {
    id: "admin.users.create.successDescription",
    defaultMessage: "Akun {name} berhasil dibuat.",
  },
  deleteSuccessDescription: {
    id: "admin.users.delete.successDescription",
    defaultMessage: "Akun {name} berhasil dihapus.",
  },
  editSuccessDescription: {
    id: "admin.users.edit.successDescription",
    defaultMessage: "Profil pengguna {name} berhasil disimpan.",
  },
  editRoleSuccessDescription: {
    id: "admin.users.editRole.successDescription",
    defaultMessage:
      "Hak akses pengguna {name} berhasil diubah menjadi {role}.",
  },
} satisfies Record<string, MessageDescriptor>;
