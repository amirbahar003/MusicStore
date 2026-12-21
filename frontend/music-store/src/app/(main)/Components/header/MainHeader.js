"use client";

import { User, ShoppingBag, Menu } from "lucide-react";

export default function MainHeader({ cartCount = 0, isCompact = false, onOpenMobileMenu, children }) {
    return (
        <div className={`border-b border-[#A8794E]/35 bg-[#10271E]/95 backdrop-blur-sm transition-all duration-200 ${isCompact ? "py-2.5" : "py-4"}`}>
            <div className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-4 sm:px-6">
                {/* سمت راست: دکمه منوی موبایل + لوگوی اختصاصی */}
                <div className="flex items-center gap-3 shrink-0">
                    <button
                        type="button"
                        onClick={onOpenMobileMenu}
                        aria-label="باز کردن منوی دسته‌بندی‌ها"
                        className="flex h-10 w-10 items-center justify-center rounded-lg border border-[#A8794E]/45 bg-[#211B15] text-[#F1EBDD] transition-colors hover:border-[#D0AA75]/60 hover:text-[#D0AA75] lg:hidden"
                    >
                        <Menu className="h-5 w-5" strokeWidth={1.75} />
                    </button>

                    <a href="#" className="group flex items-center gap-3 focus:outline-none">
                        <div className="flex h-10 w-10 items-center justify-center rounded-lg border border-[#A8794E]/55 bg-[#211B15] text-[#D0AA75] transition-colors group-hover:border-[#D0AA75]">
                            <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5" aria-hidden="true">
                                <path d="M9 17V6.5L19 4v10.5" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
                                <circle cx="6.5" cy="17" r="2.5" stroke="currentColor" strokeWidth="1.6" />
                                <circle cx="16.5" cy="14.5" r="2.5" stroke="currentColor" strokeWidth="1.6" />
                            </svg>
                        </div>

                        <div className="flex flex-col">
                            <span dir="ltr" className="text-left text-base font-semibold tracking-wide text-[#F1EBDD] transition-colors group-hover:text-[#D0AA75] sm:text-lg">
                                Music Store
                            </span>
                            <span dir="ltr" className="text-left text-[10px] font-medium tracking-[0.22em] text-[#D0AA75]">
                                THE ART OF SOUND
                            </span>
                        </div>
                    </a>
                </div>

                {/* مرکز: Search Bar در دسکتاپ و تبلت */}
                <div className="hidden flex-1 max-w-xl lg:block">{children}</div>

                {/* سمت چپ: حساب کاربری و سبد خرید */}
                <div className="flex items-center gap-2 sm:gap-3 shrink-0">
                    <button
                        type="button"
                        aria-label="حساب کاربری"
                        className="flex h-10 w-10 items-center justify-center rounded-lg border border-transparent text-[#F1EBDD] transition-colors hover:border-[#A8794E]/50 hover:bg-[#211B15] hover:text-[#D0AA75]"
                    >
                        <User className="h-5 w-5" strokeWidth={1.75} />
                    </button>

                    <button
                        type="button"
                        aria-label="سبد خرید"
                        className="relative flex h-10 w-10 items-center justify-center rounded-lg border border-transparent text-[#F1EBDD] transition-colors hover:border-[#A8794E]/50 hover:bg-[#211B15] hover:text-[#D0AA75]"
                    >
                        <ShoppingBag className="h-5 w-5" strokeWidth={1.75} />
                        {cartCount > 0 && (
                            <span className="absolute -top-1 -left-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-[#D0AA75] px-1 text-[11px] font-bold text-[#211B15]">
                                {cartCount}
                            </span>
                        )}
                    </button>
                </div>
            </div>
        </div>
    );
}
