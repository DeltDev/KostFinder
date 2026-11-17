import { useState } from "react";
import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import {
  ArrowLeft,
  Check,
  CheckCircle2,
  MapPin,
  Maximize2,
  MessageCircle,
  Navigation,
  PencilLine,
  Phone,
  Share2,
  ShieldCheck,
  Sparkles,
  Star,
  Zap,
} from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { useAuth } from "@/hooks";
import {
  formatDistance,
  formatPrice,
  getMockReviewsForKost,
  getMockReviewSummary,
  getMockRoomsForKost,
  KostReviewDialog,
  MOCK_KOSTS,
  type MockReviewItem,
} from "@/components/kosts";

export const Route = createFileRoute("/_public/kosts/$kostId/")({
  component: KostDetailPage,
});

function KostDetailPage() {
  const { kostId } = Route.useParams();
  const [isCopied, setIsCopied] = useState(false);

  const { user, isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [isReviewDialogOpen, setIsReviewDialogOpen] = useState(false);
  const [userReview, setUserReview] = useState<MockReviewItem | null>(null);

  // Use matching mock kost or fallback to first
  const kost =
    MOCK_KOSTS.find((k) => k.id === kostId || k.slug === kostId) ??
    MOCK_KOSTS[0];

  const rooms = getMockRoomsForKost(kost.id);
  const mockReviews = getMockReviewsForKost(kost.id);
  const reviews = userReview ? [userReview, ...mockReviews] : mockReviews;
  const reviewSummary = getMockReviewSummary(kost.id);

  const handleOpenReviewDialog = () => {
    if (!isAuthenticated) {
      navigate({ to: "/auth/login" });
      return;
    }
    setIsReviewDialogOpen(true);
  };

  const typeLabel =
    kost.type === "Male"
      ? "Putra"
      : kost.type === "Female"
        ? "Putri"
        : "Campur";

  const handleShare = () => {
    navigator.clipboard.writeText(window.location.href);
    setIsCopied(true);
    setTimeout(() => setIsCopied(false), 2000);
  };

  const galleryImages = [
    kost.primaryImage,
    ...(kost.images ?? []),
    "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?auto=format&fit=crop&w=800&q=80",
  ].slice(0, 5);

  return (
    <div className="container max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6 space-y-8">
      {/* Top Breadcrumb & Action Bar */}
      <div className="flex items-center justify-between gap-4">
        <Button
          variant="ghost"
          size="sm"
          render={<Link to="/kosts" />}
          className="gap-2 text-muted-foreground hover:text-foreground cursor-pointer -ml-2"
        >
          <ArrowLeft className="size-4" />
          <span>Kembali ke Peta Pencarian</span>
        </Button>

        <div className="flex items-center gap-2">
          <Button
            variant="outline"
            size="sm"
            onClick={handleShare}
            className="gap-1.5 cursor-pointer text-xs"
          >
            {isCopied ? (
              <>
                <Check className="size-3.5 text-emerald-500" />
                <span>Link Disalin</span>
              </>
            ) : (
              <>
                <Share2 className="size-3.5" />
                <span>Bagikan</span>
              </>
            )}
          </Button>
        </div>
      </div>

      {/* Kost Header Title & Badges */}
      <div className="space-y-2">
        <div className="flex flex-wrap items-center gap-2">
          <Badge variant="secondary" className="font-semibold text-xs">
            Kost {typeLabel}
          </Badge>
          {kost.isRecommended && (
            <Badge className="bg-primary text-primary-foreground font-semibold text-xs gap-1">
              <Sparkles className="size-3" /> Rekomendasi HR
            </Badge>
          )}
          <Badge variant="outline" className="text-xs">
            {kost.availableRooms} kamar kosong dari {kost.totalRooms}
          </Badge>
        </div>

        <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
          {kost.name}
        </h1>

        <div className="flex flex-wrap items-center gap-x-4 gap-y-1.5 text-sm text-muted-foreground">
          <div className="flex items-center gap-1.5">
            <MapPin className="size-4 text-primary shrink-0" />
            <span>{kost.address}</span>
          </div>

          <span>•</span>

          <div className="flex items-center gap-1 text-amber-500 font-bold">
            <Star className="size-4 fill-amber-500" />
            <span>{reviewSummary.averageRating}</span>
            <span className="text-muted-foreground font-normal">
              ({reviewSummary.totalReviews} ulasan penghuni)
            </span>
          </div>

          <span>•</span>

          <div className="flex items-center gap-1 text-primary font-medium">
            <Navigation className="size-4 shrink-0" />
            <span>
              {formatDistance(kost.distanceMeters)} ke PT. Formulatrix Indonesia
              Salatiga
            </span>
          </div>
        </div>
      </div>

      {/* Hero Photo Gallery (1 large on left, 4 on right 2x2 grid) */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-3 h-[320px] sm:h-[420px] rounded-2xl overflow-hidden border border-border/80 shadow-sm bg-muted">
        {/* Main large photo */}
        <div className="md:col-span-2 h-full relative group overflow-hidden">
          <img
            src={galleryImages[0]}
            alt={kost.name}
            className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
          />
        </div>

        {/* 4 smaller thumbnail photos */}
        <div className="hidden md:grid md:col-span-2 grid-cols-2 gap-3 h-full">
          {galleryImages.slice(1, 5).map((imgUrl, idx) => (
            <div key={idx} className="relative group overflow-hidden bg-muted">
              <img
                src={imgUrl}
                alt={`${kost.name} - ${idx + 2}`}
                className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
              />
            </div>
          ))}
        </div>
      </div>

      {/* Two Columns: Content Details & Sticky Reservation Card */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 items-start">
        {/* LEFT COLUMN: Main Information */}
        <div className="lg:col-span-2 space-y-10">
          {/* Overview Highlights */}
          <section className="space-y-4">
            <h2 className="text-xl font-bold tracking-tight text-foreground">
              Tentang Kost Ini
            </h2>
            <p className="text-muted-foreground leading-relaxed">
              {kost.description}
            </p>

            <div className="grid grid-cols-2 sm:grid-cols-3 gap-4 pt-2">
              <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
                <div className="text-muted-foreground text-xs flex items-center gap-1.5">
                  <Maximize2 className="size-3.5 text-primary" />
                  <span>Kapasitas</span>
                </div>
                <div className="font-bold text-sm text-foreground">
                  {kost.totalRooms} Total Kamar
                </div>
              </Card>

              <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
                <div className="text-muted-foreground text-xs flex items-center gap-1.5">
                  <Navigation className="size-3.5 text-primary" />
                  <span>Jarak Kantor</span>
                </div>
                <div className="font-bold text-sm text-foreground">
                  {formatDistance(kost.distanceMeters)}
                </div>
              </Card>

              <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
                <div className="text-muted-foreground text-xs flex items-center gap-1.5">
                  <Zap className="size-3.5 text-amber-500" />
                  <span>Listrik</span>
                </div>
                <div className="font-bold text-sm text-foreground">
                  {kost.electricityIncluded
                    ? "Termasuk Listrik"
                    : "Token Mandiri"}
                </div>
              </Card>
            </div>
          </section>

          <Separator />

          {/* Fasilitas Kost Section */}
          <section className="space-y-4">
            <h2 className="text-xl font-bold tracking-tight text-foreground">
              Fasilitas yang Disediakan
            </h2>
            <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
              {kost.facilities.map((fac) => (
                <div
                  key={fac}
                  className="flex items-center gap-2.5 p-3 rounded-xl border border-border/70 bg-card text-xs font-medium text-foreground"
                >
                  <CheckCircle2 className="size-4 text-emerald-500 shrink-0" />
                  <span>{fac}</span>
                </div>
              ))}
            </div>
          </section>

          <Separator />

          {/* Pilihan Kamar (Rooms Section) */}
          <section id="rooms-section" className="space-y-4 scroll-mt-20">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-xl font-bold tracking-tight text-foreground">
                  Pilihan Kamar
                </h2>
                <p className="text-xs text-muted-foreground mt-0.5">
                  Pilih tipe kamar yang sesuai dengan kebutuhan Anda
                </p>
              </div>
              <Badge variant="outline" className="text-xs">
                {rooms.length} Tipe Kamar
              </Badge>
            </div>

            <div className="space-y-4">
              {rooms.map((room) => (
                <Card
                  key={room.id}
                  className="overflow-hidden border-border/80 shadow-sm"
                >
                  <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 p-4 sm:p-5">
                    {/* Room Thumbnail */}
                    <div className="relative aspect-[4/3] sm:aspect-auto rounded-xl overflow-hidden border bg-muted">
                      <img
                        src={room.image}
                        alt={room.name}
                        className="w-full h-full object-cover"
                      />
                      {!room.isAvailable && (
                        <div className="absolute inset-0 bg-background/80 backdrop-blur-[2px] flex items-center justify-center">
                          <span className="font-bold text-xs text-destructive">
                            Kamar Penuh
                          </span>
                        </div>
                      )}
                    </div>

                    {/* Room Information */}
                    <div className="sm:col-span-2 flex flex-col justify-between space-y-3">
                      <div className="space-y-1.5">
                        <div className="flex items-start justify-between gap-2">
                          <h3 className="font-bold text-base text-foreground">
                            {room.name}
                          </h3>
                          <Badge
                            variant={room.isAvailable ? "default" : "secondary"}
                            className="text-xs"
                          >
                            {room.isAvailable
                              ? `${room.availableCount} Kamar Tersedia`
                              : "Penuh"}
                          </Badge>
                        </div>

                        <div className="flex items-center gap-3 text-xs text-muted-foreground">
                          <span className="flex items-center gap-1">
                            <Maximize2 className="size-3.5" />
                            {room.size}
                          </span>
                          <span>•</span>
                          <span>Tipe {room.type}</span>
                        </div>

                        {/* Room Amenities Badges */}
                        <div className="flex flex-wrap gap-1.5 pt-1">
                          {room.facilities.map((fac) => (
                            <Badge
                              key={fac}
                              variant="outline"
                              className="text-[11px] font-normal"
                            >
                              {fac}
                            </Badge>
                          ))}
                        </div>
                      </div>

                      <div className="flex items-center justify-between pt-2 border-t border-border/60">
                        <div>
                          <div className="text-xs text-muted-foreground">
                            Harga sewa
                          </div>
                          <div className="text-lg font-extrabold text-primary">
                            {formatPrice(room.priceMonthly)}
                            <span className="text-xs font-normal text-muted-foreground">
                              {" "}
                              / bulan
                            </span>
                          </div>
                        </div>

                        <a
                          href={`https://wa.me/${kost.contactWhatsApp}?text=${encodeURIComponent(`Halo, saya tertarik dengan ${room.name} di ${kost.name}. Apakah masih tersedia?`)}`}
                          target="_blank"
                          rel="noopener noreferrer"
                        >
                          <Button
                            size="sm"
                            disabled={!room.isAvailable}
                            className="gap-1.5 font-semibold cursor-pointer"
                          >
                            <MessageCircle className="size-4" />
                            <span>Tanya Kamar</span>
                          </Button>
                        </a>
                      </div>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          </section>

          <Separator />

          {/* Ulasan Penghuni (Reviews Section) */}
          <section id="reviews-section" className="space-y-6 scroll-mt-20">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-xl font-bold tracking-tight text-foreground">
                  Ulasan Penghuni ({reviewSummary.totalReviews})
                </h2>
                <p className="text-xs text-muted-foreground mt-0.5">
                  Testimoni asli dari rekan karyawan Formulatrix yang pernah
                  atau sedang tinggal
                </p>
              </div>
            </div>

            {/* Score Overview Box */}
            <Card className="p-6 bg-muted/30 border-border/80 shadow-none">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-center">
                <div className="text-center md:border-r border-border/70 pr-4">
                  <div className="text-4xl font-extrabold text-foreground">
                    {reviewSummary.averageRating}
                  </div>
                  <div className="flex items-center justify-center text-amber-500 mt-1">
                    {[...Array(5)].map((_, i) => (
                      <Star key={i} className="size-4 fill-amber-500" />
                    ))}
                  </div>
                  <div className="text-xs text-muted-foreground mt-1">
                    Berdasarkan {reviewSummary.totalReviews} ulasan terverifikasi
                  </div>
                </div>

                <div className="md:col-span-2 space-y-3">
                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <Star className="size-3.5 text-amber-500" /> Penilaian
                      Keseluruhan
                    </span>
                    <span className="font-bold text-foreground">
                      {reviewSummary.averageRating} / 5.0
                    </span>
                  </div>

                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <Sparkles className="size-3.5 text-primary" /> Kebersihan
                    </span>
                    <span className="font-bold text-foreground">
                      {reviewSummary.cleanlinessRating} / 5.0
                    </span>
                  </div>

                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <ShieldCheck className="size-3.5 text-emerald-500" />{" "}
                      Keamanan
                    </span>
                    <span className="font-bold text-foreground">
                      {reviewSummary.safetyRating} / 5.0
                    </span>
                  </div>
                </div>
              </div>
            </Card>

            {/* Tulis Ulasan (Write Review) Card */}
            <Card className="p-5 border-primary/30 bg-primary/5 shadow-none space-y-3">
              <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
                <div className="flex items-start gap-3">
                  <div className="size-9 rounded-full bg-primary/10 text-primary flex items-center justify-center shrink-0">
                    <PencilLine className="size-4" />
                  </div>
                  <div className="space-y-0.5">
                    <div className="font-bold text-sm text-foreground">
                      {userReview
                        ? "Ulasan Anda Sudah Terkirim"
                        : "Pernah Tinggal di Kost Ini?"}
                    </div>
                    <p className="text-xs text-muted-foreground leading-relaxed">
                      {userReview
                        ? "Terima kasih sudah membagikan pengalaman Anda. Ulasan Anda membantu rekan Formulatrix memilih hunian yang tepat."
                        : "Bagikan pengalaman Anda dengan memberi Penilaian Keseluruhan, Kebersihan, dan Keamanan untuk membantu rekan Formulatrix memilih hunian."}
                    </p>
                    {!isAuthenticated && (
                      <p className="text-[11px] text-amber-600 font-medium pt-0.5">
                        Anda harus masuk terlebih dahulu untuk menulis ulasan.
                      </p>
                    )}
                  </div>
                </div>

                <Button
                  variant={userReview ? "outline" : "default"}
                  size="sm"
                  onClick={handleOpenReviewDialog}
                  className="gap-1.5 shrink-0 font-semibold cursor-pointer"
                >
                  <Star className="size-4 fill-amber-500 text-amber-500" />
                  <span>{userReview ? "Tulis Ulasan Lagi" : "Tulis Ulasan"}</span>
                </Button>
              </div>
            </Card>

            <KostReviewDialog
              open={isReviewDialogOpen}
              onOpenChange={setIsReviewDialogOpen}
              kostId={kost.id}
              kostName={kost.name}
              onSuccess={(reviewData) => {
                setUserReview({
                  id: `local-review-${Date.now()}`,
                  kostId: kost.id,
                  userName: user?.fullName || "Saya",
                  userRole: user?.roles?.[0]
                    ? `${user.roles[0]} @ Formulatrix`
                    : undefined,
                  rating: reviewData.rating,
                  cleanlinessRating: reviewData.cleanlinessRating ?? 5,
                  safetyRating: reviewData.safetyRating ?? 5,
                  comment: reviewData.comment,
                  createdAt: "Baru saja",
                  images: reviewData.images.map(
                    (img) => img.thumbnailPath || img.imagePath,
                  ),
                });
              }}
            />

            {/* Review Cards List */}
            <div className="space-y-4">
              {reviews.map((rev) => (
                <Card
                  key={rev.id}
                  className="p-5 border-border/70 shadow-none space-y-3"
                >
                  <div className="flex items-start justify-between gap-3">
                    <div className="flex items-center gap-3">
                      <div className="size-9 rounded-full bg-primary/10 text-primary font-bold text-sm flex items-center justify-center">
                        {rev.userName.charAt(0)}
                      </div>
                      <div>
                        <div className="font-bold text-sm text-foreground">
                          {rev.userName}
                        </div>
                        {rev.userRole && (
                          <div className="text-xs text-muted-foreground">
                            {rev.userRole}
                          </div>
                        )}
                      </div>
                    </div>

                    <div className="flex items-center gap-1 text-amber-500">
                      {[...Array(rev.rating)].map((_, i) => (
                        <Star key={i} className="size-3.5 fill-amber-500" />
                      ))}
                    </div>
                  </div>

                  {rev.comment && (
                    <p className="text-xs sm:text-sm text-muted-foreground leading-relaxed">
                      "{rev.comment}"
                    </p>
                  )}

                  {/* Sub-ratings: Keseluruhan, Kebersihan & Keamanan */}
                  <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-[11px] text-muted-foreground bg-muted/40 rounded-md px-2.5 py-1.5 border border-border/60">
                    <span className="flex items-center gap-1">
                      <Star className="size-3 text-amber-500 fill-amber-500" />
                      <span>Penilaian Keseluruhan:</span>
                      <span className="font-semibold text-foreground">
                        {rev.rating}/5
                      </span>
                    </span>
                    <span className="flex items-center gap-1">
                      <Sparkles className="size-3 text-primary" />
                      <span>Kebersihan:</span>
                      <span className="font-semibold text-foreground">
                        {rev.cleanlinessRating}/5
                      </span>
                    </span>
                    <span className="flex items-center gap-1">
                      <ShieldCheck className="size-3 text-emerald-500" />
                      <span>Keamanan:</span>
                      <span className="font-semibold text-foreground">
                        {rev.safetyRating}/5
                      </span>
                    </span>
                  </div>

                  {rev.images && rev.images.length > 0 && (
                    <div className="flex gap-2 pt-1">
                      {rev.images.map((img, idx) => (
                        <img
                          key={idx}
                          src={img}
                          alt="Foto ulasan"
                          className="size-16 rounded-lg object-cover border"
                        />
                      ))}
                    </div>
                  )}

                  <div className="text-[11px] text-muted-foreground/80 pt-1">
                    Diulas pada {rev.createdAt}
                  </div>
                </Card>
              ))}
            </div>
          </section>
        </div>

        {/* RIGHT COLUMN: Sticky Contact & Reservation Card */}
        <div className="lg:col-span-1">
          <div className="sticky top-20">
            <Card className="p-6 border-border/80 shadow-md space-y-5 bg-card">
              <div>
                <div className="text-xs text-muted-foreground">
                  Harga mulai dari
                </div>
                <div className="text-2xl font-extrabold text-foreground tracking-tight">
                  {formatPrice(kost.basePriceMonthly ?? 0)}
                  <span className="text-xs font-normal text-muted-foreground">
                    {" "}
                    / bulan
                  </span>
                </div>
                <div className="text-xs text-emerald-600 font-semibold mt-1">
                  ✓ {kost.availableRooms} Kamar Masih Tersedia
                </div>
              </div>

              <Separator />

              {/* Fast Booking / WhatsApp Actions */}
              <div className="space-y-2.5">
                <a
                  href={`https://wa.me/${kost.contactWhatsApp}?text=${encodeURIComponent(`Halo, saya melihat kost ${kost.name} di KostFinder dan ingin menanyakan ketersediaan kamar.`)}`}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="w-full block"
                >
                  <Button className="w-full gap-2 font-bold cursor-pointer h-10 shadow-sm">
                    <MessageCircle className="size-4" />
                    <span>Hubungi via WhatsApp</span>
                  </Button>
                </a>

                <a
                  href={`tel:${kost.contactWhatsApp}`}
                  className="w-full block"
                >
                  <Button
                    variant="outline"
                    className="w-full gap-2 font-semibold cursor-pointer h-10"
                  >
                    <Phone className="size-4" />
                    <span>Telepon Pemilik</span>
                  </Button>
                </a>
              </div>

              <Separator />

              {/* Quick Policy Notes */}
              <div className="space-y-2 text-xs text-muted-foreground">
                <div className="flex items-center gap-2">
                  <Check className="size-4 text-emerald-500 shrink-0" />
                  <span>Akses gerbang bebas 24 jam</span>
                </div>
                <div className="flex items-center gap-2">
                  <Check className="size-4 text-emerald-500 shrink-0" />
                  <span>Tidak ada biaya admin tambahan</span>
                </div>
                <div className="flex items-center gap-2">
                  <Check className="size-4 text-emerald-500 shrink-0" />
                  <span>Dekat rute shuttle / jalan kaki ke kantor</span>
                </div>
              </div>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}
