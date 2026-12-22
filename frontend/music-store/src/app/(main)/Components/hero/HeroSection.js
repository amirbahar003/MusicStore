"use client";

import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import { ArrowLeft, ArrowDown, AudioLines, BookOpen, ShieldCheck, Star } from "lucide-react";

import "./../../../globals.css";

const features = [
    {
        icon: ShieldCheck,
        title: "گارانتی طلایی",
        sub: "تنظیم و کوک تخصصی",
    },
    {
        icon: AudioLines,
        title: "تست آکوستیک",
        sub: "در اتاق‌های ایزوله صوتی",
    },
    {
        icon: Star,
        title: "+۴۵ برند معتبر جهانی",
    },
];

// Organic card geometry
const R = 44;

function buildPath(w, h) {
    const radius = Math.min(R, w * 0.08, h * 0.12);

    const cutX = Math.min(125, w * 0.2);
    const cutY = Math.min(145, h * 0.28);

    const curveX = Math.min(34, cutX * 0.25);
    const curveY = Math.min(42, cutY * 0.28);

    return [
        `M ${radius} 0`,
        `L ${w - radius} 0`,
        `Q ${w} 0 ${w} ${radius}`,
        `L ${w} ${h - cutY}`,
        `Q ${w} ${h - cutY + curveY} ${w - curveX} ${h - cutY + curveY * 1.7}`,
        `L ${w - cutX + curveX} ${h - 15}`,
        `Q ${w - cutX} ${h} ${w - cutX - curveX} ${h}`,
        `L ${radius} ${h}`,
        `Q 0 ${h} 0 ${h - radius}`,
        `L 0 ${radius}`,
        `Q 0 0 ${radius} 0`,
        "Z",
    ].join(" ");
}

export default function Hero() {
    const cardRef = useRef(null);

    // مقدار اولیه ثابت برای جلوگیری از اختلاف رندر سرور و مرورگر
    const [clip, setClip] = useState(null);

    // Update organic card shape based on its actual dimensions
    useEffect(() => {
        const el = cardRef.current;

        if (!el) return;

        const update = () => {
            const { width, height } = el.getBoundingClientRect();

            if (!width || !height) return;

            setClip(`path("${buildPath(width, height)}")`);
        };

        update();

        const observer = new ResizeObserver(update);

        observer.observe(el);

        return () => observer.disconnect();
    }, []);

    // Scroll to next section
    const handleScroll = () => {
        document.getElementById("next-section")?.scrollIntoView({
            behavior: "smooth",
            block: "start",
        });
    };

    return (
        <section dir="ltr" className="w-full bg-transparent p-3 sm:p-4 md:p-6">
            <div className="relative mx-auto min-h-[780px] sm:min-h-[720px] md:h-[640px] md:min-h-0 max-w-[1280px] overflow-hidden rounded-[2rem] md:rounded-[2.5rem] border border-[#D0AA75]/35 bg-[#10271E] shadow-[0_24px_70px_rgba(33,27,21,0.35)]">
                {/* Background Image */}
                <div className="absolute inset-0 md:inset-y-0 md:right-0 md:left-auto w-full md:w-[72%] overflow-hidden rounded-tl-[5rem] md:rounded-tl-[7rem]">
                    <Image
                        src="/images/hero-piano.jpg"
                        alt="Piano in an elegant music atelier"
                        fill
                        priority
                        sizes="(max-width: 768px) 100vw, 72vw"
                        className="object-cover object-center md:object-[55%_center]"
                    />

                    {/* Cinematic Lighting */}
                    <div className="absolute inset-0 bg-gradient-to-r from-[#10271E]/85 via-[#10271E]/30 to-transparent" />

                    <div className="absolute inset-0 bg-gradient-to-t from-[#211B15]/55 via-transparent to-[#A8794E]/5" />

                    <div className="absolute inset-0 bg-[#A8794E]/[0.06] mix-blend-soft-light" />
                </div>

                {/* Editorial Cream Card */}
                <div className="absolute left-0 top-[7%] sm:top-[8%] md:top-[13%] w-[96%] sm:w-[88%] md:w-[58%] lg:w-[50%] max-w-[640px] drop-shadow-[0_20px_40px_rgba(33,27,21,0.35)]">
                    <div
                        ref={cardRef}
                        className="bg-[#F1EBDD] px-5 py-7 sm:px-7 sm:py-8 md:px-8 md:py-8 lg:px-10 lg:py-9 shadow-[inset_0_1px_0_rgba(255,255,255,0.7)]"
                        style={clip ? { clipPath: clip } : undefined}
                    >
                        {/* Card Header */}
                        <div className="flex items-center gap-2 sm:gap-4 text-[9px] sm:text-[11px] md:text-[12px] uppercase tracking-[0.2em] sm:tracking-[0.3em] text-[#71816D]">
                            <span className="whitespace-nowrap">Music Store • Atelier</span>

                            <span className="h-px flex-1 bg-[#A8794E]/50" />

                            <span className="whitespace-nowrap text-[12px] sm:text-[14px] tracking-normal">
                                <b className="font-medium text-[#10271E]">01</b>
                                {" / 03"}
                            </span>
                        </div>

                        {/* Editorial Headline */}
                        <h1
                            className="mt-6 sm:mt-7 text-[clamp(34px,5.2vw,68px)] leading-[1] tracking-tight text-[#10271E]"
                            style={{
                                fontFamily: "var(--font-serif), serif",
                            }}
                        >
                            Where Music
                            <span className="block italic text-[#A8794E]">Meets Elegance.</span>
                        </h1>

                        {/* Persian Description */}
                        <p dir="rtl" className="mt-5 w-fit max-w-full text-right text-[14px] sm:text-[16px] md:text-[18px] leading-7 sm:leading-8 text-[#211B15]">
                            دنیای سازهای حرفه‌ای و آموزش موسیقی،
                            <br />
                            جایی برای کشف صدای منحصربه‌فرد شما.
                        </p>

                        {/* CTA Buttons */}
                        <div dir="ltr" className="mt-6 sm:mt-7 flex flex-wrap items-center gap-2 sm:gap-3">
                            <button
                                type="button"
                                className="flex items-center gap-2 whitespace-nowrap rounded-full border border-[#D0AA75]/35 bg-[#10271E] px-4 sm:px-6 py-3 text-[13px] sm:text-[15px] font-medium text-[#F1EBDD] shadow-[0_6px_16px_rgba(16,39,30,0.16)] transition-all duration-300 hover:border-[#D0AA75] hover:bg-[#211B15] hover:-translate-y-0.5"
                            >
                                <ArrowLeft size={18} />
                                مشاهده سازها
                            </button>

                            <button
                                type="button"
                                className="relative isolate flex items-center gap-2 whitespace-nowrap overflow-hidden rounded-full border border-[#A8794E]/65 bg-[#F1EBDD] px-4 sm:px-6 py-3 text-[13px] sm:text-[15px] font-medium text-[#10271E] transition-all duration-300 hover:bg-[#E8DDC9] hover:border-[#A8794E] hover:-translate-y-0.5"
                            >
                                {/* Glass Shine */}
                                <span className="glass-shine pointer-events-none absolute -left-1/2 top-[-50%] h-[200%] w-1/3 rotate-[25deg] bg-gradient-to-r from-transparent via-[#D0AA75]/90 to-transparent blur-[3px]" />

                                <span className="relative z-10">کشف دوره‌ها</span>

                                <BookOpen size={18} className="relative z-10" />
                            </button>
                        </div>
                    </div>
                </div>

                {/* Bottom Feature Strip */}
                <div className="absolute inset-x-0 bottom-0 flex flex-col gap-4 md:flex-row md:gap-0 md:h-[72px] items-center justify-between border-t border-[#D0AA75]/25 bg-[#211B15]/90 px-4 py-4 sm:px-6 md:px-8 lg:px-10 backdrop-blur-md">
                    {/* Scroll Button */}
                    <button
                        type="button"
                        onClick={handleScroll}
                        aria-label="Scroll to next section"
                        className="hidden md:flex h-10 w-10 shrink-0 items-center justify-center rounded-full border border-[#D0AA75]/55 text-[#F1EBDD] transition-all duration-300 hover:border-[#D0AA75] hover:bg-[#A8794E]/20 hover:text-[#D0AA75]"
                    >
                        <ArrowDown size={18} />
                    </button>

                    {/* Features */}
                    <div className="flex w-full flex-wrap items-center justify-center gap-y-4 md:w-auto md:flex-nowrap">
                        {features.map(({ icon: Icon, title, sub }, i) => (
                            <div key={title} className="flex items-center">
                                {i > 0 && <span className="mx-3 sm:mx-5 lg:mx-8 hidden md:block h-9 w-px bg-[#A8794E]/35" />}

                                <div className="flex items-center gap-2 sm:gap-3 text-[#F1EBDD]">
                                    <Icon size={24} strokeWidth={1.5} className="shrink-0 text-[#D0AA75]" />

                                    <div dir="rtl" className="text-right">
                                        <div className="text-[12px] sm:text-[14px] font-medium">{title}</div>

                                        {sub && <div className="text-[10px] text-[#F1EBDD]/60">{sub}</div>}
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>

                    {/* Mobile Scroll Button */}
                    <button
                        type="button"
                        onClick={handleScroll}
                        aria-label="Scroll to next section"
                        className="flex md:hidden h-9 w-9 items-center justify-center rounded-full border border-[#D0AA75]/55 text-[#F1EBDD] transition-all duration-300 hover:bg-[#A8794E]/20"
                    >
                        <ArrowDown size={17} />
                    </button>
                </div>
            </div>
        </section>
    );
}
