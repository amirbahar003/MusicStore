"use client";

import { useEffect, useRef, useState } from "react";
import { ChevronDown } from "lucide-react";

const CATEGORIES = [
    {
        id: "piano",
        label: "پیانو",
        href: "#piano",
        subcategories: ["پیانو گرند (رویال)", "پیانو دیواری آکوستیک", "پیانو دیجیتال کنسول", "پیانو استیج و پرتابل", "صندلی و لوازم جانبی پیانو"],
        brands: [
            { name: "Steinway & Sons (اشتاین‌وی)", count: "۱۴ مدل" },
            { name: "Bösendorfer (بوزندورفر)", count: "۲۲ مدل" },
            { name: "Yamaha C-Series (یاماها)", count: "۳۱ مدل" },
            { name: "Kawai Shigeru (کاوای)", count: "۱۸ مدل" },
            { name: "Roland & Nord", count: "۲۵ مورد" },
        ],
        featured: {
            badge: "منتخب کلکسیون آتلیه",
            title: "پیانو گرند کنسرتی Steinway Model B",
            subtitle: "ساخت دست استادکاران هامبورگ با چوب صنوبر آلپ و کلاویه‌های عاج مهندسی‌شده.",
            priceText: "تماس برای استعلام قیمت",
            cta: "تست صدا در استودیو ←",
            imageLabel: "پیانو گرند Steinway",
        },
    },
    {
        id: "guitar",
        label: "گیتار",
        href: "#guitar",
        subcategories: ["گیتار کلاسیک حرفه‌ای", "گیتار آکوستیک و الکتریک‌اکوستیک", "گیتار الکتریک استودیویی", "آمپلی‌فایر و پدال افکت", "سیم، پیک و هاردکیس"],
        brands: [
            { name: "Fender Custom Shop", count: "۱۹ مدل" },
            { name: "Gibson Acoustic", count: "۱۲ مدل" },
            { name: "Taylor Guitars", count: "۱۶ مدل" },
            { name: "Cordoba & Alhambra", count: "۲۴ مدل" },
        ],
        featured: {
            badge: "برگزیده نوازندگان",
            title: "گیتار کلاسیک دست‌ساز کنسرتی",
            subtitle: "صفحه رویی سرو کهنه با رزونانس گرم و تفکیک نت دقیق در تمام پوزیشن‌ها.",
            priceText: "مشاهده مشخصات و قیمت",
            cta: "مشاهده مجموعه گیتار ←",
            imageLabel: "گیتار کنسرتی",
        },
    },
    {
        id: "violin",
        label: "ویولن",
        href: "#violin",
        subcategories: ["ویولن تمام‌سایز و دانشجویی", "ویولا و ویولنسل", "آرشه کربنی و چوب برزیل", "کلیفون، شولدر رست و تیونر", "کیس‌های ضدضربه و رطوبت‌سنج"],
        brands: [
            { name: "Eastman Strings", count: "۱۵ مدل" },
            { name: "Stentor", count: "۲۰ مدل" },
            { name: "Pirastro & Thomastik", count: "۲۸ مورد" },
        ],
        featured: {
            badge: "تنظیم‌شده در کارگاه",
            title: "ویولن دست‌ساز سری آتلیه",
            subtitle: "انتخاب چوب افرا و صنوبر خشک‌شده با ست‌آپ دقیق خرک و سیم برای صدادهی متعادل.",
            priceText: "مشاوره انتخاب سایز و ساز",
            cta: "مشاهده سازهای آرشه‌ای ←",
            imageLabel: "ویولن آتلیه",
        },
    },
    {
        id: "wind",
        label: "سازهای بادی",
        href: "#wind",
        subcategories: ["ساکسیفون آلتو و تنور", "فلوت کلیددار و کلارینت", "ترومپت، ترومبون و هورن", "رید، دهنی و لوازم نگهداری"],
        brands: [
            { name: "Selmer Paris", count: "۹ مدل" },
            { name: "Yamaha Winds", count: "۱۷ مدل" },
            { name: "Buffet Crampon", count: "۸ مدل" },
        ],
        featured: {
            badge: "سطح کنسرت و استودیو",
            title: "ساکسیفون آلتو حرفه‌ای",
            subtitle: "واکنش سریع کلیدها و صدایی متمرکز و گرم برای اجراهای زنده و ضبط استودیویی.",
            priceText: "استعلام موجودی",
            cta: "مشاهده سازهای بادی ←",
            imageLabel: "ساکسیفون حرفه‌ای",
        },
    },
    {
        id: "percussion",
        label: "سازهای کوبه‌ای",
        href: "#percussion",
        subcategories: ["کاجون و بانگو", "تمپو، داربوکا و دایره", "تیمپانی و کوبه‌ای ارکسترال", "پایه، هاردور و لوازم کوبه‌ای"],
        brands: [
            { name: "Meinl Percussion", count: "۲۳ مدل" },
            { name: "LP (Latin Percussion)", count: "۱۸ مدل" },
        ],
        featured: {
            badge: "ریتم و بافت صوتی",
            title: "مجموعه سازهای کوبه‌ای استودیویی",
            subtitle: "صدای کوبه‌ای شفاف با کنترل داینامیک بالا برای پروژه‌های زنده و ضبط.",
            priceText: "مشاهده محصولات",
            cta: "مشاهده کوبه‌ای‌ها ←",
            imageLabel: "سازهای کوبه‌ای",
        },
    },
    {
        id: "drums",
        label: "درامز",
        href: "#drums",
        subcategories: ["درام کیت آکوستیک", "درام ست الکترونیک", "سنج (Cymbal) و اسنیر", "پوست درام، چوب و پد تمرین"],
        brands: [
            { name: "DW Drums", count: "۱۱ مدل" },
            { name: "Tama & Pearl", count: "۱۹ مدل" },
            { name: "Zildjian & Sabian", count: "۳۴ مورد" },
        ],
        featured: {
            badge: "پرفروش استودیویی",
            title: "درام کیت آکوستیک سری حرفه‌ای",
            subtitle: "بدنه چندلایه با پاسخ فرکانسی کوبنده و طراحی مقاوم برای سالن و استودیو.",
            priceText: "مشاهده اقلام کیت",
            cta: "مشاهده بخش درامز ←",
            imageLabel: "درام کیت حرفه‌ای",
        },
    },
    {
        id: "latin-percussion",
        label: "پرکاشن",
        href: "#percussion-set",
        subcategories: ["کنگا، بونگو و تیمبالز", "شیکر، کلواس و کاباسا", "ست‌های پرکاشن ترکیبی"],
        brands: [
            { name: "Meinl", count: "۱۶ مدل" },
            { name: "LP", count: "۱۴ مدل" },
        ],
        featured: {
            badge: "مجموعه ریتم لاتین",
            title: "ست پرکاشن حرفه‌ای صحنه",
            subtitle: "ترکیب دقیق سازهای ریتمیک برای غنی‌سازی تنظیم و اجراهای گروهی.",
            priceText: "مشاهده مجموعه",
            cta: "مشاهده پرکاشن ←",
            imageLabel: "پرکاشن صحنه",
        },
    },
    {
        id: "traditional",
        label: "سازهای سنتی",
        href: "#traditional",
        subcategories: ["تار و سه‌تار دست‌ساز", "سنتور ۹ خرک و ۱۱ خرک", "نی، کمانچه و عود (بربط)", "دف، تنبک و کوزه", "سیم، مضراب و هاردکیس سنتی"],
        brands: [
            { name: "سازهای استادان ایرانی", count: "۲۷ ساز" },
            { name: "مجموعه ویژه ردیف‌نوازی", count: "۱۳ ساز" },
        ],
        featured: {
            badge: "اصالت ساز ایرانی",
            title: "سه‌تار و تار منتخب استادان",
            subtitle: "ساخته‌شده از چوب توت و گردوی کهنه با کوک پایدار و طنین اصیل ایرانی.",
            priceText: "امکان ارسال ویدئوی صدا",
            cta: "مشاهده سازهای سنتی ←",
            imageLabel: "ساز سنتی دست‌ساز",
        },
    },
    {
        id: "gear",
        label: "تجهیزات موسیقی",
        href: "#gear",
        subcategories: ["کارت صدا و مانیتورینگ استودیویی", "میکروفون کاندنسر و داینامیک", "میدی کنترلر و سینتی‌سایزر", "کابل، پایه میکروفون و آکوستیک"],
        brands: [
            { name: "Universal Audio & Focusrite", count: "۱۵ مدل" },
            { name: "Neumann & Shure", count: "۲۱ مدل" },
            { name: "Sequential & Arturia", count: "۱۲ مدل" },
        ],
        featured: {
            badge: "تجهیزات ضبط و میکس",
            title: "کارت صدا و مانیتورینگ دقیق",
            subtitle: "شفافیت صوتی بالا و تأخیر ناچیز برای ضبط حرفه‌ای و میکس دقیق.",
            priceText: "مشاهده تجهیزات استودیو",
            cta: "مشاهده تجهیزات ←",
            imageLabel: "تجهیزات استودیو",
        },
    },
    {
        id: "courses",
        label: "دوره‌های آموزشی",
        href: "#courses",
        subcategories: ["دوره‌های جامع پیانو (مقدماتی تا پیشرفته)", "آموزش گیتار کلاسیک، آکوستیک و الکتریک", "موسیقی ایرانی (سه‌تار، تار، سنتور، آواز)", "تئوری موسیقی، سلفژ و آهنگسازی"],
        brands: [
            { name: "مسترکلاس‌های اختصاصی آتلیه", count: "۸ دوره" },
            { name: "دوره‌های خودخوان ویدیویی", count: "۱۶ دوره" },
        ],
        featured: {
            badge: "آکادمی موسیقی",
            title: "دوره جامع پیانو و شناخت صدا",
            subtitle: "آموزش گام‌به‌گام تکنیک، بیان موسیقایی و تمرین اصولی زیر نظر اساتید.",
            priceText: "دسترسی آنی به جلسات",
            cta: "مشاهده دوره‌ها ←",
            imageLabel: "دوره آموزشی موسیقی",
        },
    },
    {
        id: "brands",
        label: "همه برندها",
        href: "#brands",
        subcategories: ["برندهای پیانو و کیبورد", "برندهای گیتار و سازهای زهی", "برندهای درامز، بادی و کوبه‌ای", "برندهای تجهیزات استودیویی"],
        brands: [
            { name: "Steinway & Sons", count: "۱۴ مدل" },
            { name: "Yamaha", count: "۴۸ مدل" },
            { name: "Fender", count: "۱۹ مدل" },
            { name: "Roland", count: "۲۲ مدل" },
        ],
        featured: {
            badge: "نمایندگی و ضمانت اصالت",
            title: "فهرست کامل برندهای معتبر جهانی",
            subtitle: "تمامی سازها و تجهیزات با ضمانت اصالت کالا و مشاوره تخصصی پیش از خرید.",
            priceText: "مشاهده کل برندها",
            cta: "رفتن به صفحه برندها ←",
            imageLabel: "برندهای برگزیده",
        },
    },
];

export default function CategoryNav({ isCompact = false }) {
    const [activeCategoryId, setActiveCategoryId] = useState(null);
    const closeTimeoutRef = useRef(null);

    const activeCategory = CATEGORIES.find((cat) => cat.id === activeCategoryId);

    const clearCloseTimer = () => {
        if (closeTimeoutRef.current) {
            clearTimeout(closeTimeoutRef.current);
            closeTimeoutRef.current = null;
        }
    };

    const handleOpenCategory = (categoryId) => {
        clearCloseTimer();
        setActiveCategoryId(categoryId);
    };

    const handleScheduleClose = () => {
        clearCloseTimer();
        closeTimeoutRef.current = setTimeout(() => {
            setActiveCategoryId(null);
        }, 150);
    };

    useEffect(() => {
        return () => clearCloseTimer();
    }, []);

    return (
        <nav aria-label="دسته‌بندی محصولات" onMouseEnter={clearCloseTimer} onMouseLeave={handleScheduleClose} className="relative hidden border-b border-[#A8794E]/35 bg-[#10271E]/95 lg:block">
            <div className="mx-auto max-w-7xl px-6">
                <ul className={`flex items-center justify-between gap-1 transition-all duration-200 ${isCompact ? "py-1.5" : "py-2.5"}`}>
                    {CATEGORIES.map((category, index) => {
                        const isHovered = activeCategoryId === category.id;

                        return (
                            <li
                                key={category.id}
                                onMouseEnter={() => handleOpenCategory(category.id)}
                                className={`relative shrink-0 ${index < CATEGORIES.length - 1 ? "pl-2 border-l border-[#A8794E]/25" : ""}`}
                            >
                                <a
                                    href={category.href}
                                    aria-expanded={isHovered}
                                    onFocus={() => handleOpenCategory(category.id)}
                                    className={`group relative flex items-center gap-1 px-2.5 py-2 text-[13px] font-medium transition-colors duration-200 ${
                                        isHovered ? "text-[#D0AA75]" : "text-[#F1EBDD]/90 hover:text-[#D0AA75]"
                                    }`}
                                >
                                    <span className="whitespace-nowrap">{category.label}</span>
                                    <ChevronDown
                                        className={`h-3.5 w-3.5 transition-transform duration-200 ${isHovered ? "rotate-180 text-[#D0AA75]" : "text-[#71816D]"}`}
                                        strokeWidth={1.75}
                                        aria-hidden="true"
                                    />

                                    <span
                                        className={`pointer-events-none absolute right-1 bottom-0 left-1 h-[1.5px] bg-[#D0AA75] transition-all duration-200 ease-out ${
                                            isHovered ? "scale-x-100 opacity-100" : "scale-x-0 opacity-0"
                                        }`}
                                    />
                                </a>
                            </li>
                        );
                    })}
                </ul>
            </div>

            <div
                aria-hidden={!activeCategory}
                className={`overflow-hidden border-t border-[#A8794E]/40 bg-[#211B15] shadow-2xl shadow-black/50 transition-all duration-200 ease-out ${
                    activeCategory ? "max-h-[380px] opacity-100 translate-y-0 pointer-events-auto" : "max-h-0 opacity-0 -translate-y-1.5 pointer-events-none border-t-0"
                }`}
            >
                {activeCategory && (
                    <div className="mx-auto max-w-7xl px-6 py-6">
                        <div className="grid grid-cols-12 gap-6 items-stretch">
                            <div className="col-span-4 border-l border-[#A8794E]/35 pl-6">
                                <h3 className="mb-3 text-xs font-medium text-[#D0AA75]">دسته‌بندی {activeCategory.label}</h3>
                                <ul className="space-y-2.5">
                                    {activeCategory.subcategories.map((item) => (
                                        <li key={item}>
                                            <a
                                                href={activeCategory.href}
                                                className="block rounded-md px-2 py-1 text-sm text-[#F1EBDD] transition-colors duration-200 hover:bg-[#71816D]/20 hover:text-[#D0AA75]"
                                            >
                                                {item}
                                            </a>
                                        </li>
                                    ))}
                                </ul>
                            </div>

                            <div className="col-span-4 border-l border-[#A8794E]/35 pl-6">
                                <h3 className="mb-3 text-xs font-medium text-[#D0AA75]">برندهای شاخص</h3>
                                <ul className="space-y-2.5">
                                    {activeCategory.brands.map((brand) => (
                                        <li key={brand.name}>
                                            <a
                                                href={activeCategory.href}
                                                className="flex items-center justify-between rounded-md px-2 py-1 text-sm transition-colors duration-200 hover:bg-[#71816D]/20 group/brand"
                                            >
                                                <span dir="ltr" className="text-left text-[#F1EBDD] transition-colors group-hover/brand:text-[#D0AA75]">
                                                    {brand.name}
                                                </span>
                                                <span className="text-xs text-[#A8794E]">{brand.count}</span>
                                            </a>
                                        </li>
                                    ))}
                                </ul>
                            </div>

                            <div className="col-span-4">
                                <div className="flex h-full items-center justify-between gap-4 rounded-xl border border-[#A8794E]/45 bg-[#10271E] p-4 shadow-[0_12px_30px_rgba(0,0,0,0.2)]">
                                    <div className="flex flex-col justify-between h-full space-y-2 text-right">
                                        <div>
                                            <span className="inline-block rounded border border-[#D0AA75]/40 bg-[#A8794E]/15 px-2 py-0.5 text-[10px] font-medium text-[#D0AA75]">
                                                {activeCategory.featured.badge}
                                            </span>
                                            <h4 className="mt-2 text-sm font-semibold text-[#F1EBDD]">{activeCategory.featured.title}</h4>
                                            <p className="mt-1 text-xs leading-relaxed text-[#C1B8A7]">{activeCategory.featured.subtitle}</p>
                                        </div>

                                        <div className="border-t border-[#A8794E]/30 pt-2">
                                            <p className="text-xs font-medium text-[#F1EBDD]">{activeCategory.featured.priceText}</p>
                                            <a href={activeCategory.href} className="mt-1 inline-block text-xs font-medium text-[#D0AA75] transition-colors hover:text-[#F1EBDD]">
                                                {activeCategory.featured.cta}
                                            </a>
                                        </div>
                                    </div>

                                    <div className="flex h-28 w-28 shrink-0 items-center justify-center rounded-lg border border-[#A8794E]/45 bg-[#211B15] p-2 text-center shadow-inner">
                                        <span className="text-[11px] leading-snug text-[#D0AA75]">{activeCategory.featured.imageLabel}</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </nav>
    );
}
