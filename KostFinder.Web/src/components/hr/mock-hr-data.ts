import type { HrPartnerListing, OnboardingKitSummary } from "./types";

export const MOCK_HR_PARTNERS: HrPartnerListing[] = [
  {
    id: "kost-1",
    name: "Kost Griya Formulatrix Asri",
    type: "Mixed",
    address: "Jl. Soekarno Hatta No. 42, Argomulyo",
    area: "Argomulyo",
    distanceMeters: 450,
    basePriceMonthly: 1250000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 12,
    availableRooms: 3,
    contactWhatsApp: "081234567890",
    isVerified: true,
    notesForNewHires:
      "Rekomendasi utama: 5 menit jalan kaki dari kantor, pemilik ramah, ada area parkir mobil karyawan.",
    primaryImage:
      "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
  },
  {
    id: "kost-2",
    name: "Kost Putri Melati Cantika",
    type: "Female",
    address: "Jl. Noborejo Indah RT 02/RW 04, Argomulyo",
    area: "Noborejo",
    distanceMeters: 750,
    basePriceMonthly: 850000,
    electricityIncluded: true,
    waterIncluded: true,
    totalRooms: 10,
    availableRooms: 2,
    contactWhatsApp: "082134567891",
    isVerified: true,
    notesForNewHires:
      "Khusus karyawati & intern wanita. Sudah banyak karyawan perempuan FMLX yang tinggal di sini. Aman & bersih.",
    primaryImage:
      "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
  },
  {
    id: "kost-3",
    name: "Kost Putra Garuda Perkasa",
    type: "Male",
    address: "Jl. Veteran No. 18, Cebongan, Argomulyo",
    area: "Cebongan",
    distanceMeters: 1100,
    basePriceMonthly: 900000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 15,
    availableRooms: 4,
    contactWhatsApp: "085234567892",
    isVerified: true,
    notesForNewHires:
      "Akses gerbang 24 jam bebas jam malam, cocok untuk engineer dengan ritme kerja lembur / shift.",
    primaryImage:
      "https://images.unsplash.com/photo-1540518614846-7ede433c4ef3?auto=format&fit=crop&w=800&q=80",
  },
  {
    id: "kost-4",
    name: "Paviliun Hijau Sidorejo",
    type: "Mixed",
    address: "Jl. Diponegoro No. 88, Sidorejo",
    area: "Sidorejo",
    distanceMeters: 2300,
    basePriceMonthly: 1650000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 8,
    availableRooms: 1,
    contactWhatsApp: "081334567893",
    isVerified: true,
    notesForNewHires:
      "Fasilitas premium water heater & AC. Cocok untuk permanent staff atau lead yang membawa kendaraan pribadi.",
    primaryImage:
      "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
  },
];

export const MOCK_ONBOARDING_SUMMARY: OnboardingKitSummary = {
  preparedBy: "Dewi Lestari (HR People & Culture)",
  department: "Human Resources - Formulatrix Indonesia",
  targetBatch: "Onboarding Karyawan Baru & Magang Batch Q4",
  generatedDate: "10 November 2026",
  totalRecommendations: 4,
};

