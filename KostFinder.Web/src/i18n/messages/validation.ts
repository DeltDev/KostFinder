import { defineMessages } from "react-intl";

export const validationMessages = defineMessages({
  passwordCurrentRequired: {
    id: "validation.password.currentRequired",
    defaultMessage: "Password saat ini wajib diisi.",
  },
  passwordNewMinLength: {
    id: "validation.password.newMinLength",
    defaultMessage: "Password baru minimal 6 karakter.",
  },
  passwordConfirmRequired: {
    id: "validation.password.confirmRequired",
    defaultMessage: "Konfirmasi password wajib diisi.",
  },
  passwordConfirmMismatch: {
    id: "validation.password.confirmMismatch",
    defaultMessage: "Konfirmasi password tidak cocok.",
  },
  passwordSameAsCurrent: {
    id: "validation.password.sameAsCurrent",
    defaultMessage: "Password baru harus berbeda dari password saat ini.",
  },
  fullNameRequired: {
    id: "validation.fullName.required",
    defaultMessage: "Nama lengkap wajib diisi.",
  },
  fullNameMax150: {
    id: "validation.fullName.max150",
    defaultMessage: "Nama lengkap maksimal 150 karakter.",
  },
  fullNameMax100: {
    id: "validation.fullName.max100",
    defaultMessage: "Nama lengkap maksimal 100 karakter.",
  },
  officeNameRequired: {
    id: "validation.office.nameRequired",
    defaultMessage: "Nama kantor wajib diisi.",
  },
  officeNameMax150: {
    id: "validation.office.nameMax150",
    defaultMessage: "Nama kantor maksimal 150 karakter.",
  },
  officeCityRequired: {
    id: "validation.office.cityRequired",
    defaultMessage: "Kota wajib diisi.",
  },
  officeCityMax100: {
    id: "validation.office.cityMax100",
    defaultMessage: "Kota maksimal 100 karakter.",
  },
  addressRequired: {
    id: "validation.address.required",
    defaultMessage: "Alamat wajib diisi.",
  },
  addressMax500: {
    id: "validation.address.max500",
    defaultMessage: "Alamat maksimal 500 karakter.",
  },
  latitudeRequired: {
    id: "validation.latitude.required",
    defaultMessage: "Latitude wajib diisi.",
  },
  latitudeInvalid: {
    id: "validation.latitude.invalid",
    defaultMessage: "Latitude harus berupa angka yang valid.",
  },
  latitudeRange: {
    id: "validation.latitude.range",
    defaultMessage: "Latitude harus berada di antara -90 dan 90.",
  },
  longitudeRequired: {
    id: "validation.longitude.required",
    defaultMessage: "Longitude wajib diisi.",
  },
  longitudeInvalid: {
    id: "validation.longitude.invalid",
    defaultMessage: "Longitude harus berupa angka yang valid.",
  },
  longitudeRange: {
    id: "validation.longitude.range",
    defaultMessage: "Longitude harus berada di antara -180 dan 180.",
  },
  officeStatusInvalid: {
    id: "validation.office.statusInvalid",
    defaultMessage: "Pilih status kantor yang valid.",
  },
  emailInvalid: {
    id: "validation.email.invalid",
    defaultMessage: "Format email tidak valid.",
  },
  emailRequired: {
    id: "validation.email.required",
    defaultMessage: "Email wajib diisi.",
  },
  emailMax256: {
    id: "validation.email.max256",
    defaultMessage: "Email maksimal 256 karakter.",
  },
  passwordRequired: {
    id: "validation.password.required",
    defaultMessage: "Password wajib diisi.",
  },
  passwordMinLength: {
    id: "validation.password.minLength",
    defaultMessage: "Password minimal 6 karakter.",
  },
  roleInvalid: {
    id: "validation.role.invalid",
    defaultMessage: "Pilih hak akses yang valid.",
  },
  kostImageInvalid: {
    id: "validation.kost.imageInvalid",
    defaultMessage:
      "Foto harus berupa URL yang valid atau diunggah ke server.",
  },
  kostNameRequired: {
    id: "validation.kost.nameRequired",
    defaultMessage: "Nama kost wajib diisi",
  },
  kostNameMax255: {
    id: "validation.kost.nameMax255",
    defaultMessage: "Nama kost maksimal 255 karakter",
  },
  kostTypeInvalid: {
    id: "validation.kost.typeInvalid",
    defaultMessage: "Pilih tipe penghuni kost",
  },
  kostDescriptionMax3000: {
    id: "validation.kost.descriptionMax3000",
    defaultMessage: "Deskripsi maksimal 3000 karakter",
  },
  kostAddressRequired: {
    id: "validation.kost.addressRequired",
    defaultMessage: "Alamat lengkap wajib diisi",
  },
  kostAddressMax500: {
    id: "validation.kost.addressMax500",
    defaultMessage: "Alamat maksimal 500 karakter",
  },
  kostGmapsUrlInvalid: {
    id: "validation.kost.gmapsUrlInvalid",
    defaultMessage:
      "Tautan Google Maps harus diawali dengan http:// atau https://",
  },
  kostContactNameRequired: {
    id: "validation.kost.contactNameRequired",
    defaultMessage: "Nama kontak pengelola wajib diisi",
  },
  kostContactNameMax150: {
    id: "validation.kost.contactNameMax150",
    defaultMessage: "Nama kontak maksimal 150 karakter",
  },
  kostContactNumberRequired: {
    id: "validation.kost.contactNumberRequired",
    defaultMessage: "Nomor kontak / WhatsApp wajib diisi",
  },
  kostContactNumberMax30: {
    id: "validation.kost.contactNumberMax30",
    defaultMessage: "Nomor kontak maksimal 30 karakter",
  },
  kostContactNumberInvalid: {
    id: "validation.kost.contactNumberInvalid",
    defaultMessage: "Format nomor WhatsApp tidak valid (contoh: 081234567890)",
  },
  roomNameRequired: {
    id: "validation.room.nameRequired",
    defaultMessage: "Nama tipe kamar wajib diisi.",
  },
  roomNameMax100: {
    id: "validation.room.nameMax100",
    defaultMessage: "Nama tipe kamar maksimal 100 karakter.",
  },
  roomPriceRequired: {
    id: "validation.room.priceRequired",
    defaultMessage: "Tarif sewa bulanan wajib diisi.",
  },
  roomPriceInvalid: {
    id: "validation.room.priceInvalid",
    defaultMessage: "Tarif sewa per bulan harus berupa angka lebih dari 0.",
  },
  roomCountRequired: {
    id: "validation.room.countRequired",
    defaultMessage: "Jumlah kamar wajib diisi.",
  },
  roomCountInvalid: {
    id: "validation.room.countInvalid",
    defaultMessage: "Jumlah kamar harus berupa bilangan bulat tidak negatif.",
  },
  roomLengthInvalid: {
    id: "validation.room.lengthInvalid",
    defaultMessage: "Panjang kamar harus berupa angka valid (0 - 99.99 meter).",
  },
  roomWidthInvalid: {
    id: "validation.room.widthInvalid",
    defaultMessage: "Lebar kamar harus berupa angka valid (0 - 99.99 meter).",
  },
  roomDescriptionMax1000: {
    id: "validation.room.descriptionMax1000",
    defaultMessage: "Deskripsi maksimal 1000 karakter.",
  },
  roomUnitsRequired: {
    id: "validation.room.unitsRequired",
    defaultMessage: "Jumlah unit kamar wajib diisi.",
  },
  roomUnitsInvalid: {
    id: "validation.room.unitsInvalid",
    defaultMessage:
      "Jumlah unit kamar harus berupa bilangan bulat tidak negatif (>= 0).",
  },
  roomUnitsMax999: {
    id: "validation.room.unitsMax999",
    defaultMessage: "Jumlah unit kamar maksimal 999 unit.",
  },
});
