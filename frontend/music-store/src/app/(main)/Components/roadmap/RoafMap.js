"use client";

import { useEffect } from "react";
import { AudioLines, BookOpen, CheckCircle2, Clock3, Music2, Sparkles, Award } from "lucide-react";

const roadmapItems = [
    {
        id: "01",
        title: "آشنایی با دنیای سنتور",
        subtitle: "شروع از نقطه صفر",
        description: "آشنایی با ساختمان سنتور، اجزای ساز، نحوه صحیح نشستن، گرفتن مضراب و اصول اولیه تولید صدا.",
        level: "مبتدی",
        lessons: "۱۸ درس",
        duration: "۶ ساعت",
        icon: Music2,
        side: "left",
        topics: ["شناخت ساز", "مضراب‌گیری", "نت‌خوانی اولیه"],
    },
    {
        id: "02",
        title: "شکل‌گیری مهارت نوازندگی",
        subtitle: "از تمرین تا اجرای قطعات",
        description: "تقویت هماهنگی دست‌ها، یادگیری ریتم، اجرای الگوهای مضرابی و آشنایی با قطعات ساده موسیقی ایرانی.",
        level: "مبتدی تا متوسط",
        lessons: "۲۴ درس",
        duration: "۱۰ ساعت",
        icon: AudioLines,
        side: "right",
        topics: ["تکنیک مضراب", "ریتم‌خوانی", "قطعات ساده"],
    },
    {
        id: "03",
        title: "تسلط بر نوازندگی",
        subtitle: "ورود به سطح متوسط",
        description: "افزایش سرعت و دقت نوازندگی، اجرای قطعات دشوارتر، کنترل شدت صدا و آشنایی بیشتر با دستگاه‌ها و ردیف موسیقی ایرانی.",
        level: "متوسط",
        lessons: "۳۰ درس",
        duration: "۱۲ ساعت",
        icon: Sparkles,
        side: "left",
        topics: ["کنترل سرعت", "دستگاه‌های موسیقی", "اجرای قطعات"],
    },
    {
        id: "04",
        title: "نوازندگی پیشرفته",
        subtitle: "رسیدن به بیان شخصی در موسیقی",
        description: "تسلط بر تکنیک‌های پیشرفته، ریزنوازی، اجرای قطعات تخصصی، بداهه‌پردازی و پرورش بیان هنری در نوازندگی سنتور.",
        level: "پیشرفته",
        lessons: "۳۶ درس",
        duration: "۱۶ ساعت",
        icon: Award,
        side: "right",
        topics: ["تکنیک‌های پیشرفته", "بداهه‌نوازی", "اجرای حرفه‌ای"],
    },
];

function RoadmapCard({ item }) {
    const Icon = item.icon;

    return (
        <article className="group/card relative w-full overflow-hidden rounded-[26px] border border-[#C5A46D]/15 bg-[#163D2D]/55 p-5 backdrop-blur-xl transition-all duration-500 hover:-translate-y-1 hover:border-[#C5A46D]/40 hover:bg-[#163D2D]/75 hover:shadow-[0_18px_50px_rgba(0,0,0,0.18)] sm:p-7">
            <div className="absolute inset-x-8 top-0 h-px bg-gradient-to-r from-transparent via-[#C5A46D]/60 to-transparent" />

            <div className="pointer-events-none absolute -right-20 -top-20 h-48 w-48 rounded-full bg-[#C5A46D]/[0.07] blur-3xl transition-all duration-700 group-hover/card:bg-[#C5A46D]/[0.13]" />

            <div className="relative flex items-start justify-between gap-3">
                <div className="flex min-w-0 items-center gap-4">
                    <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-2xl border border-[#C5A46D]/30 bg-[#C5A46D]/10 text-[#C5A46D] transition-all duration-500 group-hover/card:scale-105 group-hover/card:bg-[#C5A46D]/20 sm:h-14 sm:w-14">
                        <Icon size={25} strokeWidth={1.5} />
                    </div>

                    <div className="min-w-0">
                        <h3 className="text-base font-bold text-[#F0EBDD] sm:text-xl">{item.title}</h3>
                        <p className="mt-1 text-xs text-[#A6AEA8] sm:text-sm">{item.subtitle}</p>
                    </div>
                </div>

                <span className="shrink-0 rounded-full border border-[#C5A46D]/25 bg-[#C5A46D]/10 px-3 py-1.5 text-[11px] font-semibold text-[#C5A46D]">{item.id}</span>
            </div>

            <p className="relative mt-6 text-sm leading-8 text-[#D0D0C5]/75">{item.description}</p>

            <div className="relative mt-5 flex flex-wrap gap-2">
                {item.topics.map((topic, index) => (
                    <span key={index} className="rounded-lg border border-[#F0EBDD]/10 bg-[#080D0B]/25 px-3 py-2 text-[11px] text-[#D5D4C9]/80">
                        {topic}
                    </span>
                ))}
            </div>

            <div className="relative mt-6 flex flex-wrap gap-3 border-t border-[#C5A46D]/15 pt-5">
                <div className="flex items-center gap-2 text-xs text-[#A6AEA8]">
                    <BookOpen size={15} className="text-[#C5A46D]" />
                    <span>{item.lessons}</span>
                </div>

                <div className="flex items-center gap-2 text-xs text-[#A6AEA8]">
                    <Clock3 size={15} className="text-[#C5A46D]" />
                    <span>{item.duration}</span>
                </div>

                <div className="mr-auto flex items-center gap-2 text-xs text-[#C5A46D]">
                    <CheckCircle2 size={15} />
                    <span>{item.level}</span>
                </div>
            </div>
        </article>
    );
}

export default function Roadmap() {
    useEffect(() => {
        const elements = document.querySelectorAll(".roadmap-reveal");

        const observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add("is-visible");
                        observer.unobserve(entry.target);
                    }
                });
            },
            {
                threshold: 0.12,
                rootMargin: "0px 0px -60px 0px",
            }
        );

        elements.forEach((element) => observer.observe(element));

        return () => observer.disconnect();
    }, []);

    return (
        <section dir="rtl" className="relative isolate overflow-hidden bg-[#080D0B] py-20 sm:py-24 md:py-28">
            {/* Background Design */}
            <div aria-hidden="true" className="pointer-events-none absolute inset-0 -z-10 overflow-hidden">
                {/* Deep Emerald Base Glow */}
                <div className="absolute -right-64 -top-48 h-[650px] w-[650px] rounded-full bg-[#163D2D]/35 blur-[150px]" />

                {/* Warm Golden Light */}
                <div className="absolute -left-48 top-[28%] h-[550px] w-[550px] rounded-full bg-[#C5A46D]/[0.09] blur-[150px]" />

                {/* Forest Green Bottom Glow */}
                <div className="absolute -bottom-64 right-[20%] h-[650px] w-[650px] rounded-full bg-[#286447]/20 blur-[150px]" />

                {/* Center Timeline Lighting */}
                <div className="absolute left-1/2 top-[35%] h-[700px] w-[280px] -translate-x-1/2 rounded-full bg-[#C5A46D]/[0.035] blur-[100px]" />

                {/* Subtle Walnut Wood Grain */}
                <div
                    className="absolute inset-0 opacity-[0.055]"
                    style={{
                        backgroundImage: `
                            repeating-linear-gradient(
                                115deg,
                                transparent 0px,
                                transparent 8px,
                                #C5A46D 9px,
                                transparent 10px,
                                transparent 18px
                            )
                        `,
                    }}
                />

                {/* Soft Radial Vignette */}
                <div
                    className="absolute inset-0 opacity-60"
                    style={{
                        backgroundImage: `
                            radial-gradient(
                                ellipse at 50% 40%,
                                transparent 0%,
                                rgba(8,13,11,0.25) 65%,
                                #080D0B 100%
                            )
                        `,
                    }}
                />

                {/* Fine Gold Dust / Texture */}
                <div
                    className="absolute inset-0 opacity-[0.035]"
                    style={{
                        backgroundImage: `
                            radial-gradient(
                                #C5A46D 0.7px,
                                transparent 0.7px
                            )
                        `,
                        backgroundSize: "24px 24px",
                    }}
                />
            </div>

            <div className="relative mx-auto w-[92%] max-w-7xl">
                {/* Section Header */}
                <div className="mx-auto mb-16 max-w-3xl text-center sm:mb-24">
                    <span className="mb-5 inline-flex items-center gap-2 rounded-full border border-[#C5A46D]/25 bg-[#C5A46D]/[0.07] px-4 py-2 text-xs font-medium text-[#C5A46D]">
                        <AudioLines size={15} />
                        مسیر یادگیری سنتور
                    </span>

                    <h2 className="text-3xl font-extrabold leading-[1.7] text-[#F0EBDD] sm:text-4xl lg:text-5xl">
                        از اولین مضراب
                        <span className="block bg-gradient-to-l from-[#C5A46D] via-[#E0C797] to-[#A88750] bg-clip-text text-transparent">تا نوازندگی حرفه‌ای</span>
                    </h2>

                    <p className="mx-auto mt-5 max-w-2xl text-sm leading-8 text-[#A6AEA8] sm:text-base">
                        سفری مرحله‌به‌مرحله در دنیای موسیقی اصیل ایرانی؛ از آشنایی با ساز سنتور تا تسلط بر تکنیک‌های پیشرفته و خلق اجرای شخصی.
                    </p>
                </div>

                {/* Timeline */}
                <div className="relative">
                    <div className="absolute bottom-8 left-1/2 top-8 hidden w-[2px] -translate-x-1/2 bg-gradient-to-b from-transparent via-[#C5A46D]/70 to-transparent md:block" />

                    <div className="absolute bottom-8 right-[13px] top-8 w-[2px] bg-gradient-to-b from-transparent via-[#C5A46D]/50 to-transparent md:hidden" />

                    <div className="space-y-10 sm:space-y-14 md:space-y-20">
                        {roadmapItems.map((item, index) => (
                            <div key={item.id} className="relative grid items-center md:grid-cols-2">
                                {/* Center Node */}
                                <div className="absolute right-0 top-8 z-20 flex h-7 w-7 items-center justify-center rounded-full border-[3px] border-[#101D17] bg-[#C5A46D] shadow-[0_0_20px_rgba(197,164,109,0.3)] md:left-1/2 md:right-auto md:top-1/2 md:-translate-x-1/2 md:-translate-y-1/2">
                                    <div className="h-2 w-2 rounded-full bg-[#163D2D]" />
                                </div>

                                {/* Connector */}
                                <div className={`absolute top-1/2 hidden h-px w-10 bg-gradient-to-r from-transparent to-[#C5A46D]/60 md:block ${item.side === "left" ? "right-0" : "left-0"}`} />

                                {/* Card */}
                                <div
                                    className={`roadmap-reveal relative pr-12 md:pr-0 ${item.side === "left" ? "md:col-start-1 md:pl-14" : "md:col-start-2 md:pl-14 md:pr-14"}`}
                                    style={{
                                        transitionDelay: `${index * 100}ms`,
                                    }}
                                >
                                    <RoadmapCard item={item} />
                                </div>
                            </div>
                        ))}
                    </div>
                </div>

                {/* Final Destination */}
                <div className="roadmap-reveal relative mx-auto mt-20 max-w-xl text-center">
                    <div className="mx-auto mb-5 flex h-16 w-16 items-center justify-center rounded-full border border-[#C5A46D]/40 bg-[#C5A46D]/10 text-[#C5A46D] shadow-[0_0_35px_rgba(197,164,109,0.12)]">
                        <Award size={30} strokeWidth={1.4} />
                    </div>

                    <h3 className="text-xl font-bold text-[#F0EBDD] sm:text-2xl">مقصد؛ خلق موسیقی با امضای خودت</h3>

                    <p className="mt-3 text-sm leading-8 text-[#A6AEA8]">هر مضراب، قدمی به سوی تسلط بیشتر و هر اجرا، فرصتی برای کشف زبان شخصی تو در موسیقی است.</p>
                </div>
            </div>
        </section>
    );
}
