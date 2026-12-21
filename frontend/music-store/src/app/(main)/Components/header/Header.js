"use client";

import { useEffect, useState } from "react";
import { Menu, Search, ShoppingBag, User, X } from "lucide-react";
import AnnouncementBar from "./AnnouncementBar";
import SearchBar from "./SearchBar";

const NAV_ITEMS = [
    { label: "سازهای سنتی", href: "#traditional" },
    { label: "دوره‌های آموزشی", href: "#courses" },
    { label: "مدرس", href: "#instructors" },
    { label: "درباره ما", href: "#about" },
    { label: "نقشه راه", href: "/roadmap" },
];

const QUICK_SEARCHES = ["پیانو", "گیتار", "تار", "سه‌تار", "ویولن", "دف", "آموزش موسیقی", "لوازم جانبی"];

export default function Header({ cartCount = 0, onSearch }) {
    const [isScrolled, setIsScrolled] = useState(false);
    const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);
    const [isSearchOpen, setIsSearchOpen] = useState(false);
    const [activeHref, setActiveHref] = useState("#traditional");

    useEffect(() => {
        const handleScroll = () => {
            setIsScrolled(window.scrollY > 36);
        };

        handleScroll();
        window.addEventListener("scroll", handleScroll, { passive: true });

        return () => window.removeEventListener("scroll", handleScroll);
    }, []);

    useEffect(() => {
        document.body.style.overflow = isMobileMenuOpen || isSearchOpen ? "hidden" : "";

        const handleKeyDown = (e) => {
            if (e.key === "Escape") {
                setIsSearchOpen(false);
                setIsMobileMenuOpen(false);
            }
        };

        window.addEventListener("keydown", handleKeyDown);

        return () => {
            document.body.style.overflow = "";
            window.removeEventListener("keydown", handleKeyDown);
        };
    }, [isMobileMenuOpen, isSearchOpen]);

    const handleQuickSearch = (value) => {
        if (onSearch) onSearch(value);
        setIsSearchOpen(false);
    };

    return (
        <>
            <header className="sticky top-0 z-40 w-full bg-transparent text-[#F1EBDD]">
                <AnnouncementBar isHidden={isScrolled} />

                <div className="relative bg-transparent  px-5 pt-4 pb-3 sm:px-8 lg:px-10">
                    <nav
                        aria-label="ناوبری اصلی آتلیه"
                        className="mx-auto flex min-h-[76px] max-w-[86rem] items-center justify-between gap-4 rounded-full border border-[#A8794E]/55 bg-[#10271E]/95 px-5 py-3 shadow-[0_16px_40px_-16px_rgba(20,15,10,0.75)] sm:min-h-[84px] sm:px-8"
                    >
                        {/* لوگو */}
                        <a href="#" className="group flex shrink-0 items-center gap-3 rounded-full pl-1 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#D0AA75]">
                            <div className="flex h-10 w-10 items-center justify-center rounded-full border border-[#A8794E]/65 bg-[#211B15] text-[#D0AA75] transition-colors group-hover:border-[#D0AA75]">
                                <svg viewBox="0 0 24 24" fill="none" className="h-4.5 w-4.5" aria-hidden="true">
                                    <path d="M9 17V6.5L19 4v10.5" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
                                    <circle cx="6.5" cy="17" r="2.5" stroke="currentColor" strokeWidth="1.6" />
                                    <circle cx="16.5" cy="14.5" r="2.5" stroke="currentColor" strokeWidth="1.6" />
                                </svg>
                            </div>

                            <div className="flex flex-col leading-tight">
                                <span dir="ltr" className="text-left text-sm font-semibold tracking-wide text-[#F1EBDD] transition-colors group-hover:text-[#D0AA75] sm:text-[15px]">
                                    Music Store
                                </span>
                                <span dir="ltr" className="text-left text-[9.5px] font-medium tracking-[0.18em] text-[#D0AA75]">
                                    THE ART OF SOUND
                                </span>
                            </div>
                        </a>

                        {/* لینک‌های مرکزی */}
                        <div dir="rtl" className="hidden min-w-[46%] items-center justify-center gap-2 rounded-full border border-[#A8794E]/40 bg-[#211B15]/70 px-4 py-2.5 lg:flex">
                            {NAV_ITEMS.map((item) => {
                                const isActive = activeHref === item.href;

                                return (
                                    <a
                                        key={item.label}
                                        href={item.href}
                                        onClick={() => setActiveHref(item.href)}
                                        className={`whitespace-nowrap rounded-full px-5 py-3 text-sm font-medium transition-colors duration-200 ${
                                            isActive ? "bg-[#71816D]/25 text-[#D0AA75]" : "text-[#F1EBDD]/90 hover:bg-[#71816D]/20 hover:text-[#D0AA75]"
                                        }`}
                                    >
                                        {item.label}
                                    </a>
                                );
                            })}
                        </div>

                        {/* اکشن‌ها */}
                        <div className="flex shrink-0 items-center gap-2.5">
                            <button
                                type="button"
                                onClick={() => setIsSearchOpen(true)}
                                aria-label="جستجوی ساز و دوره"
                                aria-expanded={isSearchOpen}
                                className="flex h-10 w-10 items-center justify-center rounded-xl border border-[#A8794E]/45 bg-[#211B15]/80 text-[#F1EBDD] transition-colors hover:border-[#D0AA75]/70 hover:text-[#D0AA75]"
                            >
                                <Search className="h-4 w-4" strokeWidth={1.75} />
                            </button>

                            <button
                                type="button"
                                aria-label="سبد خرید"
                                className="relative flex h-11 w-11 items-center justify-center rounded-xl border border-[#A8794E]/45 bg-[#211B15]/80 text-[#F1EBDD] transition-colors hover:border-[#D0AA75]/70 hover:text-[#D0AA75]"
                            >
                                <ShoppingBag className="h-[18px] w-[18px]" strokeWidth={1.75} />

                                {cartCount > 0 && (
                                    <span className="pointer-events-none absolute -top-1 -left-1 flex h-4 min-w-4 items-center justify-center rounded-full bg-[#D0AA75] px-1 text-[9.5px] font-bold text-[#211B15] ring-2 ring-[#10271E]">
                                        {cartCount}
                                    </span>
                                )}
                            </button>

                            <a
                                href="#login"
                                className="hidden h-10 items-center gap-1.5 rounded-xl px-3 text-sm font-medium text-[#F1EBDD] transition-colors hover:bg-[#211B15] hover:text-[#D0AA75] sm:inline-flex"
                            >
                                <User className="h-4 w-4 text-[#A8794E]" />
                                <span>ورود</span>
                            </a>

                            <a
                                href="#register"
                                className="inline-flex h-10 items-center justify-center rounded-xl border border-[#D0AA75]/75 bg-[#D0AA75] px-5 text-sm font-semibold text-[#211B15] shadow-[inset_0_1px_0_rgba(255,248,228,0.35),0_6px_16px_-6px_rgba(168,121,78,0.35)] transition-colors hover:bg-[#E0BD8C]"
                            >
                                ثبت‌نام
                            </a>

                            <button
                                type="button"
                                onClick={() => setIsMobileMenuOpen(true)}
                                aria-label="باز کردن منوی اصلی"
                                className="flex h-10 w-10 items-center justify-center rounded-xl border border-[#A8794E]/45 bg-[#211B15]/80 text-[#F1EBDD] transition-colors hover:border-[#D0AA75]/70 hover:text-[#D0AA75] lg:hidden"
                            >
                                <Menu className="h-5 w-5" />
                            </button>
                        </div>
                    </nav>
                </div>
            </header>

            {/* Search Modal */}
            {isSearchOpen && (
                <div className="fixed inset-0 z-[100] flex items-center justify-center bg-[#211B15]/80 px-4 py-6 backdrop-blur-md" onClick={() => setIsSearchOpen(false)}>
                    <section
                        dir="rtl"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="search-modal-title"
                        onClick={(e) => e.stopPropagation()}
                        className="relative w-full max-w-[760px] overflow-hidden rounded-[28px] border border-[#A8794E]/50 bg-[#10271E] shadow-[0_30px_100px_rgba(0,0,0,0.65)] animate-in fade-in zoom-in-95 duration-200"
                    >
                        <div className="flex items-center justify-between border-b border-[#A8794E]/35 px-6 py-6 sm:px-8">
                            <h2 id="search-modal-title" className="text-lg font-semibold text-[#F1EBDD] sm:text-xl">
                                جستجو در محصولات
                            </h2>

                            <button
                                type="button"
                                onClick={() => setIsSearchOpen(false)}
                                aria-label="بستن جستجو"
                                className="flex h-9 w-9 items-center justify-center rounded-lg text-[#71816D] transition-colors hover:bg-[#211B15] hover:text-[#D0AA75]"
                            >
                                <X className="h-5 w-5" />
                            </button>
                        </div>

                        <div className="space-y-6 p-6 sm:p-8">
                            <SearchBar id="header-search-modal" onSearch={onSearch} />

                            <button
                                type="button"
                                onClick={() => setIsSearchOpen(false)}
                                className="flex h-14 w-full items-center justify-center rounded-xl bg-[#D0AA75] text-base font-bold text-[#211B15] shadow-lg shadow-[#A8794E]/10 transition-all hover:bg-[#E0BD8C] active:scale-[0.99]"
                            >
                                جستجو
                            </button>

                            <div className="space-y-4">
                                <h3 className="text-sm font-medium text-[#A9B2A3]">جستجوهای سریع:</h3>

                                <div className="flex flex-wrap gap-2">
                                    {QUICK_SEARCHES.map((item) => (
                                        <button
                                            key={item}
                                            type="button"
                                            onClick={() => handleQuickSearch(item)}
                                            className="rounded-full border border-[#A8794E]/40 bg-[#71816D]/15 px-4 py-2 text-sm text-[#F1EBDD]/90 transition-all hover:border-[#D0AA75]/60 hover:bg-[#71816D]/25 hover:text-[#D0AA75]"
                                        >
                                            {item}
                                        </button>
                                    ))}
                                </div>
                            </div>
                        </div>
                    </section>
                </div>
            )}

            {/* Mobile Menu */}
            {isMobileMenuOpen && (
                <div className="fixed inset-0 z-50 flex lg:hidden" role="dialog" aria-modal="true">
                    <button type="button" aria-label="بستن منو" onClick={() => setIsMobileMenuOpen(false)} className="fixed inset-0 bg-[#211B15]/80 backdrop-blur-xs" />

                    <aside dir="rtl" className="relative z-10 flex h-full w-72 max-w-[82vw] flex-col border-l border-[#A8794E]/50 bg-[#10271E] text-[#F1EBDD]">
                        <div className="flex items-center justify-between border-b border-[#A8794E]/40 px-5 py-4">
                            <div>
                                <p dir="ltr" className="text-left text-sm font-semibold">
                                    Music Store
                                </p>
                                <p dir="ltr" className="text-left text-[9px] tracking-[0.2em] text-[#D0AA75]">
                                    THE ART OF SOUND
                                </p>
                            </div>

                            <button
                                type="button"
                                onClick={() => setIsMobileMenuOpen(false)}
                                aria-label="بستن منو"
                                className="flex h-9 w-9 items-center justify-center rounded-lg border border-[#A8794E]/40"
                            >
                                <X className="h-4 w-4" />
                            </button>
                        </div>

                        <div className="border-b border-[#A8794E]/35 px-4 py-3">
                            <SearchBar id="mobile-drawer-search" onSearch={onSearch} />
                        </div>

                        <ul className="flex-1 space-y-1 overflow-y-auto px-4 py-4">
                            {NAV_ITEMS.map((item) => (
                                <li key={item.label}>
                                    <a
                                        href={item.href}
                                        onClick={() => {
                                            setActiveHref(item.href);
                                            setIsMobileMenuOpen(false);
                                        }}
                                        className="flex items-center justify-between rounded-lg px-3 py-2.5 text-sm text-[#F1EBDD] transition-colors hover:bg-[#71816D]/20 hover:text-[#D0AA75]"
                                    >
                                        <span>{item.label}</span>
                                        <span className="text-xs text-[#D0AA75]">←</span>
                                    </a>
                                </li>
                            ))}
                        </ul>
                    </aside>
                </div>
            )}
        </>
    );
}
