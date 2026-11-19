import { Reveal } from "@/components/animation";
import { MOCK_KOSTS } from "@/components/kosts";
import {
  commonMessages,
  homeMessages,
  homeValueMessages,
} from "@/i18n/messages";
import { getImageUrl } from "@/lib/image";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { createFileRoute, Link } from "@tanstack/react-router";
import {
  Compass,
  Mail,
  MapPin,
  MessageCircle,
  Play,
  ShieldCheck,
} from "lucide-react";
import { useMemo } from "react";
import { useIntl } from "react-intl";

export const Route = createFileRoute("/_public/")({
  component: HomePage,
});

// Manual SVG Doodles and Geometric Artworks inspired by Bento Hero Layout
function IsometricKostBuilding({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 160 135"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.4"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="kost-roof-hatch"
          width="7"
          height="7"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="7"
            stroke="currentColor"
            strokeWidth="2.2"
          />
        </pattern>
        <pattern
          id="kost-wall-hatch"
          width="6"
          height="6"
          patternTransform="rotate(-45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="6"
            stroke="currentColor"
            strokeWidth="1.8"
            opacity="0.7"
          />
        </pattern>
      </defs>

      {/* Ground Base Slab */}
      <polygon
        points="80,126 138,94 80,62 22,94"
        fill="currentColor"
        fillOpacity="0.04"
      />
      <polygon
        points="22,94 80,126 80,132 22,100"
        fill="currentColor"
        fillOpacity="0.08"
      />
      <polygon
        points="80,126 138,94 138,100 80,132"
        fill="currentColor"
        fillOpacity="0.12"
      />
      <path d="M 22 94 L 80 126 L 138 94" />
      <path d="M 22 100 L 80 132 L 138 100" />
      <path d="M 22 94 L 22 100" />
      <path d="M 80 126 L 80 132" />
      <path d="M 138 94 L 138 100" />

      {/* Main Building Body */}
      {/* Left Wall */}
      <polygon
        points="38,84 80,108 80,50 38,26"
        fill="currentColor"
        fillOpacity="0.03"
      />
      {/* Right Wall with Hatching */}
      <polygon
        points="80,108 122,84 122,26 80,50"
        fill="url(#kost-wall-hatch)"
        fillOpacity="0.4"
      />
      {/* Roof Top Face */}
      <polygon
        points="80,50 122,26 80,2 38,26"
        fill="url(#kost-roof-hatch)"
        fillOpacity="0.85"
      />
      <path d="M 38 26 L 80 50 L 122 26 L 80 2 Z" />
      <path d="M 38 26 L 38 84 L 80 108 L 122 84 L 122 26" />
      <path d="M 80 50 L 80 108" />

      {/* Left Facade Details: Entrance Door & Windows */}
      {/* Entrance Door */}
      <polygon
        points="48,78 62,86 62,98 48,90"
        fill="currentColor"
        fillOpacity="0.2"
      />
      <path d="M 48 78 L 62 86 L 62 98 L 48 90 Z" />
      <line x1="55" y1="82" x2="55" y2="94" strokeWidth="1.5" />
      <circle cx="59" cy="91" r="1" fill="currentColor" />

      {/* 2nd Floor Window Left */}
      <polygon
        points="48,46 62,54 62,64 48,56"
        fill="currentColor"
        fillOpacity="0.1"
      />
      <path d="M 48 46 L 62 54 L 62 64 L 48 56 Z" />
      <line x1="55" y1="50" x2="55" y2="60" strokeWidth="1.5" />
      <line x1="48" y1="51" x2="62" y2="59" strokeWidth="1.5" />

      {/* Right Facade Details: Windows */}
      <polygon
        points="88,64 102,56 102,66 88,74"
        fill="currentColor"
        fillOpacity="0.15"
      />
      <path d="M 88 64 L 102 56 L 102 66 L 88 74 Z" />
      <line x1="95" y1="60" x2="95" y2="70" strokeWidth="1.5" />

      <polygon
        points="106,54 116,48 116,58 106,64"
        fill="currentColor"
        fillOpacity="0.15"
      />
      <path d="M 106 54 L 116 48 L 116 58 L 106 64 Z" />

      {/* Roof Terrace Unit / AC Outdoor Unit */}
      <polygon
        points="72,24 88,15 88,23 72,32"
        fill="currentColor"
        fillOpacity="0.3"
      />
      <polygon
        points="72,24 88,15 80,10 64,19"
        fill="currentColor"
        fillOpacity="0.1"
      />
      <path d="M 64 19 L 80 10 L 88 15 L 72 24 Z" />
      <path d="M 64 19 L 64 27 L 72 32 L 88 23 L 88 15" />
      <path d="M 72 24 L 72 32" />

      {/* Mini "KOST" Flag on roof */}
      <path d="M 50 19 L 50 8" strokeWidth="2" />
      <polygon points="50,8 60,11 50,14" fill="currentColor" />
    </svg>
  );
}

function IsometricRoom({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 130 115"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.4"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="room-bed-hatch"
          width="5"
          height="5"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="5"
            stroke="currentColor"
            strokeWidth="1.8"
          />
        </pattern>
      </defs>

      {/* Room Corner Cutaway Walls */}
      {/* Left Wall */}
      <polygon
        points="18,28 65,55 65,105 18,78"
        fill="currentColor"
        fillOpacity="0.04"
      />
      {/* Right Wall */}
      <polygon
        points="65,55 112,28 112,78 65,105"
        fill="currentColor"
        fillOpacity="0.08"
      />
      {/* Floor */}
      <polygon
        points="65,55 112,78 65,105 18,78"
        fill="currentColor"
        fillOpacity="0.02"
      />

      <path d="M 18 28 L 65 55 L 112 28" />
      <path d="M 65 55 L 65 105" />
      <path d="M 18 28 L 18 78 L 65 105 L 112 78 L 112 28" />

      {/* Window on Left Wall */}
      <polygon
        points="28,42 50,55 50,71 28,58"
        fill="currentColor"
        fillOpacity="0.1"
      />
      <path d="M 28 42 L 50 55 L 50 71 L 28 58 Z" />
      <line x1="39" y1="48" x2="39" y2="64" strokeWidth="1.5" />
      <line x1="28" y1="50" x2="50" y2="63" strokeWidth="1.5" />

      {/* Isometric Bed on Right Floor */}
      {/* Headboard */}
      <polygon
        points="86,48 104,38 104,62 86,72"
        fill="currentColor"
        fillOpacity="0.2"
      />
      <path d="M 86 48 L 104 38 L 104 62 L 86 72 Z" />

      {/* Mattress Top */}
      <polygon
        points="66,73 88,60 102,68 80,81"
        fill="url(#room-bed-hatch)"
        fillOpacity="0.75"
      />
      {/* Mattress Sides */}
      <polygon
        points="66,73 80,81 80,89 66,81"
        fill="currentColor"
        fillOpacity="0.1"
      />
      <polygon
        points="80,81 102,68 102,76 80,89"
        fill="currentColor"
        fillOpacity="0.15"
      />
      <path d="M 66 73 L 88 60 L 102 68 L 80 81 Z" />
      <path d="M 66 73 L 66 81 L 80 89 L 102 76 L 102 68" />
      <path d="M 80 81 L 80 89" />

      {/* Pillow */}
      <polygon
        points="82,63 94,56 99,59 87,66"
        fill="currentColor"
        fillOpacity="0.2"
      />
      <path d="M 82 63 L 94 56 L 99 59 L 87 66 Z" />

      {/* Small Desk on Left */}
      <polygon
        points="32,71 44,64 54,70 42,77"
        fill="currentColor"
        fillOpacity="0.15"
      />
      <path d="M 32 71 L 44 64 L 54 70 L 42 77 Z" />
      <line x1="32" y1="71" x2="32" y2="82" strokeWidth="1.8" />
      <line x1="42" y1="77" x2="42" y2="88" strokeWidth="1.8" />
      <line x1="54" y1="70" x2="54" y2="81" strokeWidth="1.8" />
    </svg>
  );
}

function IsometricLocationRadar({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 100 85"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.3"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      {/* Outer Isometric Radar Ring */}
      <ellipse
        cx="50"
        cy="56"
        rx="36"
        ry="18"
        opacity="0.3"
        strokeDasharray="3 3"
      />
      {/* Inner Radar Ring */}
      <ellipse cx="50" cy="56" rx="22" ry="11" opacity="0.6" />
      {/* Ground Pin Target Point */}
      <ellipse
        cx="50"
        cy="56"
        rx="6"
        ry="3"
        fill="currentColor"
        fillOpacity="0.2"
      />

      {/* Isometric Map Pin */}
      <path d="M 50 56 L 50 30" strokeWidth="2.5" />
      <path
        d="M 50 12 C 43 12 38 17 38 24 C 38 32 50 42 50 42 C 50 42 62 32 62 24 C 62 17 57 12 50 12 Z"
        fill="currentColor"
        fillOpacity="0.1"
      />
      <circle cx="50" cy="24" r="3.5" fill="currentColor" />
    </svg>
  );
}

function IsometricKeyAccess({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 100 85"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.3"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="shield-hatch"
          width="5"
          height="5"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="5"
            stroke="currentColor"
            strokeWidth="1.8"
          />
        </pattern>
      </defs>

      {/* Isometric Shield Plate */}
      <polygon
        points="50,14 76,28 76,50 50,70 24,50 24,28"
        fill="currentColor"
        fillOpacity="0.05"
      />
      <polygon
        points="50,14 76,28 76,50 50,70"
        fill="url(#shield-hatch)"
        fillOpacity="0.4"
      />
      <path d="M 50 14 L 76 28 L 76 50 L 50 70 L 24 50 L 24 28 Z" />
      <path d="M 50 14 L 50 70" strokeDasharray="2 2" opacity="0.6" />

      {/* Verified Checkmark in Isometric perspective */}
      <path
        d="M 37 40 L 46 49 L 63 32"
        strokeWidth="3.2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function IsometricMail({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 155 130"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="mail-back-flap-hatch"
          width="6"
          height="6"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="6"
            stroke="currentColor"
            strokeWidth="1.6"
          />
        </pattern>
        <pattern
          id="mail-side-hatch"
          width="5"
          height="5"
          patternTransform="rotate(-45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="5"
            stroke="currentColor"
            strokeWidth="1.6"
          />
        </pattern>
      </defs>

      {/* 1. Open Back Flap (Triangular flap opening backwards/up) */}
      <polygon
        points="26,62 56,16 116,20"
        fill="url(#mail-back-flap-hatch)"
        fillOpacity="0.4"
        stroke="currentColor"
        strokeWidth="2.2"
      />

      {/* 2. Interior Pocket Cavity (Deep solid dark fill inside) */}
      <polygon
        points="26,62 116,20 128,72 38,114"
        fill="currentColor"
        fillOpacity="0.18"
      />

      {/* 3. Paper Letter Sheet (Solid card surface with readable text lines) */}
      <polygon
        points="44,38 108,10 108,70 44,98"
        className="fill-card"
        stroke="currentColor"
        strokeWidth="2.2"
      />
      {/* 3 Text Lines on Sheet (parallel to isometric angle) */}
      <line
        x1="54"
        y1="45"
        x2="98"
        y2="25"
        stroke="currentColor"
        strokeWidth="3.2"
        strokeLinecap="round"
        opacity="0.8"
      />
      <line
        x1="54"
        y1="55"
        x2="90"
        y2="39"
        stroke="currentColor"
        strokeWidth="3.2"
        strokeLinecap="round"
        opacity="0.8"
      />
      <line
        x1="54"
        y1="65"
        x2="78"
        y2="54"
        stroke="currentColor"
        strokeWidth="3.2"
        strokeLinecap="round"
        opacity="0.8"
      />

      {/* 4. Left 3D Thickness (Depth extrusion) */}
      <polygon
        points="26,62 38,68 38,114 26,108"
        fill="url(#mail-side-hatch)"
        fillOpacity="0.7"
        stroke="currentColor"
        strokeWidth="2.2"
      />

      {/* 5. Front Pocket Base (Opaque card: completely covers bottom of paper sheet) */}
      <polygon
        points="38,68 83,88 128,26 128,72 38,114"
        className="fill-card"
        stroke="currentColor"
        strokeWidth="2.2"
      />

      {/* 6. Realistic Envelope Crease Facets */}
      {/* Left side triangle fold */}
      <polygon
        points="38,68 83,88 38,114"
        fill="currentColor"
        fillOpacity="0.04"
        stroke="currentColor"
        strokeWidth="1.8"
      />
      {/* Right side triangle fold */}
      <polygon
        points="128,26 83,88 128,72"
        fill="currentColor"
        fillOpacity="0.08"
        stroke="currentColor"
        strokeWidth="1.8"
      />
      {/* Bottom pocket V flap */}
      <polygon
        points="38,114 83,88 128,72"
        fill="currentColor"
        fillOpacity="0.14"
        stroke="currentColor"
        strokeWidth="2.2"
      />
    </svg>
  );
}

function DoodleArrow({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 100 80"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 12 68 C 18 28, 48 12, 86 24" />
      <path d="M 72 16 L 88 24 L 79 38" />
    </svg>
  );
}

function DoodleSpring({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 80 80"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
    >
      <path d="M 22 18 C 42 8, 56 34, 32 38 C 14 42, 18 64, 44 58 C 66 52, 60 76, 42 74" />
    </svg>
  );
}

function DoodleStepArrow({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 60 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 6 15 C 20 6, 38 6, 52 13" />
      <path d="M 43 7 L 53 14 L 45 20" />
    </svg>
  );
}

function DoodleStepArrowBottom({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 60 26"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 6 8 C 18 20, 36 22, 50 14" />
      <path d="M 40 19 L 52 13 L 45 5" />
    </svg>
  );
}

function IsometricMapBoard({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 140 140"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="map-board-hatch"
          width="8"
          height="8"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="8"
            stroke="currentColor"
            strokeWidth="2.5"
          />
        </pattern>
      </defs>
      {/* Isometric plane base */}
      <polygon
        points="70,22 125,54 70,86 15,54"
        fill="currentColor"
        fillOpacity="0.04"
      />
      {/* Front faces / slab depth */}
      <polygon
        points="15,54 70,86 70,98 15,66"
        fill="currentColor"
        fillOpacity="0.08"
      />
      <polygon
        points="70,86 125,54 125,66 70,98"
        fill="url(#map-board-hatch)"
        fillOpacity="0.9"
      />
      <path d="M 15 54 L 70 86 L 125 54" />
      <path d="M 15 66 L 70 98 L 125 66" />
      <path d="M 15 54 L 15 66" />
      <path d="M 70 86 L 70 98" />
      <path d="M 125 54 L 125 66" />
      {/* Grid lines on isometric plane */}
      <line
        x1="42"
        y1="38"
        x2="97"
        y2="70"
        strokeDasharray="3 3"
        opacity="0.4"
      />
      <line
        x1="97"
        y1="38"
        x2="42"
        y2="70"
        strokeDasharray="3 3"
        opacity="0.4"
      />
      {/* Stylized Route path */}
      <path d="M 38 62 Q 60 50 70 56 T 102 44" strokeWidth="3" />
      {/* Formulatrix Flag Marker at Center */}
      <circle cx="70" cy="56" r="3.5" fill="currentColor" />
      <path d="M 70 56 L 70 30" strokeWidth="2.5" />
      <polygon points="70,30 88,25 70,20" fill="currentColor" />
      {/* Surrounding Pin dots */}
      <circle cx="42" cy="50" r="3" fill="currentColor" />
      <circle cx="102" cy="44" r="3" fill="currentColor" />
      <circle cx="85" cy="72" r="3" fill="currentColor" />
    </svg>
  );
}

function HomePage() {
  const intl = useIntl();

  const featuredKosts = useMemo(() => {
    return MOCK_KOSTS.filter((k) => k.availableRooms > 0).slice(0, 3);
  }, []);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const applicationSubject = intl.formatMessage(homeMessages.emailSubject);
  const applicationBody = intl.formatMessage(homeMessages.emailBody);
  const applicationMailto = `mailto:hrd-salatiga@formulatrix.com?subject=${encodeURIComponent(
    applicationSubject
  )}&body=${encodeURIComponent(applicationBody)}`;

  return (
    <div className="flex flex-col gap-16 md:gap-24 lg:gap-32 pb-24 md:pb-32">
      {/* Hero Section: Split Bento Collage matching Hero 171 style */}
      <section className="relative overflow-hidden border-b bg-background py-12 md:py-20">
        <div className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">
            {/* Left Column: Heading, Subtitle, CTA & Social Proof */}
            <div className="lg:col-span-6 xl:col-span-6 flex flex-col justify-center">
              <Reveal>
                <h1 className="text-4xl font-extrabold tracking-tight sm:text-5xl lg:text-6xl text-foreground leading-[1.12]">
                  {intl.formatMessage(homeMessages.heroTitle)}
                </h1>
              </Reveal>

              <Reveal delay={100}>
                <p className="mt-5 text-base sm:text-lg text-muted-foreground leading-relaxed max-w-xl">
                  {intl.formatMessage(homeMessages.heroSubtitle)}
                </p>
              </Reveal>

              {/* Action Buttons */}
              <Reveal delay={200}>
                <div className="mt-8 flex flex-wrap items-center gap-3">
                  <Button size="lg" render={<Link to="/kosts" />}>
                    {intl.formatMessage(homeMessages.startSearch)}
                  </Button>
                  <Button
                    variant="outline"
                    size="lg"
                    onClick={() => {
                      document
                        .getElementById("alur-pendaftaran-kost")
                        ?.scrollIntoView({ behavior: "smooth" });
                    }}
                  >
                    {intl.formatMessage(homeMessages.registerKost)}
                  </Button>
                </div>
              </Reveal>

              {/* Bottom Social Proof & Quick Info */}
              <Reveal delay={300}>
                <div className="mt-12 flex flex-wrap items-center gap-6 pt-6 border-t border-border/60">
                {/* Direct & Verified Trust Badge */}
                <div className="flex items-center gap-3">
                  <div className="flex size-10 shrink-0 items-center justify-center rounded-full border bg-muted/60 text-foreground shadow-2xs">
                    <ShieldCheck className="size-5 text-primary" />
                  </div>
                  <div className="text-xs">
                    <div className="font-semibold text-foreground">
                      {intl.formatMessage(homeMessages.noMiddleman)}
                    </div>
                    <div className="text-muted-foreground">
                      {intl.formatMessage(homeMessages.contactOwner)}
                    </div>
                  </div>
                </div>

                <div className="hidden sm:block h-9 w-px bg-border/80" />

                {/* Office Guide info button */}
                <div className="flex items-center gap-3">
                  <button
                    type="button"
                    onClick={() => {
                      document
                        .getElementById("kost-pilihan")
                        ?.scrollIntoView({ behavior: "smooth" });
                    }}
                    className="flex size-10 shrink-0 items-center justify-center rounded-full border bg-muted/60 text-foreground shadow-2xs hover:bg-muted transition-colors cursor-pointer"
                    title={intl.formatMessage(homeMessages.viewFeatured)}
                  >
                    <Play className="size-4 fill-foreground translate-x-0.5" />
                  </button>
                  <div className="text-xs">
                    <div className="font-semibold text-foreground">
                      {intl.formatMessage(homeMessages.multiOffice)}
                    </div>
                    <div className="text-muted-foreground">
                      {intl.formatMessage(commonMessages.cities)}
                    </div>
                  </div>
                </div>
              </div>
              </Reveal>
            </div>

            {/* Right Column: Bento Collage Grid */}
            <div className="lg:col-span-6 xl:col-span-6 relative">
              {/* Hand-drawn Arrow Doodle pointing to the top card */}
              <DoodleArrow className="absolute -left-12 top-4 w-16 h-14 text-muted-foreground/60 pointer-events-none hidden xl:block -rotate-12" />

              {/* Bento Grid */}
              <div className="grid grid-cols-2 gap-3.5 sm:gap-4">
                {/* 1. Top Card: Horizontal with Isometric Kost Building */}
                <Reveal className="col-span-2" delay={100}>
                  <div className="rounded-3xl border bg-muted/30 p-6 flex items-center justify-center min-h-[160px] sm:min-h-[185px] relative overflow-hidden group hover:border-foreground/20 transition-all">
                    <IsometricKostBuilding className="w-36 sm:w-44 h-auto text-foreground transition-transform duration-500 group-hover:scale-105" />
                  </div>
                </Reveal>

                {/* 2. Middle-Left: 99% Stat Card with Signal Bars */}
                <Reveal delay={200}>
                  <div className="rounded-3xl border bg-muted/30 p-5 sm:p-6 flex flex-col justify-between min-h-[170px] sm:min-h-[195px] group hover:border-foreground/20 transition-all">
                    <div className="flex items-start justify-between">
                      <span className="text-3xl sm:text-4xl font-extrabold tracking-tight text-foreground">
                        99%
                      </span>
                      <div className="flex items-end gap-1 h-6">
                        <div className="w-1.5 h-2 rounded-xs bg-foreground" />
                        <div className="w-1.5 h-3.5 rounded-xs bg-foreground" />
                        <div className="w-1.5 h-5 rounded-xs bg-foreground" />
                        <div className="w-1.5 h-6 rounded-xs bg-foreground" />
                      </div>
                    </div>
                    <p className="text-xs sm:text-sm text-muted-foreground leading-relaxed mt-4">
                      {intl.formatMessage(homeMessages.verifiedData)}
                    </p>
                  </div>
                </Reveal>

                {/* 3. Middle-Right: Isometric Kost Room Interior */}
                <Reveal delay={300}>
                  <div className="rounded-3xl border bg-muted/30 p-5 flex items-center justify-center min-h-[170px] sm:min-h-[195px] group hover:border-foreground/20 transition-all">
                    <IsometricRoom className="w-28 sm:w-32 h-auto text-foreground transition-transform duration-500 group-hover:scale-105" />
                  </div>
                </Reveal>

                {/* 4. Bottom-Left: Isometric Location Radar */}
                <Reveal delay={400}>
                  <div className="rounded-3xl border bg-muted/30 p-5 flex items-center justify-center min-h-[105px] group hover:border-foreground/20 transition-all">
                    <IsometricLocationRadar className="w-20 sm:w-24 h-auto text-foreground transition-transform duration-500 group-hover:scale-105" />
                  </div>
                </Reveal>

                {/* 5. Bottom-Right: Isometric Verified Shield */}
                <Reveal delay={500}>
                  <div className="rounded-3xl border bg-muted/30 p-5 flex items-center justify-center min-h-[105px] group hover:border-foreground/20 transition-all">
                    <IsometricKeyAccess className="w-20 sm:w-24 h-auto text-foreground transition-transform duration-500 group-hover:scale-105" />
                  </div>
                </Reveal>
              </div>

              {/* Hand-drawn Spring Squiggle Doodle */}
              <DoodleSpring className="absolute -bottom-6 -right-6 w-16 h-16 text-muted-foreground/50 pointer-events-none hidden sm:block rotate-12" />
            </div>
          </div>
        </div>
      </section>

      {/* Featured Kosts Section */}
      <section
        id="kost-pilihan"
        className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-10 md:gap-14 scroll-mt-20"
      >
        {/* Section Header */}
        <Reveal>
          <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
            <div className="space-y-1">
              <h2 className="text-2xl sm:text-3xl font-bold tracking-tight text-foreground">
                {intl.formatMessage(homeMessages.featuredTitle)}
              </h2>
              <p className="text-sm sm:text-base text-muted-foreground">
                {intl.formatMessage(homeMessages.featuredSubtitle)}
              </p>
            </div>

            <Button
              variant="outline"
              size="default"
              render={<Link to="/kosts" />}
              className="shrink-0 self-start sm:self-auto gap-2"
            >
              <Compass className="size-4" />
              <span>
                {intl.formatMessage(homeMessages.viewAllOnMap)}
              </span>
            </Button>
          </div>
        </Reveal>

        {/* 3 Featured Cards using standard shadcn Card */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-stretch">

          {featuredKosts.map((kost, index) => (
            <Reveal key={kost.id} delay={index * 120} className="h-full">
              <Card className="pt-0 flex flex-col h-full justify-between overflow-hidden">
                <img
                  src={getImageUrl(kost.primaryImage)}
                  alt={kost.name}
                  className="aspect-[16/9] w-full object-cover bg-muted"
                  loading="lazy"
                />

                <CardHeader className="space-y-2">
                  <div className="flex items-center justify-between gap-2">
                    <Badge variant="outline" className="shrink-0 font-medium">
                      {kost.type === "Male"
                        ? intl.formatMessage(homeMessages.kostTypeMale)
                        : kost.type === "Female"
                          ? intl.formatMessage(homeMessages.kostTypeFemale)
                          : intl.formatMessage(homeMessages.kostTypeMixed)}
                    </Badge>
                    <span className="flex items-center gap-1 text-xs font-medium text-muted-foreground shrink-0">
                      <MapPin className="size-3 text-primary shrink-0" />
                      {intl.formatMessage(homeValueMessages.distanceToOffice, {
                        distance: kost.distanceMeters,
                      })}
                    </span>
                  </div>

                  <div>
                    <CardTitle className="text-base font-bold leading-snug line-clamp-1">
                      {kost.name}
                    </CardTitle>
                    <CardDescription className="text-xs text-muted-foreground line-clamp-1 mt-0.5">
                      {kost.address}
                    </CardDescription>
                  </div>
                </CardHeader>

                <CardContent className="flex-1 space-y-2">
                  <div className="flex flex-wrap gap-1.5">
                    {kost.facilities.slice(0, 3).map((f) => (
                      <Badge
                        key={f}
                        variant="secondary"
                        className="text-xs font-normal"
                      >
                        {f}
                      </Badge>
                    ))}
                  </div>
                </CardContent>

                <CardFooter className="flex items-center justify-between mt-auto">
                  <div>
                    <div className="text-base font-bold leading-tight">
                      {formatPrice(kost.basePriceMonthly)}
                    </div>
                    <div className="text-xs text-muted-foreground mt-0.5">
                      {intl.formatMessage(homeValueMessages.roomsAvailable, {
                        count: kost.availableRooms,
                      })}
                    </div>
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => {
                      const msg = encodeURIComponent(
                        intl.formatMessage(homeValueMessages.whatsappInquiry, {
                          kostName: kost.name,
                        })
                      );
                      window.open(
                        `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                        "_blank",
                      );
                    }}
                  >
                    <MessageCircle className="size-4" />
                    {intl.formatMessage(homeMessages.contact)}
                  </Button>
                </CardFooter>
              </Card>
            </Reveal>
          ))}
        </div>

        {/* Bento Explorer Card with Isometric Map Graphic matching Hero */}
        <Reveal>
          <div className="relative overflow-hidden rounded-3xl border bg-card p-6 sm:p-8 md:p-10 shadow-xs">
          {/* Subtle SVG Grid Background */}
          <div
            aria-hidden="true"
            className="pointer-events-none absolute inset-0 -z-10 overflow-hidden"
          >
            <svg
              className="absolute inset-0 h-full w-full stroke-foreground/[0.04] [mask-image:radial-gradient(ellipse_70%_70%_at_80%_40%,#000_60%,transparent_100%)]"
              aria-hidden="true"
            >
              <defs>
                <pattern
                  id="explorer-grid"
                  width="36"
                  height="36"
                  patternUnits="userSpaceOnUse"
                  x="50%"
                  y="-1"
                >
                  <path d="M.5 36V.5H36" fill="none" />
                </pattern>
              </defs>
              <rect
                width="100%"
                height="100%"
                strokeWidth="0"
                fill="url(#explorer-grid)"
              />
            </svg>
            <div className="absolute -bottom-24 -left-24 w-80 h-80 rounded-full bg-primary/10 blur-3xl animate-pulse-slow motion-reduce:animate-none" />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-12 gap-8 items-center">
            {/* Left Content */}
            <Reveal className="lg:col-span-8">
              <div className="space-y-5">
                <div className="space-y-2">
                  <h3 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
                    {intl.formatMessage(homeMessages.explorerTitle)}
                  </h3>
                  <p className="text-sm sm:text-base text-muted-foreground leading-relaxed max-w-2xl">
                    {intl.formatMessage(homeMessages.explorerDescription)}
                  </p>
                </div>

                <div className="pt-2">
                  <Button render={<Link to="/kosts" />} className="gap-2">
                    <MapPin className="size-4" />
                    <span>
                      {intl.formatMessage(homeMessages.explorerOpen)}
                    </span>
                  </Button>
                </div>
              </div>
            </Reveal>

            {/* Right Graphic: Isometric Map Board in Bento Card */}
            <div className="lg:col-span-4 flex justify-center relative">
              <DoodleArrow className="absolute -left-6 -top-6 w-14 h-12 text-muted-foreground/60 pointer-events-none hidden xl:block -rotate-12" />

              <Reveal
                className="w-full max-w-[280px]"
                direction="right"
                delay={150}
              >
                <div className="w-full rounded-3xl border bg-muted/30 p-6 flex flex-col items-center justify-center text-center relative group hover:border-foreground/20 transition-all">
                  <IsometricMapBoard className="size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
                  <div className="mt-4 space-y-1">
                    <div className="text-xs font-semibold text-foreground">
                      {intl.formatMessage(homeMessages.officePoints)}
                    </div>
                    <div className="text-[11px] text-muted-foreground">
                      {intl.formatMessage(commonMessages.cities)}
                    </div>
                  </div>
                </div>
              </Reveal>
            </div>
          </div>
        </div>
        </Reveal>
      </section>

      {/* Pendaftaran Kost Baru Section */}
      <section
        id="alur-pendaftaran-kost"
        className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 scroll-mt-24 space-y-10 md:space-y-14"
      >
        {/* Centered Section Header */}
        <Reveal>
          <div className="text-center max-w-2xl mx-auto space-y-2">
            <h2 className="text-2xl sm:text-3xl font-bold tracking-tight text-foreground">
              {intl.formatMessage(homeMessages.registrationTitle)}
            </h2>
            <p className="text-sm sm:text-base text-muted-foreground leading-relaxed">
              {intl.formatMessage(homeMessages.registrationDescription)}
            </p>
          </div>
        </Reveal>

        {/* 2-Column Layout: Graphic on Left, Workflow Steps on Right */}
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-12 items-center">
          {/* Left Column: Decorative Visual / Image */}
          <div className="lg:col-span-4 flex justify-center relative">
            <Reveal direction="left" className="w-full max-w-[280px]">
              <div className="w-full rounded-3xl border bg-muted/30 p-6 flex flex-col items-center justify-center text-center relative group hover:border-foreground/20 transition-all">
                <IsometricMail className="size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
                <div className="mt-4 space-y-1">
                  <div className="text-xs font-semibold text-foreground">
                    hrd-salatiga@formulatrix.com
                  </div>
                  <div className="text-[11px] text-muted-foreground">
                    {intl.formatMessage(homeMessages.officialVerification)}
                  </div>
                </div>
              </div>
            </Reveal>

            {/* Hand-drawn arrow doodle pointing from image towards the steps on the right */}
            <DoodleArrow className="absolute -right-6 top-8 w-14 h-12 text-muted-foreground/60 pointer-events-none hidden xl:block scale-x-[-1] rotate-12" />
          </div>

          {/* Right Column: 3-Step Workflow & Action Buttons */}
          <div className="lg:col-span-8 space-y-6">
            {/* 3-Step Workflow */}
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <Reveal>
                <div className="relative h-full rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                  <span className="text-xs font-bold text-muted-foreground">
                    01
                  </span>
                  <div className="font-semibold text-xs text-foreground">
                    {intl.formatMessage(homeMessages.step1Title)}
                  </div>
                  <p className="text-[11px] text-muted-foreground leading-relaxed">
                    {intl.formatMessage(homeMessages.step1Description)}
                  </p>
                  {/* Vector Arrow 1 -> 2 */}
                  <DoodleStepArrow className="absolute -right-4.5 top-4 z-20 w-7 h-4 text-muted-foreground/60 hidden sm:block pointer-events-none translate-x-1/2" />
                </div>
              </Reveal>

              <Reveal delay={100}>
                <div className="relative h-full rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                  <span className="text-xs font-bold text-muted-foreground">
                    02
                  </span>
                  <div className="font-semibold text-xs text-foreground">
                    {intl.formatMessage(homeMessages.step2Title)}
                  </div>
                  <p className="text-[11px] text-muted-foreground leading-relaxed">
                    {intl.formatMessage(homeMessages.step2Description)}
                  </p>
                  {/* Vector Arrow 2 -> 3 (Bottom Arc) */}
                  <DoodleStepArrowBottom className="absolute -right-4.5 bottom-4 z-20 w-8 h-4 text-muted-foreground/60 hidden sm:block pointer-events-none translate-x-1/2 rotate-3" />
                </div>
              </Reveal>

              <Reveal delay={200}>
                <div className="relative h-full rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                  <span className="text-xs font-bold text-muted-foreground">
                    03
                  </span>
                  <div className="font-semibold text-xs text-foreground">
                    {intl.formatMessage(homeMessages.step3Title)}
                  </div>
                  <p className="text-[11px] text-muted-foreground leading-relaxed">
                    {intl.formatMessage(homeMessages.step3Description)}
                  </p>
                </div>
              </Reveal>
            </div>

            {/* Action Buttons */}
            <Reveal delay={300}>
              <div className="flex flex-wrap items-center gap-3 pt-2">
                <Button
                  size="lg"
                  render={<a href={applicationMailto} />}
                >
                  <Mail className="size-4" />
                  <span>
                    {intl.formatMessage(homeMessages.sendEmail)}
                  </span>
                </Button>

                <Button
                  variant="outline"
                  size="lg"
                  render={<Link to="/auth/login" />}
                >
                  {intl.formatMessage(homeMessages.haveAccount)}
                </Button>
              </div>
            </Reveal>
          </div>
        </div>
      </section>
    </div>
  );
}
