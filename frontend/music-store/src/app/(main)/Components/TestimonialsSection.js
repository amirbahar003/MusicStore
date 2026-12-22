"use client";

import { useState } from "react";
import { motion, AnimatePresence } from "framer-motion";

// داده‌های نمونه مشتریان (می‌توانید تصاویر واقعی خود را جایگزین کنید)
const testimonials = [
    {
        id: 0,
        name: "آرش کمانگر",
        role: "نوازنده گیتار کلاسیک",
        quote: "کیفیت ساخت و تنظیم دقیق گیتاری که از این مجموعه تهیه کردم فراتر از انتظارم بود. حس لمس چوب و شفافیت صدا دقیقاً همان چیزی است که یک نوازنده حرفه‌ای به دنبال آن است.",
        image: "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=500&fit=crop",
    },
    {
        id: 1,
        name: "سارا مینایی",
        role: "آهنگساز و پیانیست",
        quote: "تجربه خرید در اینجا شبیه به بازدید از یک آتلیه موسیقی لوکس در اروپاست. مشاوره تخصصی و صبر تیم فروش در انتخاب ساز، این خرید را به یکی از بهترین خاطرات هنری من تبدیل کرد.",
        image: "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=400&h=500&fit=crop",
    },
    {
        id: 2,
        name: "کیانوش راد",
        role: "نوازنده ویولن",
        quote: "بالانس صوتی ویولن و ظرافت آرشه‌ای که پیشنهاد دادند بی‌نظیر بود. بسته‌بندی ایمن و تحویل سریع نشان‌دهنده احترام عمیق شما به ساز و هنرمند است.",
        image: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=500&fit=crop",
    },
    {
        id: 3,
        name: "نیلوفر پرتو",
        role: "مدرس آواز و سلفژ",
        quote: "برای استودیو شخصی‌ام دنبال یک کیبورد و میکروفون رده‌بالا بودم. اصالت کالاها و گارانتی واقعی خیال مرا از هر جهت راحت کرد.",
        image: "https://images.unsplash.com/photo-1517841905240-472988babdf9?w=400&h=500&fit=crop",
    },
    {
        id: 4,
        name: "مهدی سپهر",
        role: "تنظیم‌کننده موسیقی",
        quote: "مانیتورینگ و کارت صدایی که تهیه کردم جزئیات صدا را با دقت خیره‌کننده‌ای منتقل می‌کند. پشتیبانی پس از فروش شما واقعاً مثال‌زدنی است.",
        image: "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=500&fit=crop",
    },
    {
        id: 5,
        name: "الهام فرهادی",
        role: "نوازنده چلو",
        quote: "پیدا کردن سازهای زهی باکیفیت همیشه چالش بزرگی بوده، اما مجموعه شما با وسواس در انتخاب برندها، این دغدغه را برای همیشه برطرف کرده است.",
        image: "https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=400&h=500&fit=crop",
    },
];

// تقسیم پروفایل‌ها به دو ستون
const leftColumnItems = testimonials.filter((_, idx) => idx % 2 === 0);
const rightColumnItems = testimonials.filter((_, idx) => idx % 2 !== 0);

// انیمیشن نرم ورود و خروج محتوای نظر
const slideVariants = {
    enter: (direction) => ({
        x: direction > 0 ? 48 : -48,
        opacity: 0,
    }),
    center: {
        x: 0,
        opacity: 1,
    },
    exit: (direction) => ({
        x: direction < 0 ? 48 : -48,
        opacity: 0,
    }),
};

export default function TestimonialsSection() {
    const [activeIndex, setActiveIndex] = useState(0);
    const [direction, setDirection] = useState(1);

    const activeTestimonial = testimonials[activeIndex];

    const handleNext = () => {
        setDirection(1);
        setActiveIndex((prev) => (prev + 1) % testimonials.length);
    };

    const handlePrev = () => {
        setDirection(-1);
        setActiveIndex((prev) => (prev - 1 + testimonials.length) % testimonials.length);
    };

    const handleSelect = (index) => {
        if (index === activeIndex) return;
        setDirection(index > activeIndex ? 1 : -1);
        setActiveIndex(index);
    };

    // کامپوننت کمکی برای رندر کردن یک ستون متحرک (بدون ایجاد فاصله و پرش)
    const renderColumn = (items, animationClass) => (
        <div className={`marquee-track flex flex-col ${animationClass}`}>
            {/* مجموعه اول */}
            <div className="flex flex-col gap-5 pb-5">
                {items.map((item) => {
                    const isActive = item.id === activeIndex;
                    return (
                        <button
                            key={`first-${item.id}`}
                            type="button"
                            onClick={() => handleSelect(item.id)}
                            aria-label={`نمایش نظر ${item.name}`}
                            className={`group relative overflow-hidden rounded-2xl border transition-all duration-500 focus:outline-none focus-visible:ring-2 focus-visible:ring-[#D0AA75] ${
                                isActive
                                    ? "scale-[1.02] border-[#D0AA75] shadow-[0_12px_28px_rgba(33,27,21,0.45)]"
                                    : "border-[#D0AA75]/25 opacity-65 hover:border-[#D0AA75]/65 hover:opacity-100"
                            }`}
                        >
                            <img
                                src={item.image}
                                alt={item.name}
                                className="h-44 w-full object-cover transition-transform duration-700 group-hover:scale-105 sm:h-52"
                                loading="lazy"
                            />
                            {/* لایه گرادینت ظریف روی عکس هماهنگ با Hero */}
                            <div
                                className={`absolute inset-0 bg-gradient-to-t from-[#211B15]/90 via-[#10271E]/20 to-transparent transition-opacity duration-300 ${
                                    isActive ? "opacity-100" : "opacity-60 group-hover:opacity-90"
                                }`}
                            />
                            <div className="absolute right-3 bottom-3 left-3 text-right">
                                <p className="truncate text-sm font-medium text-[#F1EBDD]">{item.name}</p>
                                {isActive && <span className="mt-1 inline-block h-1 w-6 rounded-full bg-[#D0AA75]" />}
                            </div>
                        </button>
                    );
                })}
            </div>

            {/* مجموعه دوم (تکرار دقیق برای ایجاد لوپ بی‌نهایت) */}
            <div className="flex flex-col gap-5 pb-5" aria-hidden="true">
                {items.map((item) => {
                    const isActive = item.id === activeIndex;
                    return (
                        <button
                            key={`dup-${item.id}`}
                            type="button"
                            onClick={() => handleSelect(item.id)}
                            tabIndex={-1}
                            className={`group relative overflow-hidden rounded-2xl border transition-all duration-500 focus:outline-none ${
                                isActive
                                    ? "scale-[1.02] border-[#D0AA75] shadow-[0_12px_28px_rgba(33,27,21,0.45)]"
                                    : "border-[#D0AA75]/25 opacity-65 hover:border-[#D0AA75]/65 hover:opacity-100"
                            }`}
                        >
                            <img
                                src={item.image}
                                alt=""
                                className="h-44 w-full object-cover transition-transform duration-700 group-hover:scale-105 sm:h-52"
                                loading="lazy"
                            />
                            <div
                                className={`absolute inset-0 bg-gradient-to-t from-[#211B15]/90 via-[#10271E]/20 to-transparent transition-opacity duration-300 ${
                                    isActive ? "opacity-100" : "opacity-60 group-hover:opacity-90"
                                }`}
                            />
                            <div className="absolute right-3 bottom-3 left-3 text-right">
                                <p className="truncate text-sm font-medium text-[#F1EBDD]">{item.name}</p>
                                {isActive && <span className="mt-1 inline-block h-1 w-6 rounded-full bg-[#D0AA75]" />}
                            </div>
                        </button>
                    );
                })}
            </div>
        </div>
    );

    return (
        <section dir="ltr" className="w-full bg-transparent p-4 text-[#F1EBDD] md:p-6">
            <div className="relative mx-auto max-w-[1280px] overflow-hidden rounded-[2.5rem] border border-[#D0AA75]/35 bg-[#10271E] px-6 py-16 shadow-[0_24px_70px_rgba(33,27,21,0.35)] md:px-10 md:py-24">
                {/* لایه نوری گرم و ملایم هماهنگ با Hero */}
                <div className="pointer-events-none absolute inset-0 bg-gradient-to-t from-[#211B15]/70 via-transparent to-[#A8794E]/10" />
                <div className="pointer-events-none absolute inset-0 bg-[#A8794E]/[0.05] mix-blend-soft-light" />

                <div className="relative grid grid-cols-1 items-center gap-12 lg:grid-cols-12 lg:gap-16">
                    {/* =========================================
                    1. LEFT SIDE – Continuous Animated Gallery
                    ========================================= */}
                    <div className="relative h-[460px] overflow-hidden rounded-3xl border border-[#D0AA75]/25 bg-[#211B15]/35 px-4 sm:h-[540px] lg:col-span-5">
                        {/* ماسک فید بالا و پایین هم‌رنگ با پس‌زمینه Hero */}
                        <div className="pointer-events-none absolute inset-x-0 top-0 z-10 h-24 bg-gradient-to-b from-[#10271E] to-transparent" />
                        <div className="pointer-events-none absolute inset-x-0 bottom-0 z-10 h-24 bg-gradient-to-t from-[#10271E] to-transparent" />

                        <div className="grid h-full grid-cols-2 gap-4 sm:gap-5">
                            {/* ستون اول: حرکت رو به بالا */}
                            <div className="overflow-hidden">{renderColumn(leftColumnItems, "animate-scroll-up")}</div>

                            {/* ستون دوم: حرکت رو به پایین */}
                            <div className="overflow-hidden">{renderColumn(rightColumnItems, "animate-scroll-down")}</div>
                        </div>
                    </div>

                    {/* =========================================
                    2. RIGHT SIDE – Animated Testimonial Content
                    ========================================= */}
                    <div dir="rtl" className="flex flex-col justify-center lg:col-span-7 lg:pr-6">
                        {/* عنوان بخش */}
                        <div className="mb-8 flex items-center gap-3">
                            <span className="h-px w-10 bg-[#A8794E]/70" />
                            <h2 className="text-sm font-semibold tracking-wider text-[#D0AA75] sm:text-base">نظرات کاربران</h2>
                        </div>

                        {/* محتوای متحرک نظر با AnimatePresence */}
                        <div className="relative min-h-[260px] sm:min-h-[240px]">
                            <AnimatePresence mode="wait" custom={direction}>
                                <motion.div
                                    key={activeTestimonial.id}
                                    custom={direction}
                                    variants={slideVariants}
                                    initial="enter"
                                    animate="center"
                                    exit="exit"
                                    transition={{
                                        duration: 0.45,
                                        ease: [0.22, 1, 0.36, 1],
                                    }}
                                    className="flex flex-col gap-8"
                                >
                                    {/* متن نظر */}
                                    <blockquote className="text-xl leading-relaxed font-light text-[#F1EBDD] sm:text-2xl md:text-3xl md:leading-relaxed">
                                        «{activeTestimonial.quote}»
                                    </blockquote>

                                    {/* اطلاعات مشتری */}
                                    <div className="flex items-center gap-4">
                                        <div className="relative h-14 w-14 overflow-hidden rounded-full border border-[#D0AA75]/65 p-0.5 sm:h-16 sm:w-16">
                                            <img
                                                src={activeTestimonial.image}
                                                alt={activeTestimonial.name}
                                                className="h-full w-full rounded-full object-cover"
                                            />
                                        </div>
                                        <div>
                                            <h3 className="text-lg font-medium text-[#F1EBDD]">{activeTestimonial.name}</h3>
                                            <p className="text-sm text-[#F1EBDD]/65">{activeTestimonial.role}</p>
                                        </div>
                                    </div>
                                </motion.div>
                            </AnimatePresence>
                        </div>

                        {/* کنترل‌های ناوبری (بعدی / قبلی) و شمارنده */}
                        <div className="mt-10 flex items-center justify-between border-t border-[#D0AA75]/25 pt-6">
                            <div className="flex items-center gap-3">
                                <button
                                    type="button"
                                    onClick={handlePrev}
                                    aria-label="نظر قبلی"
                                    className="flex h-12 w-12 items-center justify-center rounded-full border border-[#D0AA75]/45 bg-[#211B15]/80 text-[#F1EBDD] transition-all duration-300 hover:border-[#D0AA75] hover:bg-[#A8794E]/20 hover:text-[#D0AA75] focus:outline-none focus-visible:ring-2 focus-visible:ring-[#D0AA75]"
                                >
                                    <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.8}>
                                        <path strokeLinecap="round" strokeLinejoin="round" d="M9 5l7 7-7 7" />
                                    </svg>
                                </button>

                                <button
                                    type="button"
                                    onClick={handleNext}
                                    aria-label="نظر بعدی"
                                    className="flex h-12 w-12 items-center justify-center rounded-full border border-[#D0AA75]/45 bg-[#211B15]/80 text-[#F1EBDD] transition-all duration-300 hover:border-[#D0AA75] hover:bg-[#A8794E]/20 hover:text-[#D0AA75] focus:outline-none focus-visible:ring-2 focus-visible:ring-[#D0AA75]"
                                >
                                    <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.8}>
                                        <path strokeLinecap="round" strokeLinejoin="round" d="M15 19l-7-7 7-7" />
                                    </svg>
                                </button>
                            </div>

                            {/* نمایشگر عددی */}
                            <div className="font-mono text-sm tracking-widest text-[#F1EBDD]/60" dir="ltr">
                                <span className="text-[#D0AA75]">0{activeIndex + 1}</span>
                                <span className="mx-1.5">/</span>
                                <span>0{testimonials.length}</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    );
}