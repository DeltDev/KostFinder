import { defineMessages, type MessageDescriptor } from "react-intl";

export const homeMessages = defineMessages({
  heroTitle: {
    id: "home.hero.title",
    defaultMessage: "Cari Kost Dekat Kantor Lebih Mudah",
  },
  heroSubtitle: {
    id: "home.hero.subtitle",
    defaultMessage:
      "Direktori hunian resmi bagi seluruh tim PT Formulatrix Indonesia. Akses informasi lokasi, fasilitas, dan ketersediaan kamar secara transparan.",
  },
  startSearch: {
    id: "home.hero.startSearch",
    defaultMessage: "Mulai Cari Kost",
  },
  registerKost: {
    id: "home.hero.registerKost",
    defaultMessage: "Daftarkan Kost",
  },
  noMiddleman: {
    id: "home.hero.noMiddleman",
    defaultMessage: "Tanpa Biaya Perantara",
  },
  contactOwner: {
    id: "home.hero.contactOwner",
    defaultMessage: "Hubungi langsung pemilik kost",
  },
  multiOffice: {
    id: "home.hero.multiOffice",
    defaultMessage: "Multi-Lokasi Kantor",
  },
  viewFeatured: {
    id: "home.hero.viewFeatured",
    defaultMessage: "Lihat Kost Pilihan",
  },
  verifiedData: {
    id: "home.hero.verifiedData",
    defaultMessage:
      "Data kost akurat & terverifikasi langsung terhadap titik lokasi kantor",
  },
  featuredTitle: {
    id: "home.featured.title",
    defaultMessage: "Kost Pilihan Dekat Kantor",
  },
  featuredSubtitle: {
    id: "home.featured.subtitle",
    defaultMessage:
      "Rekomendasi hunian siap huni dengan jarak terdekat ke kantor PT Formulatrix Indonesia.",
  },
  viewAllOnMap: {
    id: "home.featured.viewAllOnMap",
    defaultMessage: "Lihat Semua di Peta",
  },
  featuredNoPhoto: {
    id: "home.featured.noPhoto",
    defaultMessage: "Foto kost belum tersedia",
  },
  featuredLoadError: {
    id: "home.featured.loadError",
    defaultMessage: "Kost pilihan belum bisa dimuat.",
  },
  featuredEmptyOffice: {
    id: "home.featured.emptyOffice",
    defaultMessage: "Belum ada kost tersedia di sekitar kantor ini.",
  },
  featuredViewAllKosts: {
    id: "home.featured.viewAllKosts",
    defaultMessage: "Lihat semua kost",
  },
  featuredChooseOffice: {
    id: "home.featured.chooseOffice",
    defaultMessage: "Pilih lokasi kantor",
  },
  kostTypeMale: {
    id: "home.kostType.male",
    defaultMessage: "Putra",
  },
  kostTypeFemale: {
    id: "home.kostType.female",
    defaultMessage: "Putri",
  },
  kostTypeMixed: {
    id: "home.kostType.mixed",
    defaultMessage: "Campur",
  },
  contact: {
    id: "home.kost.contact",
    defaultMessage: "Hubungi",
  },
  explorerTitle: {
    id: "home.explorer.title",
    defaultMessage: "Lihat Sebaran Seluruh Kost di Peta Interaktif",
  },
  explorerDescription: {
    id: "home.explorer.description",
    defaultMessage:
      "Buka tampilan peta interaktif untuk membandingkan jarak riil setiap hunian terhadap berbagai lokasi kantor PT Formulatrix Indonesia, lengkap dengan filter tipe kamar, fasilitas, dan anggaran.",
  },
  explorerOpen: {
    id: "home.explorer.open",
    defaultMessage: "Buka Peta Interaktif & Seluruh Kost",
  },
  officePoints: {
    id: "home.explorer.officePoints",
    defaultMessage: "Titik Kantor Formulatrix",
  },
  registrationTitle: {
    id: "home.registration.title",
    defaultMessage: "Pendaftaran Kost Baru",
  },
  registrationDescription: {
    id: "home.registration.description",
    defaultMessage:
      "Punya properti kost di sekitar kantor Formulatrix? Daftarkan hunian Anda melalui tim HRD via email untuk verifikasi resmi dan penayangan langsung di direktori.",
  },
  officialVerification: {
    id: "home.registration.officialVerification",
    defaultMessage: "Verifikasi Resmi Formulatrix",
  },
  step1Title: {
    id: "home.registration.step1.title",
    defaultMessage: "Kirim Email ke HRD",
  },
  step1Description: {
    id: "home.registration.step1.description",
    defaultMessage:
      "Kirim rincian nama kost, alamat, tipe kamar, fasilitas, rentang harga, dan kontak WhatsApp.",
  },
  step2Title: {
    id: "home.registration.step2.title",
    defaultMessage: "Verifikasi HRD",
  },
  step2Description: {
    id: "home.registration.step2.description",
    defaultMessage:
      "Tim HRD meninjau keabsahan dan kelayakan jarak riil terhadap kantor PT Formulatrix Indonesia.",
  },
  step3Title: {
    id: "home.registration.step3.title",
    defaultMessage: "Akun Dibuatkan Admin",
  },
  step3Description: {
    id: "home.registration.step3.description",
    defaultMessage:
      "Admin membuatkan kredensial login portal dan properti Anda otomatis tampil di direktori.",
  },
  sendEmail: {
    id: "home.registration.sendEmail",
    defaultMessage: "Kirim Pengajuan via Email",
  },
  haveAccount: {
    id: "home.registration.haveAccount",
    defaultMessage: "Sudah Punya Akun? Masuk",
  },
  emailSubject: {
    id: "home.registration.emailSubject",
    defaultMessage:
      "Pengajuan Pendaftaran Kost Baru - Formulatrix Salatiga",
  },
  emailBody: {
    id: "home.registration.emailBody",
    defaultMessage:
      "Halo Tim HRD Formulatrix Salatiga,\n\nSaya ingin mengajukan pendaftaran kost untuk katalog KostFinder.\n\n- Nama Kost: \n- Alamat Lengkap: \n- Estimasi Jarak ke Kantor: \n- Tipe (Putra/Putri/Campur): \n- Fasilitas Utama: \n- Rentang Harga: \n- Nomor WhatsApp Pemilik: \n\nTerima kasih.",
  },
});

export const homeValueMessages = {
  featuredOfficeTitle: {
    id: "home.featured.officeTitle",
    defaultMessage: "Kost Pilihan Dekat Kantor {city}",
  },
  featuredOfficeSubtitle: {
    id: "home.featured.officeSubtitle",
    defaultMessage:
      "Rekomendasi hunian siap huni dengan jarak terdekat ke kantor {officeName}.",
  },
  featuredSubtitleFallback: {
    id: "home.featured.subtitleFallback",
    defaultMessage:
      "Rekomendasi hunian siap huni dengan jarak terdekat ke kantor.",
  },
  featuredDistanceToOffice: {
    id: "home.featured.distanceToOffice",
    defaultMessage: "{distance} ke kantor",
  },
  featuredViewDetail: {
    id: "home.featured.viewDetail",
    defaultMessage: "Lihat detail {kostName}",
  },
  distanceToOffice: {
    id: "home.kost.distanceToOffice",
    defaultMessage: "{distance, number} m ke kantor",
  },
  roomsAvailable: {
    id: "home.kost.roomsAvailable",
    defaultMessage:
      "{count, plural, one {# kamar kosong} other {# kamar kosong}}",
  },
  whatsappInquiry: {
    id: "home.kost.whatsappInquiry",
    defaultMessage:
      "Halo, saya ingin menanyakan info kamar di {kostName} dari Formulatrix Kost Finder.",
  },
} satisfies Record<string, MessageDescriptor>;
