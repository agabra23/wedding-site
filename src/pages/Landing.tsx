import { useEffect } from "react";

const STRIPE_PX = 40;
const STRIPES = `repeating-linear-gradient(90deg, var(--color-background) 0 ${STRIPE_PX}px, color-mix(in srgb, var(--color-surface) 60%, transparent) ${STRIPE_PX}px ${STRIPE_PX * 2}px)`;
const WEDDING_DATE = new Date(2027, 8, 8); // Sept 8, 2027 (local midnight)
const MS_PER_DAY = 24 * 60 * 60 * 1000;

function daysUntil(date: Date) {
  const now = new Date();
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
  return Math.max(
    0,
    Math.round((date.getTime() - today.getTime()) / MS_PER_DAY),
  );
}

/** "A" over a heart. `flipped` turns it upside down for the opposite corner. */
function Monogram({ flipped = false }: { flipped?: boolean }) {
  return (
    <div className={`flex flex-col ${flipped ? "rotate-180" : ""}`}>
      <span className="text-5xl not-italic lg:text-7xl">A</span>
      <img src="/heart.svg" alt="" className="mx-auto h-8 w-auto lg:h-12" />
    </div>
  );
}

export default function Landing() {
  const daysUntilWedding = daysUntil(WEDDING_DATE);

  // Paint the stripes on <body> (not <main>) so they propagate to the whole
  // canvas, including iOS safe areas and overscroll. Not on <html>: that would
  // stop body's own background from propagating and hide the stripes.
  useEffect(() => {
    document.body.style.backgroundImage = STRIPES;
    return () => {
      document.body.style.backgroundImage = "";
    };
  }, []);

  return (
    // Three rows (corners on top, message in the middle, corners on the bottom)
    // so nothing overlaps on short or narrow screens.
    <main
      className="grid min-h-dvh grid-rows-[auto_1fr_auto] gap-8 px-6 py-8 text-center lg:p-16"
    >
      <header className="flex items-start justify-between gap-4">
        <Monogram />
        <p className="text-heading text-lg lg:text-2xl">September 8th 2027</p>
      </header>

      <section className="animate-fade-in place-self-center">
        {/* One line at every width: font size scales with the viewport until lg. */}
        <h1 className="text-[12vw] leading-[0.9] whitespace-nowrap lg:text-9xl lg:leading-normal">
          Aleynna &amp; Andrew
        </h1>
        <p className="text-heading mt-4 text-3xl lg:mt-0 lg:text-5xl">
          Are getting married!
        </p>
        <p className="mt-8 text-base lg:mt-10 lg:text-2xl">
          {daysUntilWedding} Days Until the Celebration
        </p>
        <p className="text-base lowercase lg:text-lg">
          More details coming soon...
        </p>
      </section>

      {/* Phones: waiters sit on their own row above the corners (hidden under
          380px). Desktop: centered between the corners. */}
      <footer className="grid grid-cols-2 items-end gap-y-6 lg:grid-cols-[1fr_auto_1fr]">
        <img
          src="/waiters.png"
          alt=""
          className="order-first col-span-2 h-24 w-auto justify-self-center max-[379px]:hidden lg:order-0 lg:col-span-1 lg:col-start-2 lg:h-32"
        />
        <p className="text-heading justify-self-start text-lg lg:col-start-1 lg:row-start-1 lg:text-2xl">
          Plymouth MA
        </p>
        <div className="justify-self-end lg:col-start-3 lg:row-start-1">
          <Monogram flipped />
        </div>
      </footer>
    </main>
  );
}
