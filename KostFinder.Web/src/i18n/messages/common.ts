import { defineMessages, type MessageDescriptor } from "react-intl";

export const commonMessages = defineMessages({
  accountMenu: {
    id: "header.accountMenu",
    defaultMessage: "Menu akun",
  },
  userFallback: {
    id: "header.userFallback",
    defaultMessage: "Pengguna",
  },
  openDashboard: {
    id: "header.openDashboard",
    defaultMessage: "Buka Dashboard",
  },
  profile: {
    id: "header.profile",
    defaultMessage: "Profil Saya",
  },
  myReviews: {
    id: "header.myReviews",
    defaultMessage: "Review Saya",
  },
  login: {
    id: "header.login",
    defaultMessage: "Masuk Akun",
  },
  switchToEnglish: {
    id: "header.switchToEnglish",
    defaultMessage: "Ganti ke Bahasa Inggris",
  },
  switchToIndonesian: {
    id: "header.switchToIndonesian",
    defaultMessage: "Ganti ke Bahasa Indonesia",
  },
  language: {
    id: "header.language",
    defaultMessage: "Bahasa",
  },
  languageIndonesian: {
    id: "header.languageIndonesian",
    defaultMessage: "Indonesian",
  },
  languageEnglish: {
    id: "header.languageEnglish",
    defaultMessage: "English",
  },
  logout: {
    id: "common.logout",
    defaultMessage: "Keluar",
  },
  cancel: {
    id: "common.cancel",
    defaultMessage: "Batal",
  },
  cities: {
    id: "common.cities",
    defaultMessage: "Salatiga, Semarang & Bandung",
  },
  themeToggle: {
    id: "theme.toggle",
    defaultMessage: "Ganti tema",
  },
  themeLight: {
    id: "theme.light",
    defaultMessage: "Terang",
  },
  themeDark: {
    id: "theme.dark",
    defaultMessage: "Gelap",
  },
  themeSystem: {
    id: "theme.system",
    defaultMessage: "Sistem",
  },
  logoutTitle: {
    id: "logout.title",
    defaultMessage: "Konfirmasi Keluar",
  },
  logoutDescription: {
    id: "logout.description",
    defaultMessage:
      "Apakah Anda yakin ingin keluar dari akun? Sesi Anda akan berakhir.",
  },
});

export const commonValueMessages = {
  footerTagline: {
    id: "footer.tagline",
    defaultMessage:
      "Platform direktori dan pencarian hunian terpadu untuk karyawan dan intern di lingkungan <strong>PT Formulatrix Indonesia</strong>.",
  },
  footerRights: {
    id: "footer.rights",
    defaultMessage:
      "© {year} Formulatrix Kost Finder. Hak cipta dilindungi.",
  },
} satisfies Record<string, MessageDescriptor>;
