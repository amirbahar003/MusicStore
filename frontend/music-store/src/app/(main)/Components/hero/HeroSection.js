"use client";

import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import { ArrowLeft, ArrowDown, AudioLines, BookOpen, ShieldCheck, Star } from "lucide-react";
import "./../../../globals.css";

const features = [
    { icon: ShieldCheck, title: "گارانتی طلایی", sub: "تنظیم و کوک تخصصی" },
    { icon: AudioLines, title: "تست آکوستیک", sub: "در اتاق‌های ایزوله صوتی" },
    { icon: Star, title: "+۴۵ برند معتبر جهانی" },
];

// Organic card geometry
const R = 44;

function buildPath(w, h) {
    // Responsive geometry
    const radius = Math.min(R, w * 0.08, h * 0.12);

    const cutX = Math.min(145, w * 0.21);
    const cutY = Math.min(185, h * 0.36);

    const curveX = Math.min(34, cutX * 0.25);
    const curveY = Math.min(48, cutY * 0.28);

    return [
        // Top-left corner
        `M ${radius} 0`,

        // Top edge
        `L ${w - radius} 0`,

        // Top-right rounded corner
        `Q ${w} 0 ${w} ${radius}`,

        // Right vertical edge
        `L ${w} ${h - cutY}`,

        // Organic transition from right edge to diagonal
        `Q ${w} ${h - cutY + curveY} ${w - curveX} ${h - cutY + curveY * 1.7}`,

        // Diagonal lower-right edge
        `L ${w - cutX + curveX} ${h - 15}`,

        // Smooth transition into bottom edge
        `Q ${w - cutX} ${h} ${w - cutX - curveX} ${h}`,

        // Bottom edge
        `L ${radius} ${h}`,

        // Bottom-left rounded corner
        `Q 0 ${h} 0 ${h - radius}`,

        // Left edge
        `L 0 ${radius}`,

        // Top-left rounded corner
        `Q 0 0 ${radius} 0`,

        "Z",
    ].join(" ");
}

export default function Hero() {
    const cardRef = useRef(null);
    const [clip, setClip] = useState("none");

    useEffect(() => {
        const el = cardRef.current;
        if (!el) return;

        const update = () => {
            const { width, height } = el.getBoundingClientRect();

            if (!width || !height) return;

            setClip(`path("${buildPath(width, height)}")`);
        };

        update();

        const ro = new ResizeObserver(update);
        ro.observe(el);

        return () => ro.disconnect();
    }, []);

    return (
        <section dir="ltr" className="w-full bg-transparent from-[#211B15] via-[#10271E] to-[#71816D] p-4 md:p-6">
            <div className="relative mx-auto h-[640px] max-w-[1280px] overflow-hidden rounded-[2.5rem] border border-[#D0AA75]/35 bg-[#10271E] shadow-[0_24px_70px_rgba(33,27,21,0.35)]">
                {/* Background Image */}
                <div className="absolute inset-y-0 right-0 w-[68%] overflow-hidden rounded-tl-[7rem]">
                    <Image src="/images/hero-piano.jpg" alt="Piano in an elegant music atelier" fill priority sizes="(max-width: 768px) 100vw, 68vw" className="object-cover" />

                    {/* Warm cinematic lighting */}
                    <div className="absolute inset-0 bg-gradient-to-r from-[#10271E]/65 via-[#10271E]/10 to-transparent" />

                    <div className="absolute inset-0 bg-gradient-to-t from-[#211B15]/75 via-transparent to-[#A8794E]/10" />

                    <div className="absolute inset-0 bg-[#A8794E]/[0.06] mix-blend-soft-light" />
                </div>

                {/* Editorial Cream Card */}
                <div className="absolute left-0 top-[13%] w-[46%] drop-shadow-[0_20px_40px_rgba(33,27,21,0.35)]">
                    <div ref={cardRef} className="bg-[#F1EBDD] px-10 pb-10 pt-8 shadow-[inset_0_1px_0_rgba(255,255,255,0.7)]" style={{ clipPath: clip }}>
                        {/* Card Header */}
                        <div className="flex items-center gap-4 text-[12px] uppercase tracking-[0.3em] text-[#71816D]">
                            <span className="whitespace-nowrap">Music Store • Atelier</span>

                            <span className="h-px flex-1 bg-[#A8794E]/50" />

                            <span className="whitespace-nowrap text-[15px] tracking-normal">
                                <b className="font-medium text-[#10271E]">01</b> / 03
                            </span>
                        </div>

                        {/* Editorial Headline */}
                        <h1
                            className="mt-6 text-[68px] leading-[0.98] tracking-tight text-[#10271E]"
                            style={{
                                fontFamily: "var(--font-serif), serif",
                            }}
                        >
                            Where Music
                            <span className="block italic text-[#A8794E]">Meets Elegance.</span>
                        </h1>

                        {/* Persian Description */}
                        <p dir="rtl" className="mt-5 w-fit text-right text-[19px] leading-8 text-[#211B15]">
                            دنیای سازهای حرفه‌ای و آموزش موسیقی،
                            <br />
                            جایی برای کشف صدای منحصربه‌فرد شما.
                        </p>

                        {/* CTA Buttons */}
                        <div dir="ltr" className="mt-7 flex items-center gap-3">
                            <button className="flex items-center gap-2 whitespace-nowrap rounded-full border border-[#D0AA75]/35 bg-[#10271E] px-6 py-3 text-[15px] font-medium text-[#F1EBDD] shadow-[0_6px_16px_rgba(16,39,30,0.16)] transition-colors hover:border-[#D0AA75] hover:bg-[#211B15]">
                                <ArrowLeft size={18} />
                                مشاهده سازها
                            </button>

                            <button className="relative isolate flex items-center gap-2 whitespace-nowrap overflow-hidden rounded-full border border-[#A8794E]/65 bg-[#F1EBDD] px-6 py-3 text-[15px] font-medium text-[#10271E] transition-colors duration-300 hover:bg-[#E8DDC9] hover:border-[#A8794E]">
                                {/* Automatic Glass Shine */}
                                <span className="glass-shine pointer-events-none absolute -left-1/2 top-[-50%] h-[200%] w-1/3 rotate-[25deg] bg-gradient-to-r from-transparent via-[#D0AA75]/90 to-transparent blur-[3px]" />
                                <span className="relative z-10">کشف دوره‌ها</span>

                                <BookOpen size={18} className="relative z-10" />
                            </button>
                        </div>
                    </div>
                </div>

                {/* Bottom Feature Strip */}
                <div className="absolute inset-x-0 bottom-0 flex h-[72px] items-center justify-between border-t border-[#D0AA75]/25 bg-[#211B15]/85 px-10 backdrop-blur-md">
                    {/* Scroll Button */}
                    <button
                        aria-label="Scroll down"
                        className="flex h-10 w-10 items-center justify-center rounded-full border border-[#D0AA75]/55 text-[#F1EBDD] transition-colors hover:border-[#D0AA75] hover:bg-[#A8794E]/20 hover:text-[#D0AA75]"
                    >
                        <ArrowDown size={18} />
                    </button>

                    {/* Features */}
                    <div className="flex items-center">
                        {features.map(({ icon: Icon, title, sub }, i) => (
                            <div key={title} className="flex items-center">
                                {i > 0 && <span className="mx-10 h-10 w-px bg-[#A8794E]/35" />}

                                <div className="flex items-center gap-3 text-[#F1EBDD]">
                                    <Icon size={26} strokeWidth={1.5} className="text-[#D0AA75]" />

                                    <div dir="rtl" className="text-right">
                                        <div className="text-[15px] font-medium">{title}</div>

                                        {sub && <div className="text-[11px] text-[#F1EBDD]/60">{sub}</div>}
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </section>
    );
}
