import Image from "next/image";

export function PageFooter() {
  return (
    <footer className="mx-auto w-full max-w-[1240px] px-4 pt-2 pb-6 min-[761px]:px-[clamp(32px,4.5vw,72px)] min-[761px]:pb-9">
      <div className="border-t pt-5">
        <Image
          src="/brand/wordmark.svg"
          alt="Silvern"
          width={81}
          height={22}
          className="h-[22px] w-auto dark:hidden"
        />
        <Image
          src="/brand/wordmark-dark-bg.svg"
          alt="Silvern"
          width={81}
          height={22}
          className="hidden h-[22px] w-auto dark:block"
        />
      </div>
    </footer>
  );
}
