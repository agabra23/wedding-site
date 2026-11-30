const STRIPE_PX = 40;
const WEDDING_DATE = new Date(2027, 8, 8); // Sept 8, 2027 (local midnight)
const MS_PER_DAY = 24 * 60 * 60 * 1000;

export default function Landing() {
  const now = new Date();
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
  const daysUntilWedding = Math.max(
    0,
    Math.round((WEDDING_DATE.getTime() - today.getTime()) / MS_PER_DAY),
  );

  return (
    <main
      className="text-ink relative grid min-h-screen place-items-center px-4 text-center"
      style={{
        backgroundImage: `repeating-linear-gradient(90deg, var(--color-background) 0 ${STRIPE_PX}px, color-mix(in srgb, var(--color-surface) 60%, transparent) ${STRIPE_PX}px ${STRIPE_PX * 2}px)`,
      }}
    >
      <p className="text-heading absolute top-16 right-16 text-2xl">
        September 8th 2027
      </p>
      <p className="text-heading absolute bottom-16 left-16 text-2xl">
        Plymouth MA
      </p>
      <div className="absolute top-16 left-16 flex-col flex">
        <span className="text-ink text-7xl not-italic">A</span>
        <img src="/heart.svg" alt="" className="mx-auto h-12 w-auto" />
      </div>
      <div className="absolute right-16 bottom-16 flex flex-col scale-y-[-1]">
        <span className="text-ink text-7xl not-italic scale-x-[-1]">A</span>
        <img src="/heart.svg" alt="" className="mx-auto h-12 w-auto" />
      </div>
      <img
        src="/waiters.png"
        alt=""
        className="absolute bottom-16 left-1/2 h-32 w-auto -translate-x-1/2"
      />
      <section>
        <h1 className="font-display text-heading text-9xl">
          Aleynna &amp; Andrew
        </h1>
        <p className="text-heading text-5xl">Are getting married!</p>
        <p className="text-ink text-2xl mt-10">
          {daysUntilWedding} Days Until the Celebration
        </p>
        <p className="text-ink text-lg lowercase">
          More details coming soon...
        </p>
      </section>
    </main>
  );
}
