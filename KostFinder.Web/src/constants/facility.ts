export const FACILITY_CATEGORY_META: Record<
  string,
  { title: string; subtitle: string }
> = {
  Room: {
    title: "Fasilitas Kamar (Pribadi)",
    subtitle: "Fasilitas yang disediakan di dalam setiap unit kamar",
  },
  Shared: {
    title: "Fasilitas Bersama",
    subtitle: "Sarana yang dapat dipakai bersama oleh seluruh penghuni kost",
  },
  Environment: {
    title: "Keamanan & Lingkungan",
    subtitle: "Proteksi keamanan lingkungan bagi kenyamanan penghuni",
  },
  Policy: {
    title: "Kebijakan & Ketentuan Sewa",
    subtitle: "Ketentuan operasional dan sewa yang berlaku bagi penghuni",
  },
};
