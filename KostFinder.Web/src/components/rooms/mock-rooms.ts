import type { PublicRoomTier, RoomFacility } from "./types";

export const MASTER_ROOM_FACILITIES: RoomFacility[] = [
  { id: 1, name: "Kamar Mandi Dalam", iconName: "Bath" },
  { id: 2, name: "AC", iconName: "Wind" },
  { id: 10, name: "Kasur Springbed", iconName: "Bed" },
  { id: 11, name: "Lemari Pakaian", iconName: "Archive" },
  { id: 12, name: "Meja & Kursi Kerja", iconName: "Laptop" },
  { id: 13, name: "Water Heater", iconName: "Flame" },
  { id: 14, name: "Jendela Luar", iconName: "Maximize2" },
  { id: 15, name: "Kulkas Mini", iconName: "Refrigerator" },
];

export const MOCK_PUBLIC_ROOM_TIERS: PublicRoomTier[] = [
  {
    id: "room-101",
    kostId: "kost-1",
    name: "Standard Room",
    availableRooms: 2,
    priceMonthly: 1250000,
    length: 3.0,
    width: 3.5,
    description:
      "Kamar nyaman dengan sirkulasi udara baik dan pencahayaan optimal. Dilengkapi meja belajar dan kasur springbed empuk.",
    images: [
      {
        id: "img-r-1",
        imagePath:
          "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
        thumbnailPath:
          "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=400&q=80",
        caption: "Area Tempat Tidur & Meja Kerja",
        displayOrder: 0,
      },
    ],
    facilities: [
      { id: 1, name: "Kamar Mandi Dalam", iconName: "Bath" },
      { id: 10, name: "Kasur Springbed", iconName: "Bed" },
      { id: 11, name: "Lemari Pakaian", iconName: "Archive" },
      { id: 12, name: "Meja & Kursi Kerja", iconName: "Laptop" },
    ],
  },
  {
    id: "room-102",
    kostId: "kost-1",
    name: "Deluxe AC",
    availableRooms: 1,
    priceMonthly: 1650000,
    length: 3.5,
    width: 4.0,
    description:
      "Kamar ber-AC dingin hemat energi dengan perabotan kayu modern, kamar mandi dalam dengan pemanas air (water heater).",
    images: [
      {
        id: "img-r-2",
        imagePath:
          "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=800&q=80",
        thumbnailPath:
          "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=400&q=80",
        caption: "Area Kamar Deluxe & AC",
        displayOrder: 0,
      },
      {
        id: "img-r-3",
        imagePath:
          "https://images.unsplash.com/photo-1584622650111-993a426fbf0a?auto=format&fit=crop&w=800&q=80",
        thumbnailPath:
          "https://images.unsplash.com/photo-1584622650111-993a426fbf0a?auto=format&fit=crop&w=400&q=80",
        caption: "Kamar Mandi Dalam & Water Heater",
        displayOrder: 1,
      },
    ],
    facilities: [
      { id: 1, name: "Kamar Mandi Dalam", iconName: "Bath" },
      { id: 2, name: "AC", iconName: "Wind" },
      { id: 10, name: "Kasur Springbed", iconName: "Bed" },
      { id: 11, name: "Lemari Pakaian", iconName: "Archive" },
      { id: 12, name: "Meja & Kursi Kerja", iconName: "Laptop" },
      { id: 13, name: "Water Heater", iconName: "Flame" },
      { id: 14, name: "Jendela Luar", iconName: "Maximize2" },
    ],
  },
  {
    id: "room-103",
    kostId: "kost-1",
    name: "VIP Executive Suite",
    availableRooms: 0,
    priceMonthly: 2100000,
    length: 4.0,
    width: 4.5,
    description:
      "Tipe kamar terluas dengan kulkas mini pribadi, smart desk, jendela besar menghadap taman, dan privasi maksimal.",
    images: [
      {
        id: "img-r-4",
        imagePath:
          "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
        thumbnailPath:
          "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=400&q=80",
        caption: "VIP Executive Suite View",
        displayOrder: 0,
      },
    ],
    facilities: [
      { id: 1, name: "Kamar Mandi Dalam", iconName: "Bath" },
      { id: 2, name: "AC", iconName: "Wind" },
      { id: 10, name: "Kasur Springbed", iconName: "Bed" },
      { id: 11, name: "Lemari Pakaian", iconName: "Archive" },
      { id: 12, name: "Meja & Kursi Kerja", iconName: "Laptop" },
      { id: 13, name: "Water Heater", iconName: "Flame" },
      { id: 14, name: "Jendela Luar", iconName: "Maximize2" },
      { id: 15, name: "Kulkas Mini", iconName: "Refrigerator" },
    ],
  },
];
