import type { KostItem } from "./types";

export interface OfficeLocation {
  id: string;
  name: string;
  shortName: string;
  /** Distinguishes two offices in the same city in the featured carousel heading. */
  branchLabel?: string;
  address: string;
  city: string;
  latitude: number;
  longitude: number;
}

// Names and coordinates mirror OfficeDataSeeder; ids stay stable because DB ids are random GUIDs.
export const FORMULATRIX_OFFICES: OfficeLocation[] = [
  {
    id: "fmlx-salatiga-1",
    name: "PT. Formulatrix Indonesia Salatiga",
    shortName: "Formulatrix Salatiga (Gedung Utama)",
    address: "Jl. Soekarno Hatta No.121, Cebongan, Kec. Argomulyo, Kota Salatiga, Jawa Tengah 50731",
    city: "Salatiga",
    latitude: -7.366326645028756,
    longitude: 110.51434726468285,
  },
  {
    id: "fmlx-salatiga-2",
    name: "Formulatrix New Building (PT. Promanufacture Indonesia) Salatiga",
    shortName: "Formulatrix New Building (Argomulyo)",
    branchLabel: "New Building",
    address: "Jl. Soekarno Hatta No.14, Cebongan, Kec. Argomulyo, Kota Salatiga, Jawa Tengah 50736",
    city: "Salatiga",
    latitude: -7.354570946569807,
    longitude: 110.51236536921692,
  },
  {
    id: "fmlx-semarang",
    name: "PT. Promanufacture Indonesia Semarang",
    shortName: "Promanufacture Semarang",
    address: "Jl. Tugu Wijaya III No.5, Randu Garut, Kec. Tugu, Kota Semarang, Jawa Tengah 50181",
    city: "Semarang",
    latitude: -6.9652793950880145,
    longitude: 110.33266184410834,
  },
  {
    id: "fmlx-bandung",
    name: "Formulatrix Bandung Innovation Lab",
    shortName: "Formulatrix Bandung",
    address: "Jl. Dr. Djunjunan No.2, Sukawarna, Kec. Sukajadi, Kota Bandung, Jawa Barat 40164",
    city: "Bandung",
    latitude: -6.891822383058736,
    longitude: 107.58087749836632,
  },
];

export const OFFICE_COORDINATES = FORMULATRIX_OFFICES.find(
  (office) => office.id === "fmlx-salatiga-1",
)!;

export const AVAILABLE_FACILITIES = [
  "Kamar Mandi Dalam",
  "AC",
  "Wi-Fi Cepat",
  "Kasur & Bantal",
  "Lemari Pakaian",
  "Meja Belajar",
  "Water Heater",
  "Parkir Mobil",
  "Parkir Motor Luas",
  "Dapur Bersama",
  "Kulkas Bersama",
  "Akses 24 Jam",
  "CCTV",
];

export const MOCK_KOSTS: KostItem[] = [
  {
    id: "kost-1",
    name: "Kost Griya Formulatrix Asri",
    slug: "kost-griya-formulatrix-asri",
    type: "Mixed",
    address: "Jl. Soekarno Hatta No. 42, Argomulyo, Salatiga",
    area: "Argomulyo",
    distanceMeters: 450,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 953 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 380 },
      { officeId: "fmlx-semarang", distanceMeters: 47990 },
      { officeId: "fmlx-bandung", distanceMeters: 327696 },
    ],
    basePriceMonthly: 1250000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 12,
    availableRooms: 3,
    contactWhatsApp: "6281234567890",
    primaryImage:
      "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
      "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "AC",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
      "Lemari Pakaian",
      "Parkir Mobil",
      "Akses 24 Jam",
    ],
    latitude: -7.3475,
    longitude: 110.5192,
    description:
      "Kost modern dan tenang tepat di seberang kawasan industri, hanya 5 menit jalan kaki ke kantor Formulatrix. Lingkungan bersih dan aman dengan penjagaan 24 jam.",
    isRecommended: true,
  },
  {
    id: "kost-2",
    name: "Kost Putri Melati Cantika",
    slug: "kost-putri-melati-cantika",
    type: "Female",
    address: "Jl. Noborejo Indah RT 02/RW 04, Argomulyo, Salatiga",
    area: "Noborejo",
    distanceMeters: 750,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 566 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 993 },
      { officeId: "fmlx-semarang", distanceMeters: 48595 },
      { officeId: "fmlx-bandung", distanceMeters: 328173 },
    ],
    basePriceMonthly: 850000,
    electricityIncluded: true,
    waterIncluded: true,
    totalRooms: 10,
    availableRooms: 2,
    contactWhatsApp: "6282134567891",
    primaryImage:
      "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
      "Lemari Pakaian",
      "Dapur Bersama",
      "Parkir Motor Luas",
      "CCTV",
    ],
    latitude: -7.351,
    longitude: 110.522,
    description:
      "Khusus karyawati & mahasiswi magang. Suasana sejuk, nyaman, dekat dengan warung makan dan minimarket. Sudah termasuk air dan listrik pemakaian wajar.",
    isRecommended: true,
  },
  {
    id: "kost-3",
    name: "Kost Putra Garuda Perkasa",
    slug: "kost-putra-garuda-perkasa",
    type: "Male",
    address: "Jl. Veteran No. 18, Cebongan, Argomulyo, Salatiga",
    area: "Cebongan",
    distanceMeters: 1100,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 1862 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 562 },
      { officeId: "fmlx-semarang", distanceMeters: 47052 },
      { officeId: "fmlx-bandung", distanceMeters: 327162 },
    ],
    basePriceMonthly: 900000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 15,
    availableRooms: 4,
    contactWhatsApp: "6285234567892",
    primaryImage:
      "https://images.unsplash.com/photo-1555854877-bab0e564b8d5?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1555854877-bab0e564b8d5?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "Kasur & Bantal",
      "Meja Belajar",
      "Wi-Fi Cepat",
      "Akses 24 Jam",
      "Parkir Motor Luas",
    ],
    latitude: -7.342,
    longitude: 110.515,
    description:
      "Kost putra eksklusif dengan area parkir motor yang sangat luas dan gerbang mandiri akses 24 jam. Bebas jam malam, cocok untuk sistem shift.",
  },
  {
    id: "kost-4",
    name: "Paviliun Hijau Sidorejo",
    slug: "paviliun-hijau-sidorejo",
    type: "Mixed",
    address: "Jl. Diponegoro No. 88, Sidorejo, Salatiga",
    area: "Sidorejo",
    distanceMeters: 2300,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 4035 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 2713 },
      { officeId: "fmlx-semarang", distanceMeters: 44939 },
      { officeId: "fmlx-bandung", distanceMeters: 326429 },
    ],
    basePriceMonthly: 1650000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 8,
    availableRooms: 1,
    contactWhatsApp: "6281334567893",
    primaryImage:
      "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "AC",
      "Water Heater",
      "Wi-Fi Cepat",
      "Parkir Mobil",
      "Kulkas Bersama",
      "Dapur Bersama",
    ],
    latitude: -7.331,
    longitude: 110.506,
    description:
      "Kost gaya paviliun dengan fasilitas lengkap setara apartemen mini. Dilengkapi water heater dan AC dingin, lingkungan tenang untuk istirahat setelah bekerja.",
    isRecommended: true,
  },
  {
    id: "kost-5",
    name: "Kost Putri Anggrek Resik",
    slug: "kost-putri-anggrek-resik",
    type: "Female",
    address: "Gang Dahlia No. 5, Randuacir, Salatiga",
    area: "Randuacir",
    distanceMeters: 1600,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 1286 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 62 },
      { officeId: "fmlx-semarang", distanceMeters: 47638 },
      { officeId: "fmlx-bandung", distanceMeters: 327484 },
    ],
    basePriceMonthly: 700000,
    electricityIncluded: true,
    waterIncluded: true,
    totalRooms: 14,
    availableRooms: 0,
    contactWhatsApp: "6287834567894",
    primaryImage:
      "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Wi-Fi Cepat",
      "Kasur & Bantal",
      "Lemari Pakaian",
      "Dapur Bersama",
      "Parkir Motor Luas",
    ],
    latitude: -7.355,
    longitude: 110.512,
    description:
      "Kost ramah kantong untuk karyawati dan mahasiswi. Saat ini kamar sedang penuh, silakan hubungi pemilik untuk reservasi periode berikutnya.",
  },
  {
    id: "kost-6",
    name: "Kost Mahameru Putra",
    slug: "kost-mahameru-putra",
    type: "Male",
    address: "Jl. Soekarno Hatta RT 05, Blotongan, Salatiga",
    area: "Blotongan",
    distanceMeters: 2800,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 5782 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 4495 },
      { officeId: "fmlx-semarang", distanceMeters: 43117 },
      { officeId: "fmlx-bandung", distanceMeters: 325019 },
    ],
    basePriceMonthly: 800000,
    electricityIncluded: true,
    waterIncluded: true,
    totalRooms: 16,
    availableRooms: 5,
    contactWhatsApp: "6289934567895",
    primaryImage:
      "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "Kasur & Bantal",
      "Wi-Fi Cepat",
      "Parkir Motor Luas",
      "Akses 24 Jam",
    ],
    latitude: -7.318,
    longitude: 110.495,
    description:
      "Kost putra dekat jalur utama Salatiga - Semarang. Akses transportasi mudah, dekat dengan berbagai pusat kuliner malam.",
  },
  {
    id: "kost-7",
    name: "Kost Mahkota Semarang Tugu",
    slug: "kost-mahkota-semarang-tugu",
    type: "Mixed",
    address: "Jl. Walisongo No. 88, Randu Garut, Tugu, Kota Semarang",
    area: "Tugu Semarang",
    distanceMeters: 400,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 48496 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 47215 },
      { officeId: "fmlx-semarang", distanceMeters: 396 },
      { officeId: "fmlx-bandung", distanceMeters: 304038 },
    ],
    basePriceMonthly: 1500000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 10,
    availableRooms: 2,
    contactWhatsApp: "6281398765432",
    primaryImage:
      "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "AC",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
      "Lemari Pakaian",
      "Meja Belajar",
      "Water Heater",
      "Parkir Mobil",
      "Akses 24 Jam",
    ],
    latitude: -6.9685,
    longitude: 110.3342,
    description:
      "Kost eksklusif dekat kawasan industri Tugu Wijaya Semarang. Fasilitas setara hotel dengan AC, smart TV, dan parkir mobil terlindung kanopi.",
    isRecommended: true,
  },
  {
    id: "kost-8",
    name: "Kost Pasteur Inovasi Bandung",
    slug: "kost-pasteur-inovasi-bandung",
    type: "Mixed",
    address: "Jl. Djunjunan Dalam No. 15, Sukawarna, Sukajadi, Kota Bandung",
    area: "Pasteur Bandung",
    distanceMeters: 350,
    officeDistances: [
      { officeId: "fmlx-salatiga-1", distanceMeters: 327607 },
      { officeId: "fmlx-salatiga-2", distanceMeters: 327188 },
      { officeId: "fmlx-semarang", distanceMeters: 303562 },
      { officeId: "fmlx-bandung", distanceMeters: 392 },
    ],
    basePriceMonthly: 1750000,
    electricityIncluded: false,
    waterIncluded: true,
    totalRooms: 12,
    availableRooms: 3,
    contactWhatsApp: "6281122334455",
    primaryImage:
      "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
    images: [
      "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
    ],
    facilities: [
      "Kamar Mandi Dalam",
      "AC",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
      "Meja Belajar",
      "Dapur Bersama",
      "Kulkas Bersama",
      "Akses 24 Jam",
    ],
    latitude: -6.8942,
    longitude: 107.5835,
    description:
      "Hunian strategis di kawasan Pasteur Bandung, hanya beberapa menit jalan kaki ke Formulatrix Bandung Innovation Lab.",
    isRecommended: true,
  },
];

export interface MockRoomItem {
  id: string;
  kostId?: string;
  name: string;
  type: string;
  size: string;
  priceMonthly: number;
  isAvailable: boolean;
  availableCount: number;
  image: string;
  facilities: string[];
}

export const MOCK_ROOMS: MockRoomItem[] = [
  {
    id: "room-1",
    name: "Kamar Standard Single",
    type: "Single",
    size: "3 x 3.5 m²",
    priceMonthly: 1200000,
    isAvailable: true,
    availableCount: 2,
    image:
      "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=600&q=80",
    facilities: [
      "Kamar Mandi Dalam",
      "Kasur Single",
      "Lemari Pakaian",
      "Meja Kerja",
      "Wi-Fi Cepat",
    ],
  },
  {
    id: "room-2",
    name: "Kamar Deluxe AC",
    type: "Deluxe",
    size: "3.5 x 4 m²",
    priceMonthly: 1650000,
    isAvailable: true,
    availableCount: 1,
    image:
      "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=600&q=80",
    facilities: [
      "AC",
      "Kamar Mandi Dalam",
      "Water Heater",
      "Kasur Queen Size",
      "Meja & Kursi Ergonomis",
      "Smart TV",
    ],
  },
  {
    id: "room-3",
    name: "Kamar Executive Balcony",
    type: "Executive",
    size: "4 x 4.5 m²",
    priceMonthly: 2100000,
    isAvailable: false,
    availableCount: 0,
    image:
      "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=600&q=80",
    facilities: [
      "Balkon Pribadi",
      "AC Inverter",
      "Kamar Mandi Dalam",
      "Water Heater",
      "Kulkas Mini",
      "Kasur King Size",
    ],
  },
];

export function getMockRoomsForKost(_kostId?: string): MockRoomItem[] {
  return MOCK_ROOMS;
}

